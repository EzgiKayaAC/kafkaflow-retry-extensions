using System;
using Azure.Core;

namespace KafkaFlow.Retry.SqlServer;

public static class RetryDurableDefinitionBuilderExtension
{
    public static RetryDurableDefinitionBuilder WithSqlServerDataProvider(
        this RetryDurableDefinitionBuilder retryDurableDefinitionBuilder,
        string connectionString,
        string schema,
        Func<AccessToken> accessTokenProvider)
    {
        retryDurableDefinitionBuilder.WithRepositoryProvider(
            new SqlServerDbDataProviderFactory()
                .Create(
                    new SqlServerDbSettings(
                        connectionString,
                        schema,
                        accessTokenProvider)
                )
        );

        return retryDurableDefinitionBuilder;
    }

    public static RetryDurableDefinitionBuilder WithSqlServerDataProvider(
        this RetryDurableDefinitionBuilder retryDurableDefinitionBuilder,
        string connectionString,
        string databaseName,
        string schema)
    {
        retryDurableDefinitionBuilder.WithRepositoryProvider(
            new SqlServerDbDataProviderFactory()
                .Create(
                    new SqlServerDbSettings(
                        connectionString,
                        databaseName,
                        schema)
                )
        );

        return retryDurableDefinitionBuilder;
    }

    public static RetryDurableDefinitionBuilder WithSqlServerDataProvider(
        this RetryDurableDefinitionBuilder retryDurableDefinitionBuilder,
        string connectionString,
        string databaseName)
    {
        retryDurableDefinitionBuilder.WithRepositoryProvider(
            new SqlServerDbDataProviderFactory()
                .Create(
                    new SqlServerDbSettings(
                        connectionString,
                        databaseName)
                )
        );

        return retryDurableDefinitionBuilder;
    }
}