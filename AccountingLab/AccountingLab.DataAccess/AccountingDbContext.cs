using AccountingLab.Domain;
using Microsoft.EntityFrameworkCore;

namespace AccountingLab.Data;

/// <summary>
/// سياق قاعدة البيانات المحاسبية: دليل الحسابات والقيود اليومية وسطورها.
/// </summary>
public class AccountingDbContext : DbContext
{
    public AccountingDbContext(DbContextOptions<AccountingDbContext> options) : base(options) { }

    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<JournalEntry> JournalEntries => Set<JournalEntry>();
    public DbSet<JournalEntryLine> JournalEntryLines => Set<JournalEntryLine>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        => modelBuilder.ApplyConfigurationsFromAssembly(typeof(AccountingDbContext).Assembly);
}
