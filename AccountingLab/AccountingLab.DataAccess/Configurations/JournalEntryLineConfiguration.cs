using AccountingLab.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AccountingLab.Data.Configurations;

public class JournalEntryLineConfiguration : IEntityTypeConfiguration<JournalEntryLine>
{
    public void Configure(EntityTypeBuilder<JournalEntryLine> builder)
    {
        builder.ToTable("JournalEntryLines", t => t.HasCheckConstraint(
            "CK_JournalEntryLines_Amount",
            "[Debit] >= 0 AND [Credit] >= 0 AND (([Debit] > 0 AND [Credit] = 0) OR ([Credit] > 0 AND [Debit] = 0))"));

        builder.HasKey(l => l.Id);

        builder.Property(l => l.Debit).HasPrecision(18, 2).IsRequired();
        builder.Property(l => l.Credit).HasPrecision(18, 2).IsRequired();
        builder.Property(l => l.Description).HasMaxLength(300);

        // لا يُحذف حساب له سطور قيود.
        builder.HasOne(l => l.Account)
            .WithMany(a => a.JournalLines)
            .HasForeignKey(l => l.AccountId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
