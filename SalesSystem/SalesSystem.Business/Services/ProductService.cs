using System.Linq.Expressions;
using Microsoft.Extensions.Logging;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Services;
using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Requests;
using SalesSystem.Models;
using SalesSystem.Common.Enums;
using SalesSystem.Common.Exceptions;

namespace SalesSystem.Business.Services;

/// <summary>
/// Product service aligned to the new 65-table schema.
/// - Prices via ProductUnits (SalePrice / WholesalePrice / CostPrice / MaxDiscountAmount)
/// - Cost via InventoryBatches (FIFO/FEFO, weighted average)
/// - ImagePath on Product (single image, no separate ProductImages table)
/// - Expiry tracked via InventoryBatches, not Product
/// - Barcode on ProductUnits (per-unit barcode, not on Product entity)
/// </summary>
public class ProductService : IProductService
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<ProductService> _logger;

    public ProductService(
        IUnitOfWork uow,
        ILogger<ProductService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public Result<ProductDto> GetById(int id)
    {
        var product = _uow.Products.FirstOrDefaultIgnoreFilters(
            p => p.Id == id, "ProductCategory", "Units", "WarehouseStocks");

        if (product == null)
            return Result<ProductDto>.Failure("المنتج غير موجود", ErrorCodes.NotFound);

        return Result<ProductDto>.Success(MapToDto(product));
    }

    public Result<PagedResult<ProductDto>> GetAll(
        string? search, int? categoryId, int page, int pageSize,
        bool includeInactive = false)
    {
        Expression<Func<Product, bool>> predicate = p =>
            (string.IsNullOrWhiteSpace(search) || p.Name.Contains(search)) &&
            (!categoryId.HasValue || p.CategoryId == categoryId.Value);

        var includes = new[] { "ProductCategory", "Units", "WarehouseStocks" };

        var (items, total) = _uow.Products.GetPaged(
            predicate, q => q.OrderBy(p => p.Name), page, pageSize, includeInactive, includes);

        var dtos = items.Select(MapToDto).ToList();
        return Result<PagedResult<ProductDto>>.Success(
            PagedResult<ProductDto>.Create(dtos, total, page, pageSize));
    }

    public Result<ProductDto> Create(CreateProductRequest request)
    {
        try
        {
            if (_uow.Products.Any(p => p.Name == request.Name))
                return Result<ProductDto>.Failure("اسم الصنف مستخدم بالفعل", ErrorCodes.DuplicateEntry);

            // ─── Create product entity ────────────────────────────────────
            var product = Product.Create(
                name: request.Name,
                categoryId: request.CategoryId,
                description: request.Description,
                reorderLevel: request.ReorderLevel,
                trackExpiry: request.TrackExpiry,
                imagePath: request.ImagePath,
                foreignName: request.ForeignName,
                locationInStore: request.LocationInStore,
                expiryAlertDays: request.ExpiryAlertDays
            );

            _uow.Products.Add(product);
            _uow.SaveChanges();

            _logger.LogInformation("Product created: {ProductName} (ID: {ProductId})", product.Name, product.Id);

            return GetById(product.Id);
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain rule violation while creating product");
            return Result<ProductDto>.Failure(ex.Message, ErrorCodes.ValidationError);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid argument while creating product");
            return Result<ProductDto>.Failure(ex.Message, ErrorCodes.ValidationError);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error occurred while creating product");
            return Result<ProductDto>.Failure("حدث خطأ غير متوقع أثناء إضافة المنتج.");
        }
    }

    public Result<ProductDto> Update(int id, UpdateProductRequest request)
    {
        try
        {
            var product = _uow.Products.FirstOrDefaultIgnoreFilters(p => p.Id == id);
            if (product == null)
                return Result<ProductDto>.Failure("المنتج غير موجود", ErrorCodes.NotFound);

            if (_uow.Products.Any(p => p.Name == request.Name && p.Id != id))
                return Result<ProductDto>.Failure("اسم الصنف مستخدم بالفعل", ErrorCodes.DuplicateEntry);

            product.Update(
                name: request.Name,
                categoryId: request.CategoryId,
                description: request.Description,
                reorderLevel: request.ReorderLevel,
                trackExpiry: request.TrackExpiry,
                imagePath: request.ImagePath,
                foreignName: request.ForeignName,
                locationInStore: request.LocationInStore,
                expiryAlertDays: request.ExpiryAlertDays
            );

            if (request.IsActive != product.IsActive)
            {
                if (request.IsActive) product.Restore();
                else product.MarkAsDeleted();
            }

            _uow.SaveChanges();

            _logger.LogInformation("Product updated: {ProductName} (ID: {ProductId})", product.Name, product.Id);

            return GetById(product.Id);
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain rule violation while updating product {Id}", id);
            return Result<ProductDto>.Failure(ex.Message, ErrorCodes.ValidationError);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid argument while updating product {Id}", id);
            return Result<ProductDto>.Failure(ex.Message, ErrorCodes.ValidationError);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error occurred while updating product {Id}", id);
            return Result<ProductDto>.Failure("حدث خطأ غير متوقع أثناء تحديث بيانات المنتج.");
        }
    }

    public Result Delete(int id)
    {
        var product = _uow.Products.FirstOrDefaultIgnoreFilters(p => p.Id == id);
        if (product == null)
            return Result.Failure("المنتج غير موجود", ErrorCodes.NotFound);

        _uow.Products.SoftDelete(id);
        _uow.SaveChanges();

        _logger.LogInformation("Product soft-deleted: {ProductId}", id);
        return Result.Success();
    }

    public Result PermanentDelete(int id)
    {
        var product = _uow.Products.FirstOrDefaultIgnoreFilters(p => p.Id == id);
        if (product == null)
            return Result.Failure("المنتج غير موجود", ErrorCodes.NotFound);

        var hasSalesItems = _uow.SalesInvoiceLines.Any(i => i.ProductId == id);
        if (hasSalesItems)
            return Result.Failure("لا يمكن حذف المنتج نهائياً لأنه مرتبط بعمليات بيع");

        var hasPurchaseItems = _uow.PurchaseInvoiceLines.Any(i => i.ProductId == id);
        if (hasPurchaseItems)
            return Result.Failure("لا يمكن حذف المنتج نهائياً لأنه مرتبط بعمليات شراء");

        try
        {
            _uow.Products.HardDelete(id);
            _uow.SaveChanges();

            _logger.LogInformation("Product permanently deleted: {ProductId}", id);
            return Result.Success();
        }
        catch (Exception ex) when (ex.GetType().Name.Contains("DbUpdate") || ex.GetType().Name.Contains("Sql"))
        {
            _logger.LogError(ex, "Failed to permanently delete product {ProductId} due to database constraint", id);
            return Result.Failure("لا يمكن حذف المنتج نهائياً. قد يكون مرتبطاً ببيانات أخرى في النظام.");
        }
    }

    public Result Reactivate(int id)
    {
        var product = _uow.Products.FirstOrDefaultIgnoreFilters(p => p.Id == id);
        if (product == null)
            return Result.Failure("المنتج غير موجود", ErrorCodes.NotFound);

        if (product.IsActive)
            return Result.Failure("المنتج نشط بالفعل");

        return _uow.ExecuteTransaction<Result>(() =>
        {
            try
            {
                product.Restore();
                _uow.SaveChanges();

                _logger.LogInformation("Product reactivated: {ProductId}", id);
                return Result.Success();
            }
            catch (DomainException ex)
            {
                return Result.Failure(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reactivating product {Id}", id);
                return Result.Failure("حدث خطأ أثناء إعادة تنشيط المنتج.");
            }
        });
    }

    public Result<ProductDto> GetByBarcode(string barcode)
    {
        if (string.IsNullOrWhiteSpace(barcode))
            return Result<ProductDto>.Failure("الباركود مطلوب", ErrorCodes.ValidationError);

        var unit = _uow.ProductUnits.FirstOrDefault(
            u => u.Barcode != null && u.Barcode == barcode.Trim(), "Product", "Unit");

        if (unit == null)
        {
            _logger.LogWarning("Product unit not found by barcode: {Barcode}", barcode);
            return Result<ProductDto>.Failure("الباركود غير موجود", ErrorCodes.NotFound);
        }

        _logger.LogInformation("Barcode resolved via ProductUnit: {Barcode} → ProductId: {ProductId}",
            barcode, unit.ProductId);
        return GetById(unit.ProductId);
    }

    private static ProductDto MapToDto(Product p)
    {
        return new ProductDto(
            p.Id,
            p.Name,
            p.CategoryId,
            p.ProductCategory?.Name,
            p.Description,
            p.ReorderLevel,
            p.TrackExpiry,
            p.ImagePath,
            p.IsActive,
            Barcode: p.Units?.FirstOrDefault(u => u.IsBaseUnit)?.Barcode ?? p.Units?.FirstOrDefault()?.Barcode,
            CurrentStock: p.WarehouseStocks?.Sum(s => s.Quantity) ?? 0m,
            ForeignName: p.ForeignName,
            LocationInStore: p.LocationInStore,
            ExpiryAlertDays: p.ExpiryAlertDays,
            CreatedByUserName: p.CreatedByUserName,
            UpdatedByUserName: p.UpdatedByUserName
        );
    }
}
