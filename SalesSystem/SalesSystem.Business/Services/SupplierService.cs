using Microsoft.Extensions.Logging;
using SalesSystem.Business.Helpers;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Services;
using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Requests;
using SalesSystem.Models;
using SalesSystem.Common.Enums;
using SalesSystem.Common.Exceptions;

namespace SalesSystem.Business.Services;

public class SupplierService : ISupplierService
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<SupplierService> _logger;

    public SupplierService(
        IUnitOfWork uow,
        ILogger<SupplierService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public Result<SupplierDto> GetById(int id)
    {
        var supplier = _uow.Suppliers.FirstOrDefaultIgnoreFilters(
            s => s.Id == id);
        if (supplier == null)
            return Result<SupplierDto>.Failure("المورد غير موجود", ErrorCodes.NotFound);

        var balances = PartyBalanceCalculator.GetSupplierBalances(_uow, new[] { supplier.Id });
        return Result<SupplierDto>.Success(MapToDto(supplier, balances.GetValueOrDefault(supplier.Id, 0m)));
    }

    public Result<PagedResult<SupplierDto>> GetAll(string? search, int page, int pageSize, bool includeInactive = false)
    {
        System.Linq.Expressions.Expression<System.Func<Supplier, bool>>? predicate = null;

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search;
            predicate = sup => sup.Name.Contains(s) || (sup.Phone != null && sup.Phone.Contains(s));
        }

        var (items, total) = _uow.Suppliers.GetPaged(
            predicate, q => q.OrderByDescending(s => s.Id), page, pageSize, includeInactive);

        var balances = PartyBalanceCalculator.GetSupplierBalances(
            _uow, items.Select(s => s.Id).ToList());
        var dtos = items.Select(s => MapToDto(s, balances.GetValueOrDefault(s.Id, 0m))).ToList();
        return Result<PagedResult<SupplierDto>>.Success(PagedResult<SupplierDto>.Create(dtos, total, page, pageSize));
    }

    public Result<SupplierDto> Create(CreateSupplierRequest request, int userId)
    {
        return _uow.ExecuteTransaction<Result<SupplierDto>>(() =>
        {
            try
            {
                var nameToCheck = request.Name.Trim();
                if (_uow.Suppliers.Any(s => s.Name == nameToCheck))
                    return Result<SupplierDto>.Failure("اسم المورد مستخدم بالفعل", ErrorCodes.DuplicateEntry);

                // Create Supplier record with direct contact fields
                var supplier = Supplier.Create(
                    name: request.Name,
                    phone: request.Phone,
                    email: request.Email,
                    address: request.Address,
                    notes: request.Notes,
                    creditLimit: request.CreditLimit,
                    categoryId: request.CategoryId);
                _uow.Suppliers.Add(supplier);
                _uow.SaveChanges();

                _logger.LogInformation("Supplier created: {SupplierName} (ID: {SupplierId})", supplier.Name, supplier.Id);

                return Result<SupplierDto>.Success(MapToDto(supplier, 0m));
            }
            catch (DomainException ex)
            {
                return Result<SupplierDto>.Failure(ex.Message, ErrorCodes.ValidationError);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating supplier");
                return Result<SupplierDto>.Failure("حدث خطأ أثناء إضافة المورد.");
            }
        });
    }

    public Result<SupplierDto> Update(int id, UpdateSupplierRequest request, int userId)
    {
        try
        {
            var supplier = _uow.Suppliers.FirstOrDefaultIgnoreFilters(
                s => s.Id == id);
            if (supplier == null)
                return Result<SupplierDto>.Failure("المورد غير موجود", ErrorCodes.NotFound);

            // ---- تعديل المورد داخل معاملة ذرّية ----
            return _uow.ExecuteTransaction<Result<SupplierDto>>(() =>
            {
                try
                {
                    var nameToCheck = request.Name.Trim();
                    if (_uow.Suppliers.Any(s => s.Name == nameToCheck && s.Id != id))
                        return Result<SupplierDto>.Failure("اسم المورد مستخدم بالفعل", ErrorCodes.DuplicateEntry);

                    // التقاط الحالة السابقة لمزامنة الإيقاف/التنشيط قبل التحديث
                    var oldIsActive = supplier.IsActive;

                    // Update supplier fields including contact information
                    supplier.Update(
                        name: request.Name,
                        phone: request.Phone,
                        email: request.Email,
                        address: request.Address,
                        notes: request.Notes,
                        creditLimit: request.CreditLimit,
                        categoryId: request.CategoryId);

                    if (request.IsActive != oldIsActive)
                    {
                        if (request.IsActive) supplier.Restore();
                        else supplier.MarkAsDeleted();
                    }

                    _uow.Suppliers.Update(supplier);
                    _uow.SaveChanges();

                    _logger.LogInformation("Supplier updated: {SupplierName} (ID: {SupplierId})", supplier.Name, supplier.Id);

                    var balances = PartyBalanceCalculator.GetSupplierBalances(_uow, new[] { supplier.Id });
                    return Result<SupplierDto>.Success(MapToDto(supplier, balances.GetValueOrDefault(supplier.Id, 0m)));
                }
                catch (DomainException ex)
                {
                    return Result<SupplierDto>.Failure(ex.Message, ErrorCodes.ValidationError);
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating supplier {Id}", id);
            return Result<SupplierDto>.Failure("حدث خطأ أثناء تحديث بيانات المورد.");
        }
    }

    public Result Delete(int id, int userId)
    {
        var supplier = _uow.Suppliers.FirstOrDefaultIgnoreFilters(s => s.Id == id);
        if (supplier == null)
            return Result.Failure("المورد غير موجود", ErrorCodes.NotFound);

        // ---- entity modification wrapped in atomic transaction ----
        return _uow.ExecuteTransaction<Result>(() =>
        {
            try
            {
                _uow.Suppliers.SoftDelete(id);
                _uow.SaveChanges();

                _logger.LogInformation("Supplier soft-deleted: {SupplierId} by user {UserId}", id, userId);
                return Result.Success();
            }
            catch (DomainException ex)
            {
                return Result.Failure(ex.Message, ErrorCodes.ValidationError);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Error occurred while deleting supplier {Id}", id);
                return Result.Failure("تعذر حذف المورد. يرجى إعادة المحاولة.");
            }
        });
    }

    public Result PermanentDelete(int id, int userId)
    {
        var supplier = _uow.Suppliers.FirstOrDefaultIgnoreFilters(s => s.Id == id);
        if (supplier == null)
            return Result.Failure("المورد غير موجود", ErrorCodes.NotFound);

        if (_uow.PurchaseInvoices.Any(pi => pi.SupplierId == id))
            return Result.Failure("لا يمكن حذف المورد نهائياً لأنه مرتبط بفواتير شراء");

        if (_uow.SupplierPayments.Any(sp => sp.SupplierId == id))
            return Result.Failure("لا يمكن حذف المورد نهائياً لأنه مرتبط بسندات صرف");

        // ---- entity modification wrapped in atomic transaction ----
        return _uow.ExecuteTransaction<Result>(() =>
        {
            try
            {
                _uow.Suppliers.HardDelete(id);
                _uow.SaveChanges();

                _logger.LogInformation("Supplier permanently deleted: {SupplierId} by user {UserId}", id, userId);
                return Result.Success();
            }
            catch (Exception ex) when (ex.GetType().Name.Contains("DbUpdate") || ex.GetType().Name.Contains("Sql"))
            {
                _logger.LogError(ex, "Failed to permanently delete supplier {SupplierId} due to database constraint", id);
                return Result.Failure("لا يمكن حذف المورد نهائياً. قد يكون مرتبطاً ببيانات أخرى في النظام.");
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Error occurred while permanently deleting supplier {SupplierId}", id);
                return Result.Failure("حدث خطأ أثناء الحذف النهائي للمورد.");
            }
        });
    }

    public Result Reactivate(int id)
    {
        var supplier = _uow.Suppliers.FirstOrDefaultIgnoreFilters(s => s.Id == id);
        if (supplier == null)
            return Result.Failure("المورد غير موجود", ErrorCodes.NotFound);

        if (supplier.IsActive)
            return Result.Failure("المورد نشط بالفعل");

        return _uow.ExecuteTransaction<Result>(() =>
        {
            try
            {
                supplier.Restore();
                _uow.SaveChanges();

                _logger.LogInformation("Supplier reactivated: {SupplierName} (ID: {SupplierId})", supplier.Name, supplier.Id);
                return Result.Success();
            }
            catch (DomainException ex)
            {
                return Result.Failure(ex.Message, ErrorCodes.ValidationError);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while reactivating supplier {Id}", id);
                return Result.Failure("حدث خطأ أثناء إعادة تنشيط المورد.");
            }
        });
    }

    private static SupplierDto MapToDto(Supplier s, decimal currentBalance)
    {
        return new SupplierDto(
            s.Id,
            s.Name,
            s.Phone,
            s.Email,
            s.Address,
            s.Notes,
            s.CreditLimit,
            s.IsActive,
            CategoryId: s.CategoryId,
            CreatedByUserName: s.CreatedByUserName,
            UpdatedByUserName: s.UpdatedByUserName,
            CurrentBalance: currentBalance
        );
    }
}
