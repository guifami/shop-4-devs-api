using System.Reflection;
using DbUp;

namespace Shop4Devs.Infrastructure;

/// <summary>Creates the database and runs the scripts of the Migrations folder that are still missing.</summary>
public static class DatabaseMigrator
{
    public static void Run(string connectionString)
    {
        EnsureDatabase.For.SqlDatabase(connectionString);

        var result = DeployChanges.To
            .SqlDatabase(connectionString)
            .WithScriptsEmbeddedInAssembly(Assembly.GetExecutingAssembly())
            .WithTransactionPerScript()
            .LogToConsole()
            .Build()
            .PerformUpgrade();

        if (!result.Successful)
        {
            throw new InvalidOperationException("The database could not be updated", result.Error);
        }
    }
}
