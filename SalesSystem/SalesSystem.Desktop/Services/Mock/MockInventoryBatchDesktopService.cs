using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// محاكاة خدمة دفعات المخزون — تعيد بيانات من MockInventoryData.
/// </summary>
/// <remarks>
/// RULE-N167 — تكافؤ الرفض: الصنف/المخزن إلزاميان · كمية الدفعة أكبر من صفر.
/// «رقم الدفعة» هو معرّفها الرقمي <c>Id</c> (1, 2, 3…) — لا حقل نصي لرقم الدفعة.
/// </remarks>
public class MockInventoryBatchDesktopService : IInventoryBatchDesktopService
{
    public Result<IReadOnlyList<InventoryBatchDto>> GetByProduct(int productId, int? warehouseId = null)
    {
        IEnumerable<InventoryBatchDto> query = MockInventoryData.Batches
            .Where(b => b.ProductId == productId);

        if (warehouseId.HasValue)
            query = query.Where(b => b.WarehouseId == warehouseId.Value);

        return Result<IReadOnlyList<InventoryBatchDto>>.Success(query.ToList().AsReadOnly());
    }

    public Result<InventoryBatchDto> GetById(int id)
    {
        var batch = MockInventoryData.Batches.FirstOrDefault(b => b.Id == id);
        return batch is null
            ? Result<InventoryBatchDto>.Failure("الدفعة غير موجودة")
            : Result<InventoryBatchDto>.Success(batch);
    }

    public Result<InventoryBatchDto> Create(CreateInventoryBatchRequest request)
    {
        try
        {
            // RULE-N167 — الحقول الإلزامية.
            if (request.ProductId <= 0)
                return Result<InventoryBatchDto>.Failure("الصنف مطلوب");

            if (request.WarehouseId <= 0)
                return Result<InventoryBatchDto>.Failure("المخزن مطلوب");

            // RULE-N167 — كمية الدفعة أكبر من صفر.
            if (request.QuantityReceived <= 0m)
                return Result<InventoryBatchDto>.Failure("الكمية يجب أن تكون أكبر من صفر");

            var nextId = MockInventoryData.Batches.Select(b => b.Id).DefaultIfEmpty(0).Max() + 1;
            var product = MockData.Products.FirstOrDefault(p => p.Id == request.ProductId);
            var warehouse = MockData.Warehouses.FirstOrDefault(w => w.Id == request.WarehouseId);

            var batch = new InventoryBatchDto(
                Id: nextId,
                ProductId: request.ProductId,
                ProductName: product?.Name ?? $"منتج {request.ProductId}",
                PurchaseInvoiceId: request.PurchaseInvoiceId,
                PurchaseInvoiceLineId: request.PurchaseInvoiceLineId,
                WarehouseId: request.WarehouseId,
                WarehouseName: warehouse?.Name ?? $"مستودع {request.WarehouseId}",
                QuantityReceived: request.QuantityReceived,
                QuantityRemaining: request.QuantityReceived,
                UnitCost: request.UnitCost,
                ExpiryDate: request.ExpiryDate);

            MockInventoryData.Batches.Add(batch);
            return Result<InventoryBatchDto>.Success(batch);
        }
        catch (Exception)
        {
            return Result<InventoryBatchDto>.Failure("تعذر حفظ الدفعة");
        }
    }

    public Result Deactivate(int id)
    {
        try
        {
            var existing = MockInventoryData.Batches.FirstOrDefault(b => b.Id == id);
            if (existing is null)
                return Result.Failure("الدفعة غير موجودة");

            // In mock mode, "deactivate" means setting QuantityRemaining to 0
            var index = MockInventoryData.Batches.IndexOf(existing);
            MockInventoryData.Batches[index] = existing with
            {
                QuantityRemaining = 0m
            };
            return Result.Success();
        }
        catch (Exception)
        {
            return Result.Failure("تعذر تعطيل الدفعة");
        }
    }
}
