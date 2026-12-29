using SalesSystem.Common;
using SalesSystem.Common.Enums;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Desktop.Services.Interfaces;

public interface IProductDesktopService
{
    Result<IReadOnlyList<ProductDto>> GetAll(string? search = null, int? categoryId = null, bool includeInactive = false);
    Result<ProductDto> GetById(int id);
    Result<ProductDto> GetByBarcode(string barcode);
    /// <summary>Resolves a scanned barcode to product + unit + factor via ProductUnits.Barcode; Arabic Result.Failure when not found.</summary>
    Result<BarcodeResolutionDto> ResolveBarcode(string barcode);
    Result<ProductDto> Create(CreateProductRequest r);
    Result<ProductDto> Update(int id, UpdateProductRequest r);
    Result Deactivate(int id);
    Result Reactivate(int id);

    // ── Product Units ────────────────────────────────────────────────────────
    Result<IReadOnlyList<ProductUnitDto>> GetProductUnits(int productId);
    Result<ProductUnitDto> AddProductUnit(int productId, AddProductUnitRequest r);
    Result<ProductUnitDto> UpdateProductUnit(int productId, int productUnitId, UpdateProductUnitRequest r);
    Result DeleteProductUnit(int productId, int productUnitId, DeleteStrategy strategy = DeleteStrategy.Permanent);
}
