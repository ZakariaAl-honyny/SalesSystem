using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AccountingLab.Data;

/// <summary>
/// يُستخدم من أداة dotnet ef فقط (تصميم/ترحيل) — الشاشات لا تستخدمه.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AccountingDbContext>
{
    private const string ConnectionString =
        "Server=.;Database=AccountingLearnDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";

    public AccountingDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AccountingDbContext>()
            .UseSqlServer(ConnectionString)
            .Options;

        return new AccountingDbContext(options);
    }
}
