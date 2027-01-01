using AccountingLab.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AccountingLab.Data.Configurations;

public class JournalEntryConfiguration : IEntityTypeConfiguration<JournalEntry>
{
    public void Configure(EntityTypeBuilder<JournalEntry> builder)
    {
        builder.ToTable("JournalEntries");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.EntryNumber).IsRequired().HasMaxLength(30);
        builder.Property(e => e.Description).IsRequired().HasMaxLength(500);
        builder.Property(e => e.EntryDate).HasColumnType("datetime2").IsRequired();
        builder.Property(e => e.EntryType).HasConversion<byte>().IsRequired();
        builder.Property(e => e.Status).HasConversion<byte>().IsRequired();
        builder.Property(e => e.PostedAt).HasColumnType("datetime2");

        builder.HasIndex(e => e.EntryNumber).IsUnique();

        builder.HasMany(e => e.Lines)
            .WithOne(l => l.JournalEntry!)
            .HasForeignKey(l => l.JournalEntryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
