using System.Data;
using Microsoft.Data.SqlClient;

namespace PrajaBhavan.Api.Database;
internal static class SqlProcedure
{
    public static SqlCommand Create(string procedureName, SqlConnection connection) =>
        new(procedureName, connection) { CommandType = CommandType.StoredProcedure };
}