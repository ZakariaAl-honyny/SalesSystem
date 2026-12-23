using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalesSystem.Models;

namespace SalesSystem.DataAccess.Configurations;

/// <summary>
/// EF Core configuration for <see cref="InventoryTransactionLineBatch"/>.
/// Maps to "InventoryTransactionLineBatches" table.
/// Schema: int PK, int InventoryTransactionLineId FK (NOT NULL),
/// int InventoryBatchId FK (NOT NULL), decimal(18,3) Quantity (NOT NULL, CHECK Quantity &gt; 0).
/// Entity (no audit).
/// </summary>
public class InventoryTransactionLineBatchConfiguration : IEntityTypeConfiguration<InventoryTransactionLineBatch>
{
    public void Configure(EntityTypeBuilder<InventoryTransactionLineBatch> builder)
    {
        builder.ToTable("InventoryTransactionLineBatches");
        builder.HasKey(x => x.Id);

        // Properties
        builder.Property(x => x.Quantity)
            .HasPrecision(18, 3)
            .IsRequired()
            .HasComment("الكمية المخصصة من الدفعة (بالوحدة الأساسية)");

        // CHECK constraints
        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CHK_InvTxLineBatches_Quantity_Positive",
                "[Quantity] > 0");
        });

        // Relationships
        builder.HasOne(x => x.InventoryTransactionLine)
            .WithMany(l => l.BatchAllocations)
            .HasForeignKey(x => x.InventoryTransactionLineId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.InventoryBatch)
            .WithMany()
            .HasForeignKey(x => x.InventoryBatchId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(x => x.InventoryTransactionLineId)
            .HasDatabaseName("IX_InvTxLineBatches_LineId");

        builder.HasIndex(x => x.InventoryBatchId)
            .HasDatabaseName("IX_InvTxLineBatches_BatchId");
    }
}
