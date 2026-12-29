using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Requests;

namespace SalesSystem.Business.Interfaces.Services;

/// <summary>
/// Product service aligned to new 65-table schema.
/// - Prices via ProductUnits
/// - Cost via InventoryBatches (FIFO/weighted average)
/// - ImagePath on Product (single field, no separate table)
/// - Expiry via InventoryBatches
/// </summary>
public interface IProductService
{
    Result<ProductDto> GetById(int id);
    Result<PagedResult<ProductDto>> GetAll(string? search, int? categoryId, int page, int pageSize, bool includeInactive = false);
    Result<ProductDto> Create(CreateProductRequest request);
    Result<ProductDto> Update(int id, UpdateProductRequest request);
    Result Delete(int id);
    Result PermanentDelete(int id);
    Result Reactivate(int id);
    Result<ProductDto> GetByBarcode(string barcode);
}
