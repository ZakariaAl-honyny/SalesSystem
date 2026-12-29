using Microsoft.Extensions.Logging;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Services;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;
using SalesSystem.Models;
using SalesSystem.Common.Exceptions;

namespace SalesSystem.Business.Services;

public class InventoryBatchService : IInventoryBatchService
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<InventoryBatchService> _logger;

    public InventoryBatchService(
        IUnitOfWork uow,
        ILogger<InventoryBatchService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public Result<List<InventoryBatchDto>> GetByProduct(int productId, int? warehouseId)
    {
        try
        {
            var batches = _uow.InventoryBatches.ToList(
                b => b.ProductId == productId && (!warehouseId.HasValue || b.WarehouseId == warehouseId.Value),
                q => q.OrderByDescending(b => b.CreatedAt),
                includePaths: new[] { "Product", "Warehouse" });

            var dtos = batches.Select(MapToDto).ToList();
            return Result<List<InventoryBatchDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving batches for product {ProductId}", productId);
            return Result<List<InventoryBatchDto>>.Failure("حدث خطأ أثناء استرجاع الدفعات");
        }
    }

    public Result<InventoryBatchDto> GetById(int id)
    {
        try
        {
            var batch = _uow.InventoryBatches.FirstOrDefault(
                b => b.Id == id, "Product", "Warehouse");

            if (batch == null)
                return Result<InventoryBatchDto>.Failure("الدفعة غير موجودة", ErrorCodes.NotFound);

            return Result<InventoryBatchDto>.Success(MapToDto(batch));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving inventory batch {Id}", id);
            return Result<InventoryBatchDto>.Failure("حدث خطأ أثناء استرجاع الدفعة");
        }
    }

    public Result<InventoryBatchDto> Create(CreateInventoryBatchRequest request, int userId)
    {
        // R-3 (RULE-N209): batches are only created by posting a document (purchase / opening / adjustment)
        _logger.LogWarning("Direct inventory batch creation rejected (R-3/RULE-N209) by User {UserId}", userId);
        return Result<InventoryBatchDto>.Failure(
            "لا يمكن إنشاء دفعة مباشرة — استخدم فاتورة شراء أو رصيد افتتاحي/تسوية");
    }

    public Result Deactivate(int id)
    {
        // R-3 (RULE-N209): batches are tied to their documents and are never hard-deleted
        _logger.LogWarning("Inventory batch {Id} delete rejected (R-3/RULE-N209)", id);
        return Result.Failure(
            "لا يمكن حذف دفعة مخزون — الدفعات مرتبطة بمستنداتها ولا تُحذف");
    }

    // ─── Mapping ─────────────────────────────────

    private static InventoryBatchDto MapToDto(InventoryBatch batch) => new(
        batch.Id,
        batch.ProductId,
        batch.Product?.Name,
        batch.PurchaseInvoiceId,
        batch.PurchaseInvoiceLineId,
        batch.WarehouseId,
        batch.Warehouse?.Name,
        batch.QuantityReceived,
        batch.QuantityRemaining,
        batch.UnitCost,
        batch.ExpiryDate);
}
