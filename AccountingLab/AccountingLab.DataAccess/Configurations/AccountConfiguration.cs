using AccountingLab.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AccountingLab.Data.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("Accounts");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.AccountCode).IsRequired().HasMaxLength(20);
        builder.Property(a => a.NameAr).IsRequired().HasMaxLength(200);
        builder.Property(a => a.Description).HasMaxLength(500);
        builder.Property(a => a.Nature).HasConversion<byte>().IsRequired();
        builder.Property(a => a.Level).IsRequired();
        builder.Property(a => a.IsLeaf).IsRequired();
        builder.Property(a => a.IsActive).IsRequired();

        builder.HasIndex(a => a.AccountCode).IsUnique();

        // شجرة الحسابات: حذف حساب أب لا يحذف أبناءه.
        builder.HasOne(a => a.Parent)
            .WithMany(a => a.Children)
            .HasForeignKey(a => a.ParentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
