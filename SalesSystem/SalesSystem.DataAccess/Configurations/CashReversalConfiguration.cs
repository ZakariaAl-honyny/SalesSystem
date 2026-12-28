using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalesSystem.Common.Enums;
using SalesSystem.Models;

namespace SalesSystem.DataAccess.Configurations;

/// <summary>
/// EF Core configuration for <see cref="CashReversal"/> — جدول <c>CashReversals</c> (TASK-084).
/// جدول جديد كلياً (زيادة آمنة — RULE-N198): DocumentNo فريد · Direction · الطرف · المبلغ · الصندوق.
/// </summary>
public class CashReversalConfiguration : IEntityTypeConfiguration<CashReversal>
{
    public void Configure(EntityTypeBuilder<CashReversal> builder)
    {
        builder.ToTable("CashReversals");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.DocumentNo)
            .IsRequired();

        builder.Property(x => x.Direction)
            .HasConversion<byte>()
            .HasColumnType("tinyint")
            .IsRequired();

        builder.Property(x => x.OriginalDocumentId)
            .IsRequired();

        builder.Property(x => x.PartyId)
            .IsRequired();

        builder.Property(x => x.OriginalInvoiceId)
            .IsRequired(false);

        builder.Property(x => x.Amount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.CashBoxId)
            .IsRequired();

        builder.Property(x => x.PaymentMethod)
            .HasConversion<byte>()
            .HasColumnType("tinyint")
            .IsRequired();

        builder.Property(x => x.ReversalDate)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.Notes)
            .HasMaxLength(500)
            .IsRequired(false);

        builder.Property(x => x.ThirdPartyId)
            .IsRequired(false);

        builder.Property(x => x.ThirdPartyKind)
            .HasColumnType("tinyint")
            .IsRequired(false);

        builder.Property(x => x.Status)
            .HasConversion<byte>()
            .HasColumnType("tinyint")
            .IsRequired();

        // نوع المستند الأصلي مُشتق من Direction — لا عمود في القاعدة
        builder.Ignore(x => x.OriginalDocumentKind);

        // FK to CashBox (الطرف/المستند الأصلي/الفاتورة متعددو الأنواع — بلا FK)
        builder.HasOne(x => x.CashBox)
            .WithMany()
            .HasForeignKey(x => x.CashBoxId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.DocumentNo)
            .IsUnique()
            .HasDatabaseName("IX_CashReversals_DocumentNo");

        builder.HasIndex(x => x.OriginalDocumentId)
            .HasDatabaseName("IX_CashReversals_OriginalDocumentId");

        builder.HasIndex(x => x.OriginalInvoiceId)
            .HasDatabaseName("IX_CashReversals_OriginalInvoiceId");

        builder.HasIndex(x => x.PartyId)
            .HasDatabaseName("IX_CashReversals_PartyId");

        builder.HasIndex(x => x.CashBoxId)
            .HasDatabaseName("IX_CashReversals_CashBoxId");

        builder.HasQueryFilter(x => x.Status != InvoiceStatus.Cancelled);

        // زيادة آمنة (جدول جديد) — المبلغ موجب دائماً
        builder.ToTable(t => t.HasCheckConstraint("CHK_CashReversals_Amount_Positive", "[Amount] > 0"));
    }
}
