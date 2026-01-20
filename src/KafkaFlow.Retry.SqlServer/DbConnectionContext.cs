using System;
using System.Diagnostics.CodeAnalysis;
using Azure.Core;
using Dawn;
using Microsoft.Data.SqlClient;

namespace KafkaFlow.Retry.SqlServer;

[ExcludeFromCodeCoverage]
internal sealed class DbConnectionContext : IDbConnectionWithinTransaction
{
    private readonly SqlServerDbSettings _sqlServerDbSettings;
    private readonly bool _withinTransaction;
    private bool _committed;
    private SqlConnection _sqlConnection;
    private SqlTransaction _sqlTransaction;
    private AccessToken _token;

    public DbConnectionContext(SqlServerDbSettings sqlServerDbSettings, bool withinTransaction)
    {
        Guard.Argument(sqlServerDbSettings).NotNull();
        _sqlServerDbSettings = sqlServerDbSettings;
        _withinTransaction = withinTransaction;
    }

    public string Schema => _sqlServerDbSettings.Schema;

    public void Commit()
    {
        if (_sqlTransaction is object)
        {
            _sqlTransaction.Commit();
            _committed = true;
        }
    }

    public SqlCommand CreateCommand()
    {
        var dbCommand = GetDbConnection().CreateCommand();

        if (_withinTransaction)
        {
            dbCommand.Transaction = GetDbTransaction();
        }

        return dbCommand;
    }

    public void Dispose()
    {
        if (_sqlTransaction is object)
        {
            if (!_committed)
            {
                Rollback();
            }

            _sqlTransaction.Dispose();
        }

        if (_sqlConnection is object)
        {
            _sqlConnection.Dispose();
        }
    }

    public void Rollback()
    {
        if (_sqlTransaction is object)
        {
            _sqlTransaction.Rollback();
        }
    }

    private SqlConnection GetDbConnection()
    {
        if (_sqlConnection is not null && _token.ExpiresOn.AddMinutes(-5) >= DateTimeOffset.UtcNow)
            return _sqlConnection;

        _sqlConnection = new SqlConnection(_sqlServerDbSettings.ConnectionString);
        _token = _sqlServerDbSettings.AccessTokenProvider();
        _sqlConnection.AccessToken = _token.Token;
        _sqlConnection.Open();
        //_sqlConnection.ChangeDatabase(_sqlServerDbSettings.DatabaseName);

        return _sqlConnection;
    }

    private SqlTransaction GetDbTransaction()
    {
        if (_sqlTransaction is null)
        {
            _sqlTransaction = GetDbConnection().BeginTransaction();
        }

        return _sqlTransaction;
    }
}