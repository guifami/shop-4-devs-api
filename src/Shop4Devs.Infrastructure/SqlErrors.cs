using Microsoft.Data.SqlClient;

namespace Shop4Devs.Infrastructure;

/// <summary>Only the database can tell these apart without a race between two requests.</summary>
internal static class SqlErrors
{
    extension(SqlException exception)
    {
        public bool IsDuplicate => exception.Number is 2627;

        public bool IsBrokenReference => exception.Number is 547;
    }
}
