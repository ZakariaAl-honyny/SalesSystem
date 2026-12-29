using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Business.Interfaces.Services;

public interface IProductCategoryService
{
    Result<List<ProductCategoryDto>> GetAll(bool includeInactive = false);
    Result<ProductCategoryDto> GetById(int id);
    Result<ProductCategoryDto> Create(CreateProductCategoryRequest request);
    Result<ProductCategoryDto> Update(int id, UpdateProductCategoryRequest request);
    Result Deactivate(int id);
    Result Reactivate(int id);
}
