using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;
using SalesSystem.Common.Enums;

namespace SalesSystem.Business.Interfaces.Services;

public interface IProductUnitService
{
    Result<List<ProductUnitDto>> GetByProductId(int productId);
    Result<ProductUnitDto> AddUnit(int productId, AddProductUnitRequest req);
    Result<ProductUnitDto> UpdateUnit(int productId, int unitId, UpdateProductUnitRequest req);
    Result DeleteUnit(int productId, int unitId, DeleteStrategy strategy);
    Result<BarcodeResolutionDto> ResolveBarcode(string barcode);
}
