using SalesSystem.Common.Enums;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

/// <summary>
/// غلاف مباشر لخدمة المنتجات (منتجات + وحدات) — يستدعي طبقة الأعمال داخل نفس العملية (بدون HTTP).
/// </summary>
public class DirectProductService : IProductDesktopService
{
    private readonly BizInterfaces.IProductService _products;
    private readonly BizInterfaces.IProductUnitService _productUnits;

    public DirectProductService(
        BizInterfaces.IProductService products,
        BizInterfaces.IProductUnitService productUnits)
    {
        _products = products;
        _productUnits = productUnits;
    }

    public Result<IReadOnlyList<ProductDto>> GetAll(
        string? search = null, int? categoryId = null, bool includeInactive = false)
    {
        try
        {
            // PagedResult<ProductDto> → IReadOnlyList<ProductDto>
            var r = _products.GetAll(search, categoryId, 1, int.MaxValue, includeInactive);
            return r.IsSuccess
                ? Result<IReadOnlyList<ProductDto>>.Success(r.Value!.Items.ToList())
                : Result<IReadOnlyList<ProductDto>>.Failure(r.Error ?? "تعذر تحميل قائمة المنتجات", r.ErrorCode);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectProductService.GetAll failed");
            return Result<IReadOnlyList<ProductDto>>.Failure("تعذر تحميل قائمة المنتجات", ErrorCodes.InvalidOperation);
        }
    }

    public Result<ProductDto> GetById(int id)
    {
        try
        {
            return _products.GetById(id);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectProductService.GetById failed for Id={Id}", id);
            return Result<ProductDto>.Failure("تعذر تحميل بيانات المنتج", ErrorCodes.InvalidOperation);
        }
    }

    public Result<ProductDto> GetByBarcode(string barcode)
    {
        try
        {
            return _products.GetByBarcode(barcode);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectProductService.GetByBarcode failed for Barcode={Barcode}", barcode);
            return Result<ProductDto>.Failure("تعذر تحميل المنتج بالباركود", ErrorCodes.InvalidOperation);
        }
    }

    public Result<BarcodeResolutionDto> ResolveBarcode(string barcode)
    {
        try
        {
            return _productUnits.ResolveBarcode(barcode);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectProductService.ResolveBarcode failed for Barcode={Barcode}", barcode);
            return Result<BarcodeResolutionDto>.Failure("تعذر البحث بالباركود", ErrorCodes.InvalidOperation);
        }
    }

    public Result<ProductDto> Create(CreateProductRequest r)
    {
        try
        {
            return _products.Create(r);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectProductService.Create failed");
            return Result<ProductDto>.Failure("تعذر إضافة المنتج", ErrorCodes.InvalidOperation);
        }
    }

    public Result<ProductDto> Update(int id, UpdateProductRequest r)
    {
        try
        {
            return _products.Update(id, r);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectProductService.Update failed for Id={Id}", id);
            return Result<ProductDto>.Failure("تعذر تحديث بيانات المنتج", ErrorCodes.InvalidOperation);
        }
    }

    public Result Deactivate(int id)
    {
        try
        {
            return _products.Delete(id);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectProductService.Deactivate failed for Id={Id}", id);
            return Result.Failure("تعذر تعطيل المنتج", ErrorCodes.InvalidOperation);
        }
    }

    public Result Reactivate(int id)
    {
        try
        {
            return _products.Reactivate(id);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectProductService.Reactivate failed for Id={Id}", id);
            return Result.Failure("تعذر إعادة تفعيل المنتج", ErrorCodes.InvalidOperation);
        }
    }

    // ─── وحدات المنتج ────────────────────────────────────────────────────────

    public Result<IReadOnlyList<ProductUnitDto>> GetProductUnits(int productId)
    {
        try
        {
            var r = _productUnits.GetByProductId(productId);
            return r.IsSuccess
                ? Result<IReadOnlyList<ProductUnitDto>>.Success(r.Value!.ToList())
                : Result<IReadOnlyList<ProductUnitDto>>.Failure(r.Error ?? "تعذر تحميل وحدات المنتج", r.ErrorCode);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectProductService.GetProductUnits failed for ProductId={ProductId}", productId);
            return Result<IReadOnlyList<ProductUnitDto>>.Failure("تعذر تحميل وحدات المنتج", ErrorCodes.InvalidOperation);
        }
    }

    public Result<ProductUnitDto> AddProductUnit(int productId, AddProductUnitRequest r)
    {
        try
        {
            return _productUnits.AddUnit(productId, r);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectProductService.AddProductUnit failed for ProductId={ProductId}", productId);
            return Result<ProductUnitDto>.Failure("تعذر إضافة وحدة المنتج", ErrorCodes.InvalidOperation);
        }
    }

    public Result<ProductUnitDto> UpdateProductUnit(int productId, int productUnitId, UpdateProductUnitRequest r)
    {
        try
        {
            return _productUnits.UpdateUnit(productId, productUnitId, r);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectProductService.UpdateProductUnit failed for ProductId={ProductId}, ProductUnitId={ProductUnitId}", productId, productUnitId);
            return Result<ProductUnitDto>.Failure("تعذر تحديث وحدة المنتج", ErrorCodes.InvalidOperation);
        }
    }

    public Result DeleteProductUnit(int productId, int productUnitId, DeleteStrategy strategy = DeleteStrategy.Permanent)
    {
        try
        {
            return _productUnits.DeleteUnit(productId, productUnitId, strategy);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectProductService.DeleteProductUnit failed for ProductId={ProductId}, ProductUnitId={ProductUnitId}", productId, productUnitId);
            return Result.Failure("تعذر حذف وحدة المنتج", ErrorCodes.InvalidOperation);
        }
    }
}
