using Microsoft.Data.SqlClient;

namespace Chatter.Tests.Database;

public sealed class TestDatabase : IDisposable
{
    private const string ServerVariable = "CHATTER_TEST_SQL";

    private readonly string _serverConnectionString;
    private bool _isDropped;
    private readonly string _name = "chatter_test_" + Guid.NewGuid().ToString("N");

    public TestDatabase()
    {
        _serverConnectionString = Environment.GetEnvironmentVariable(ServerVariable)
            ?? throw new InvalidOperationException(
                $"Set {ServerVariable} to a SQL Server connection string, for example " +
                "\"Server=localhost,14330;User Id=sa;Password=...;TrustServerCertificate=True\".");
        Execute($"CREATE DATABASE [{_name}]");
    }

    public string ConnectionString => new SqlConnectionStringBuilder(_serverConnectionString)
    {
        InitialCatalog = _name,
    }.ConnectionString;

    public void Dispose()
    {
        if (_isDropped)
        {
            return;
        }

        _isDropped = true;
        SqlConnection.ClearAllPools();
        Execute($"ALTER DATABASE [{_name}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{_name}]");
    }

    private void Execute(string commandText)
    {
        using var connection = new SqlConnection(_serverConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = commandText;
        command.ExecuteNonQuery();
    }
}
