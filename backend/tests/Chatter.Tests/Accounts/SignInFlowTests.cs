using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Chatter.Tests.Accounts;

public sealed class SignInFlowTests : IDisposable
{
    private const string AdminEmail = ChatterApiFactory.AdminEmail;
    private const string Password = "correct horse battery";

    private readonly ChatterApiFactory _factory = new();

    public void Dispose()
    {
        _factory.Dispose();
    }

    [Fact]
    public async Task GetChats_NotSignedIn_ReturnsUnauthorized()
    {
        var response = await _factory.CreateApiClient().GetAsync("/api/chats");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Startup_NoUsers_EmailsAnInvitationToTheConfiguredAdmin()
    {
        _factory.CreateApiClient();

        var invitation = Assert.Single(_factory.Emails.Sent);

        Assert.Equal(AdminEmail, invitation.To);
        Assert.Contains(ChatterApiFactory.PublicUrl + "/invite/", invitation.Body);
    }

    [Fact]
    public async Task AcceptInvitation_FirstAdmin_SignsInAnAdmin()
    {
        var admin = await SetUpAdminAsync();

        var me = await admin.GetFromJsonAsync<JsonElement>("/api/auth/me");
        var users = await admin.GetAsync("/api/users");

        Assert.Equal("Admin", me.GetProperty("role").GetString());
        Assert.Equal(HttpStatusCode.OK, users.StatusCode);
    }

    [Fact]
    public async Task AcceptInvitation_ShortPassword_ReturnsValidationError()
    {
        var client = _factory.CreateApiClient();
        var token = ChatterApiFactory.InvitationTokenFrom(Assert.Single(_factory.Emails.Sent));

        var response = await client.PostAsJsonAsync("/api/invitations/accept", new { token, password = "short" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Invitation_Created_EmailsTheInviteeALinkWithTheToken()
    {
        var admin = await SetUpAdminAsync();

        var token = await CreateInvitationAsync(admin, "member@example.com");

        var email = _factory.Emails.Sent.Single(message => message.To == "member@example.com");
        Assert.Equal(token, ChatterApiFactory.InvitationTokenFrom(email));
    }

    [Fact]
    public async Task ForgotPassword_UnknownEmail_AnswersTheSameAndSendsNothing()
    {
        await SetUpAdminAsync();
        var before = _factory.Emails.Sent.Count;

        var response = await _factory.CreateApiClient().PostAsJsonAsync("/api/auth/forgot-password", new { email = "nobody@example.com" });

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(before, _factory.Emails.Sent.Count);
    }

    [Fact]
    public async Task ResetPassword_WithEmailedLink_ChangesThePasswordAndClearsALockout()
    {
        await SetUpAdminAsync();
        var client = _factory.CreateApiClient();
        for (var attempt = 0; attempt < 5; attempt++)
        {
            await client.PostAsJsonAsync("/api/auth/login", new { email = AdminEmail, password = "wrong password" });
        }

        await client.PostAsJsonAsync("/api/auth/forgot-password", new { email = AdminEmail });
        var token = ChatterApiFactory.ResetTokenFrom(_factory.Emails.Sent.Last(message => message.Subject.Contains("Reset")));
        var reset = await _factory.CreateApiClient().PostAsJsonAsync(
            "/api/auth/reset-password",
            new { email = AdminEmail, token, newPassword = "a brand new password" });
        var oldLogin = await _factory.CreateApiClient().PostAsJsonAsync("/api/auth/login", new { email = AdminEmail, password = Password });
        var newLogin = await _factory.CreateApiClient().PostAsJsonAsync("/api/auth/login", new { email = AdminEmail, password = "a brand new password" });

        Assert.Equal(HttpStatusCode.NoContent, reset.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, oldLogin.StatusCode);
        Assert.Equal(HttpStatusCode.OK, newLogin.StatusCode);
    }

    [Fact]
    public async Task ResetPassword_WrongToken_IsRejected()
    {
        await SetUpAdminAsync();

        var response = await _factory.CreateApiClient().PostAsJsonAsync(
            "/api/auth/reset-password",
            new { email = AdminEmail, token = "not-a-real-token", newPassword = "a brand new password" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Login_FiveWrongPasswords_LocksTheAccountEvenForTheRightPassword()
    {
        await SetUpAdminAsync();
        var client = _factory.CreateApiClient();

        for (var attempt = 0; attempt < 5; attempt++)
        {
            await client.PostAsJsonAsync("/api/auth/login", new { email = AdminEmail, password = "wrong password" });
        }

        var response = await client.PostAsJsonAsync("/api/auth/login", new { email = AdminEmail, password = Password });

        Assert.Equal(HttpStatusCode.Locked, response.StatusCode);
    }

    [Fact]
    public async Task Login_UnknownEmail_ReturnsUnauthorized()
    {
        var response = await _factory.CreateApiClient().PostAsJsonAsync(
            "/api/auth/login",
            new { email = "nobody@example.com", password = Password });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Logout_SignedInUser_EndsTheSession()
    {
        var admin = await SetUpAdminAsync();

        await admin.PostAsync("/api/auth/logout", content: null);
        var me = await admin.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, me.StatusCode);
    }

    [Fact]
    public async Task Invitation_AcceptedByInvitee_CreatesAMemberWhoCannotUseAdminEndpoints()
    {
        var admin = await SetUpAdminAsync();
        var member = await InviteAndAcceptAsync(admin, "member@example.com");

        var chats = await member.GetAsync("/api/chats");
        var audit = await member.GetAsync("/api/audit-log");
        var users = await member.GetAsync("/api/users");

        Assert.Equal(HttpStatusCode.OK, chats.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, audit.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, users.StatusCode);
    }

    [Fact]
    public async Task Invitation_UsedTwice_IsRejected()
    {
        var admin = await SetUpAdminAsync();
        var token = await CreateInvitationAsync(admin, "member@example.com");
        await _factory.CreateApiClient().PostAsJsonAsync("/api/invitations/accept", new { token, password = Password });

        var second = await _factory.CreateApiClient().PostAsJsonAsync("/api/invitations/accept", new { token, password = Password });

        Assert.Equal(HttpStatusCode.BadRequest, second.StatusCode);
    }

    [Fact]
    public async Task SetActive_DeactivatedMember_IsSignedOutAtOnceAndCannotSignBackIn()
    {
        var admin = await SetUpAdminAsync();
        var member = await InviteAndAcceptAsync(admin, "member@example.com");
        var memberId = await FindUserIdAsync(admin, "member@example.com");

        await admin.PutAsJsonAsync($"/api/users/{memberId}/active", new { isActive = false });
        var me = await member.GetAsync("/api/auth/me");
        var login = await _factory.CreateApiClient().PostAsJsonAsync(
            "/api/auth/login",
            new { email = "member@example.com", password = Password });

        Assert.Equal(HttpStatusCode.Unauthorized, me.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, login.StatusCode);
    }

    [Fact]
    public async Task ChangeRole_PromotedMember_IsSignedOutSoTheNewRoleTakesEffect()
    {
        var admin = await SetUpAdminAsync();
        var member = await InviteAndAcceptAsync(admin, "member@example.com");
        var memberId = await FindUserIdAsync(admin, "member@example.com");

        await admin.PutAsJsonAsync($"/api/users/{memberId}/role", new { role = "Admin" });
        var staleSession = await member.GetAsync("/api/auth/me");
        var fresh = _factory.CreateApiClient();
        await fresh.PostAsJsonAsync("/api/auth/login", new { email = "member@example.com", password = Password });
        var audit = await fresh.GetAsync("/api/audit-log");

        Assert.Equal(HttpStatusCode.Unauthorized, staleSession.StatusCode);
        Assert.Equal(HttpStatusCode.OK, audit.StatusCode);
    }

    [Fact]
    public async Task ChangeRole_LastAdministrator_IsRefused()
    {
        var admin = await SetUpAdminAsync();
        var adminId = await FindUserIdAsync(admin, AdminEmail);

        var response = await admin.PutAsJsonAsync($"/api/users/{adminId}/role", new { role = "Member" });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task ChangePassword_WrongCurrentPassword_ReturnsValidationError()
    {
        var admin = await SetUpAdminAsync();

        var response = await admin.PutAsJsonAsync(
            "/api/auth/password",
            new { currentPassword = "not my password", newPassword = "another long password" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ChangePassword_CorrectCurrentPassword_KeepsTheSessionAndAcceptsTheNewPassword()
    {
        var admin = await SetUpAdminAsync();

        var change = await admin.PutAsJsonAsync(
            "/api/auth/password",
            new { currentPassword = Password, newPassword = "another long password" });
        var me = await admin.GetAsync("/api/auth/me");
        var login = await _factory.CreateApiClient().PostAsJsonAsync(
            "/api/auth/login",
            new { email = AdminEmail, password = "another long password" });

        Assert.Equal(HttpStatusCode.NoContent, change.StatusCode);
        Assert.Equal(HttpStatusCode.OK, me.StatusCode);
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
    }

    private async Task<HttpClient> SetUpAdminAsync()
    {
        return await _factory.CreateSignedInAdminAsync(Password);
    }

    private async Task<string> CreateInvitationAsync(HttpClient admin, string email)
    {
        var response = await admin.PostAsJsonAsync("/api/invitations", new { email, role = "Member" });
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        return body.GetProperty("token").GetString()!;
    }

    private async Task<HttpClient> InviteAndAcceptAsync(HttpClient admin, string email)
    {
        var token = await CreateInvitationAsync(admin, email);
        var member = _factory.CreateApiClient();
        var response = await member.PostAsJsonAsync("/api/invitations/accept", new { token, password = Password });
        response.EnsureSuccessStatusCode();
        return member;
    }

    private static async Task<Guid> FindUserIdAsync(HttpClient admin, string email)
    {
        var users = await admin.GetFromJsonAsync<JsonElement>("/api/users");
        var match = users.EnumerateArray().Single(user => user.GetProperty("email").GetString() == email);
        return match.GetProperty("id").GetGuid();
    }
}
