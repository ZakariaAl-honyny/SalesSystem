using Microsoft.Extensions.Logging;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Services;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;
using SalesSystem.Models;
using SalesSystem.Common.Exceptions;

namespace SalesSystem.Business.Services;

public class ProductCategoryService : IProductCategoryService
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<ProductCategoryService> _logger;

    public ProductCategoryService(IUnitOfWork uow, ILogger<ProductCategoryService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public Result<List<ProductCategoryDto>> GetAll(bool includeInactive = false)
    {
        try
        {
            var categories = _uow.ProductCategories.ToList(
                predicate: null,
                queryConfig: null,
                ignoreQueryFilters: includeInactive);
            var dtos = categories.Select(MapToDto).ToList();
            return Result<List<ProductCategoryDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all product categories");
            return Result<List<ProductCategoryDto>>.Failure("حدث خطأ أثناء استرجاع قائمة التصنيفات");
        }
    }

    public Result<ProductCategoryDto> GetById(int id)
    {
        try
        {
            var category = _uow.ProductCategories.FirstOrDefaultIgnoreFilters(c => c.Id == id);
            if (category == null)
                return Result<ProductCategoryDto>.Failure("التصنيف غير موجود", ErrorCodes.NotFound);

            return Result<ProductCategoryDto>.Success(MapToDto(category));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving product category {Id}", id);
            return Result<ProductCategoryDto>.Failure("حدث خطأ أثناء استرجاع بيانات التصنيف");
        }
    }

    public Result<ProductCategoryDto> Create(CreateProductCategoryRequest request)
    {
        try
        {
            // Check for duplicate name
            var duplicateName = _uow.ProductCategories.Any(c => c.Name == request.Name);
            if (duplicateName)
                return Result<ProductCategoryDto>.Failure("اسم التصنيف مستخدم بالفعل", ErrorCodes.DuplicateEntry);

            var category = ProductCategory.Create(request.Name, request.Description);

            _uow.ProductCategories.Add(category);
            _uow.SaveChanges();

            _logger.LogInformation(
                "Product category created: {Name} (ID: {Id})",
                category.Name, category.Id);

            return Result<ProductCategoryDto>.Success(MapToDto(category));
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain rule violation creating product category: {Message}", ex.Message);
            return Result<ProductCategoryDto>.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating product category");
            return Result<ProductCategoryDto>.Failure("حدث خطأ أثناء إنشاء التصنيف");
        }
    }

    public Result<ProductCategoryDto> Update(int id, UpdateProductCategoryRequest request)
    {
        try
        {
            var category = _uow.ProductCategories.FirstOrDefaultIgnoreFilters(c => c.Id == id);
            if (category == null)
                return Result<ProductCategoryDto>.Failure("التصنيف غير موجود", ErrorCodes.NotFound);

            // Check for duplicate name (excluding current)
            var duplicateName = _uow.ProductCategories.Any(c => c.Name == request.Name && c.Id != id);
            if (duplicateName)
                return Result<ProductCategoryDto>.Failure("اسم التصنيف مستخدم بالفعل", ErrorCodes.DuplicateEntry);

            if (!request.IsActive && category.IsActive &&
                _uow.Products.Any(p => p.CategoryId == id))
                return Result<ProductCategoryDto>.Failure("لا يمكن تعطيل التصنيف لأنه مرتبط بأصناف");

            category.Update(request.Name, request.Description);

            if (request.IsActive && !category.IsActive)
                category.Restore();
            else if (!request.IsActive && category.IsActive)
                category.MarkAsDeleted();

            _uow.SaveChanges();

            _logger.LogInformation("Product category updated: {Name} (ID: {Id})", category.Name, id);

            return Result<ProductCategoryDto>.Success(MapToDto(category));
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain rule violation updating product category {Id}: {Message}", id, ex.Message);
            return Result<ProductCategoryDto>.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating product category {Id}", id);
            return Result<ProductCategoryDto>.Failure("حدث خطأ أثناء تحديث بيانات التصنيف");
        }
    }

    public Result Deactivate(int id)
    {
        try
        {
            var category = _uow.ProductCategories.GetById(id);
            if (category == null)
                return Result.Failure("التصنيف غير موجود", ErrorCodes.NotFound);

            if (_uow.Products.Any(p => p.CategoryId == id))
                return Result.Failure("لا يمكن تعطيل التصنيف لأنه مرتبط بأصناف");

            category.MarkAsDeleted();
            _uow.SaveChanges();

            _logger.LogInformation("Product category deactivated: {Name} (ID: {Id})", category.Name, id);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain rule violation deactivating product category {Id}: {Message}", id, ex.Message);
            return Result.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deactivating product category {Id}", id);
            return Result.Failure("حدث خطأ أثناء إلغاء تنشيط التصنيف");
        }
    }

    public Result Reactivate(int id)
    {
        try
        {
            var category = _uow.ProductCategories.FirstOrDefaultIgnoreFilters(c => c.Id == id);
            if (category == null)
                return Result.Failure("التصنيف غير موجود", ErrorCodes.NotFound);

            category.Restore();
            _uow.SaveChanges();

            _logger.LogInformation("Product category reactivated: {Name} (ID: {Id})", category.Name, id);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain rule violation reactivating product category {Id}: {Message}", id, ex.Message);
            return Result.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reactivating product category {Id}", id);
            return Result.Failure("حدث خطأ أثناء استعادة التصنيف");
        }
    }

    private static ProductCategoryDto MapToDto(ProductCategory category)
    {
        return new ProductCategoryDto(
            category.Id,
            category.Name,
            category.Description,
            category.IsActive,
            category.CreatedByUserName,
            category.UpdatedByUserName
        );
    }
}
