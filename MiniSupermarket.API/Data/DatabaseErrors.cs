using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace MiniSupermarket.API.Data;

internal static class DatabaseErrors
{
    internal static bool IsDuplicate(DbUpdateException error) =>
        error.InnerException is SqlException { Number: 2601 or 2627 };

    internal static bool IsReferenceConflict(DbUpdateException error) =>
        error.InnerException is SqlException { Number: 547 };
}
