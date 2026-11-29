# Chatter

A self-hosted AI chat app. Administrators invite people by email, and everyone chats with Claude through flows they design in a visual editor.

- Angular front end and .NET 10 Web API in one Docker image, published as `ghcr.io/robert-lara/chatter`.
- You bring an Anthropic API key and a SendGrid account. The app needs a SQL Server database: the Docker setup starts one for you, or you can use your own (including Azure SQL).
- Settings are environment variables. Nothing secret is written inside the container.
- Flows are built from input, output, prompt, run and condition steps. Chats can remember earlier messages, and you can turn that off per chat.
- Sign-in uses ASP.NET Core Identity, with invitations, password reset, lockout and optional two-factor sign-in.

## Deploy to Azure

[![Deploy to Azure](https://aka.ms/deploytoazurebutton)](https://portal.azure.com/#create/Microsoft.Template/uri/https%3A%2F%2Fraw.githubusercontent.com%2Frobert-lara%2Fchatter%2Fmain%2Fdeploy%2Fazure%2Fazuredeploy.json)

You need an Azure account, a SQL database already made (an Azure SQL Database on the free or serverless tier works), an Anthropic API key, and a SendGrid account with a verified sender address.

1. Click the "Deploy to Azure" button above.
2. Sign in to Azure in the browser if it asks.
3. Pick your subscription.
4. For the resource group, click "Create new" and type a name like `chatter`.
5. Pick a region near you.
6. Paste your database connection string.
7. Paste your Anthropic API key.
8. Paste your SendGrid API key.
9. Type your SendGrid sender email.
10. Type your own email as the admin email.
11. Click "Review + create", then "Create".
12. Wait a few minutes until Azure says the deployment is complete.
13. Open your email, click the invitation link and choose your password.

To find the app's address later, open the resource group in the Azure portal, click the container app and copy the "Application Url".

Azure creates only two things: the container app and the Container Apps environment it runs in. When Azure restarts or updates the app, everyone has to sign in again. Your chats and accounts are not affected.

## Run it with Docker Compose

You need a server with Docker (Compose 2.20 or newer) and a domain name pointing at it, an Anthropic API key, and a SendGrid account with a verified sender address. Ports 80 and 443 must be open to the internet.

1. On this GitHub page, click Code, then Download ZIP, and unzip it. You only need `docker-compose.yml`, `Caddyfile` and `.env.example`.
2. Copy `.env.example` to `.env`.
3. Fill in these values in `.env`:
   - `DOMAIN`: the address people will use, for example `chat.example.com`. Leave `localhost` to try it on your own computer.
   - `ADMIN_EMAIL`: your own email address. You become the administrator.
   - `ANTHROPIC_API_KEY`: your Anthropic key.
   - `SENDGRID_API_KEY` and `SENDGRID_FROM_EMAIL`: your SendGrid key and verified sender address.
   - `SQL_PASSWORD`: make up a long password. Chatter starts its own database and uses it.
4. Start it. Docker downloads the published image, so nothing is built on your computer:
   ```bash
   docker compose up -d
   ```
5. Open your email and find the invitation from Chatter.
6. Click the link, then choose your password. You are now signed in as the administrator.

HTTPS certificates are obtained automatically.

To update later, run `docker compose pull` and then `docker compose up -d`.

To use your own SQL Server or Azure SQL instead of the bundled database, delete the `COMPOSE_PROFILES` line in `.env` and fill in `DATABASE_CONNECTION_STRING`.

After that, invite people from the People page as Member or Admin. Invitation emails go out through SendGrid.

No email? Check your spam folder, then restart the app (`docker compose restart chatter`): while no user exists, every start sends a new invitation and the old link stops working. `docker compose logs chatter` shows why a send failed.

### Backups

Your data is in the Docker volume `sql-data` (the database) and `keys` (sign-in keys). Back up the database regularly. If you use your own database, use its own backups.

### Sign-in keys and restarts

ASP.NET Core keeps its sign-in keys in the `keys` volume that the compose file creates. As long as that volume exists, people stay signed in across restarts. If you delete it, everyone has to sign in again. Run only one copy of the container.

## Who can do what

| Role | Own chats and flows | People | Audit log |
| --- | --- | --- | --- |
| Member | Create, rename, delete, chat, edit the flow | None | None |
| Admin | Same as Member | Invite people, change roles, deactivate accounts | Can read it through the API |

Everyone sees only their own chats. A person who tries to open someone else's chat gets "not found".

## Run it from source

Requirements: .NET 10 SDK, Node 24 and Docker.

```bash
cp .env.example .env
# put a password in SQL_PASSWORD, then:
docker compose -f docker-compose.dev.yml up -d
export ConnectionStrings__Chatter="Server=localhost,1433;Database=Chatter;User Id=sa;Password=<your SQL_PASSWORD>;TrustServerCertificate=True"
export App__PublicUrl="http://localhost:4200"
export App__AdminEmail="you@example.com"
export Providers__UseMocks=true
dotnet run --project backend/src/Chatter.Api
cd frontend && npm start
```

`Providers__UseMocks=true` skips Anthropic and SendGrid: replies are fake and invitation links are printed in the log. Never use it on a real server.

## Deploy to production

See [docs/deployment.md](docs/deployment.md): Compose, Azure, doing it by hand, backups and upgrades.

## Security model

- Built on ASP.NET Core Identity: users, roles, password hashing, lockout and cookie sign-in come from the framework.
- Cookie sessions (HttpOnly, SameSite=Strict, Secure whenever the public address is https). Every API write must carry an `X-Chatter-Request` header, which cross-site requests cannot send.
- Passwords need 12 characters. Five wrong passwords lock the account for 15 minutes. Forgotten passwords are reset through an emailed link that works once and expires after 2 hours.
- Optional two-factor sign-in with an authenticator app, with single-use recovery codes. Set `REQUIRE_TWO_FACTOR=true` to require it for everyone.
- Everything requires sign-in. There is no public sign-up: the first administrator is invited by email to `ADMIN_EMAIL`, and only the owner of that inbox can finish setup.
- Invitation links are single-use and stored only as hashes.
- Role changes and deactivation take effect on the next request.
- Sign-in, setup, reset and message endpoints are rate limited.
- Security headers (strict content policy, nosniff, frame denial, no-referrer, HSTS over HTTPS) are sent on every response.
- Request logs record the method, path, status and user id. Never message text, emails, passwords or links.
- Secrets live only in environment variables. The sign-in keys are kept in the `keys` volume, unencrypted, like the default ASP.NET Core setup: anyone who can read that volume could forge sign-in cookies, so keep it private.
- The audit log keeps entries forever. There is no screen for it yet.

## Configuration

Everything is an environment variable (use `__` for `:`). The compose file maps the names in `.env` for you.

| Setting | Purpose |
| --- | --- |
| `ConnectionStrings__Chatter` | Required. SQL Server or Azure SQL connection string. |
| `App__PublicUrl` | Required. The site's address, used in email links, for example `https://chat.example.com`. Compose fills it in from `DOMAIN`. |
| `App__AdminEmail` | Required. The first administrator's email address. While no user exists, every start emails a fresh invitation to it. |
| `Anthropic__ApiKey` | Required unless `Providers__UseMocks=true`. |
| `Anthropic__Model` | Optional. The model used for replies (default `claude-sonnet-5-5`). |
| `SendGrid__ApiKey`, `SendGrid__FromEmail` | Required unless `Providers__UseMocks=true`. The sender must be verified in SendGrid. |
| `Jev__ApiKey` | Optional. Only for condition steps that use Jev. |
| `Security__RequireTwoFactor` | Optional. `true` makes everyone turn on two-factor sign-in. |
| `Security__TrustForwardedHeaders` | Optional. Set `true` ONLY when a reverse proxy (Caddy, Azure) is the only way to reach the app. Never when it is reachable directly. |
| `AllowedHosts` | Optional. Host names the app answers to, separated by `;`. Compose sets it from `DOMAIN`. |
| `DataProtection__KeysPath` | Optional. Folder for the sign-in keys (`/keys` in the image). |
| `Providers__UseMocks` | Development only. Fake replies, and emails printed in the log. |

## Tests

The backend tests run against a real SQL Server. Start the dev database and point the tests at it:

```bash
docker compose -f docker-compose.dev.yml up -d
export CHATTER_TEST_SQL="Server=localhost,1433;User Id=sa;Password=<your SQL_PASSWORD>;TrustServerCertificate=True"
dotnet test backend/Chatter.sln
cd frontend && npm ci && npm test && npm run e2e
```

Each test creates and deletes its own database, so use a throwaway server.

## Contributing and security

See [CONTRIBUTING.md](CONTRIBUTING.md). Report vulnerabilities privately as described in [SECURITY.md](SECURITY.md). This project follows the [Code of Conduct](CODE_OF_CONDUCT.md). Code style guides: [backend](docs/BACKEND_GUIDE.md) and [frontend](docs/FRONTEND_GUIDE.md).

## License

[MIT](LICENSE)
