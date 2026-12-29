using System.Linq.Expressions;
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

public class CustomerService : ICustomerService
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<CustomerService> _logger;

    public CustomerService(
        IUnitOfWork uow,
        ILogger<CustomerService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public Result<CustomerDto> GetById(int id)
    {
        var customer = _uow.Customers.FirstOrDefaultIgnoreFilters(
            c => c.Id == id);
        if (customer == null)
            return Result<CustomerDto>.Failure("العميل غير موجود", ErrorCodes.NotFound);

        var balances = PartyBalanceCalculator.GetCustomerBalances(_uow, new[] { customer.Id });
        return Result<CustomerDto>.Success(MapToDto(customer, balances.GetValueOrDefault(customer.Id, 0m)));
    }

    public Result<PagedResult<CustomerDto>> GetAll(string? search, int page, int pageSize, bool includeInactive = false)
    {
        Expression<Func<Customer, bool>>? predicate = null;

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search;
            predicate = c => c.Name.Contains(s) || (c.Phone != null && c.Phone.Contains(s));
        }

        var (items, total) = _uow.Customers.GetPaged(
            predicate, q => q.OrderByDescending(c => c.Id), page, pageSize, includeInactive);

        var balances = PartyBalanceCalculator.GetCustomerBalances(
            _uow, items.Select(c => c.Id).ToList());
        var dtos = items.Select(c => MapToDto(c, balances.GetValueOrDefault(c.Id, 0m))).ToList();
        return Result<PagedResult<CustomerDto>>.Success(PagedResult<CustomerDto>.Create(dtos, total, page, pageSize));
    }

    public Result<CustomerDto> Create(CreateCustomerRequest request, int userId)
    {
        return _uow.ExecuteTransaction<Result<CustomerDto>>(() =>
        {
            try
            {
                var nameToCheck = request.Name.Trim();
                if (_uow.Customers.Any(c => c.Name == nameToCheck))
                    return Result<CustomerDto>.Failure("اسم العميل مستخدم بالفعل", ErrorCodes.DuplicateEntry);

                // Create Customer record with direct contact fields
                var customer = Customer.Create(
                    name: request.Name,
                    phone: request.Phone,
                    email: request.Email,
                    address: request.Address,
                    notes: request.Notes,
                    creditLimit: request.CreditLimit);
                _uow.Customers.Add(customer);
                _uow.SaveChanges();

                _logger.LogInformation("Customer created: {CustomerName} (ID: {CustomerId})", customer.Name, customer.Id);

                return Result<CustomerDto>.Success(MapToDto(customer, 0m));
            }
            catch (DomainException ex)
            {
                return Result<CustomerDto>.Failure(ex.Message, ErrorCodes.ValidationError);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating customer");
                return Result<CustomerDto>.Failure("حدث خطأ أثناء إضافة العميل.");
            }
        });
    }

    public Result<CustomerDto> Update(int id, UpdateCustomerRequest request, int userId)
    {
        var customer = _uow.Customers.FirstOrDefaultIgnoreFilters(
            c => c.Id == id);
        if (customer == null)
            return Result<CustomerDto>.Failure("العميل غير موجود", ErrorCodes.NotFound);

        // التقاط الحالة السابقة لمزامنة الإيقاف/التنشيط قبل المعاملة
        var oldIsActive = customer.IsActive;

        return _uow.ExecuteTransaction<Result<CustomerDto>>(() =>
        {
            try
            {
                var nameToCheck = request.Name.Trim();
                if (_uow.Customers.Any(c => c.Name == nameToCheck && c.Id != id))
                    return Result<CustomerDto>.Failure("اسم العميل مستخدم بالفعل", ErrorCodes.DuplicateEntry);

                // Update customer fields including contact information
                customer.Update(
                    name: request.Name,
                    phone: request.Phone,
                    email: request.Email,
                    address: request.Address,
                    notes: request.Notes,
                    creditLimit: request.CreditLimit);

                if (request.IsActive != oldIsActive)
                {
                    if (request.IsActive) customer.Restore();
                    else customer.MarkAsDeleted();
                }

                _uow.Customers.Update(customer);
                _uow.SaveChanges();

                _logger.LogInformation("Customer updated: {CustomerName} (ID: {CustomerId})", customer.Name, customer.Id);

                var balances = PartyBalanceCalculator.GetCustomerBalances(_uow, new[] { customer.Id });
                return Result<CustomerDto>.Success(MapToDto(customer, balances.GetValueOrDefault(customer.Id, 0m)));
            }
            catch (DomainException ex)
            {
                return Result<CustomerDto>.Failure(ex.Message, ErrorCodes.ValidationError);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating customer {Id}", id);
                return Result<CustomerDto>.Failure("حدث خطأ أثناء تحديث بيانات العميل.");
            }
        });
    }

    public Result Delete(int id, int userId)
    {
        var customer = _uow.Customers.FirstOrDefaultIgnoreFilters(c => c.Id == id);
        if (customer == null)
            return Result.Failure("العميل غير موجود", ErrorCodes.NotFound);

        return _uow.ExecuteTransaction<Result>(() =>
        {
            try
            {
                customer.MarkAsDeleted();
                _uow.SaveChanges();

                _logger.LogInformation("Customer soft-deleted: {CustomerId} by user {UserId}", id, userId);
                return Result.Success();
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Error occurred while deleting customer {Id}", id);
                return Result.Failure("تعذر حذف العميل. يرجى إعادة المحاولة.");
            }
        });
    }

    public Result PermanentDelete(int id, int userId)
    {
        var customer = _uow.Customers.FirstOrDefaultIgnoreFilters(c => c.Id == id);
        if (customer == null)
            return Result.Failure("العميل غير موجود", ErrorCodes.NotFound);

        if (_uow.SalesInvoices.Any(si => si.CustomerId == id))
            return Result.Failure("لا يمكن حذف العميل نهائياً لأنه مرتبط بفواتير بيع");

        return _uow.ExecuteTransaction<Result>(() =>
        {
            try
            {
                _uow.Customers.DeleteRange(new[] { customer });
                _uow.SaveChanges();

                _logger.LogInformation("Customer permanently deleted: {CustomerId} by user {UserId}", id, userId);
                return Result.Success();
            }
            catch (Exception ex) when (ex.GetType().Name.Contains("DbUpdate") || ex.GetType().Name.Contains("Sql"))
            {
                _logger.LogError(ex, "Failed to permanently delete customer {CustomerId} due to database constraint", id);
                return Result.Failure("لا يمكن حذف العميل نهائياً. قد يكون مرتبطاً ببيانات أخرى في النظام.");
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Error occurred while permanently deleting customer {CustomerId}", id);
                return Result.Failure("حدث خطأ أثناء الحذف النهائي للعميل.");
            }
        });
    }

    public Result Reactivate(int id)
    {
        var customer = _uow.Customers.FirstOrDefaultIgnoreFilters(c => c.Id == id);
        if (customer == null)
            return Result.Failure("العميل غير موجود", ErrorCodes.NotFound);

        if (customer.IsActive)
            return Result.Failure("العميل نشط بالفعل");

        return _uow.ExecuteTransaction<Result>(() =>
        {
            try
            {
                customer.Restore();
                _uow.SaveChanges();

                _logger.LogInformation("Customer reactivated: {CustomerName} (ID: {CustomerId})", customer.Name, customer.Id);
                return Result.Success();
            }
            catch (DomainException ex)
            {
                return Result.Failure(ex.Message, ErrorCodes.ValidationError);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while reactivating customer {Id}", id);
                return Result.Failure("حدث خطأ أثناء إعادة تنشيط العميل.");
            }
        });
    }

    public Result<PagedResult<CustomerBalanceReportDto>> GetCustomerBalanceReport(int page, int pageSize, string? search = null)
    {
        try
        {
            Expression<Func<Customer, bool>>? predicate = null;
            if (!string.IsNullOrWhiteSpace(search))
                predicate = c => c.Name.Contains(search);

            var (items, total) = _uow.Customers.GetPaged(
                predicate,
                q => q.OrderByDescending(c => c.Id),
                page, pageSize);

            // F-06 (D-07-3): الرصيد الحقيقي من المستندات المرحّلة عبر البيت الواحد PartyBalanceCalculator
            var balances = PartyBalanceCalculator.GetCustomerBalances(
                _uow, items.Select(c => c.Id).ToList());

            var dtos = items.Select(c =>
            {
                var balance = balances.GetValueOrDefault(c.Id, 0m);
                return new CustomerBalanceReportDto(
                    c.Id,
                    c.Name,
                    c.Phone,
                    GroupName: null, // لا يوجد حقل مجموعة نصي في MVP — CategoryId تصنيف حر بلا جدول هدف
                    CurrentBalance: balance,
                    CreditLimit: c.CreditLimit,
                    BalanceStatus: CustomerFinancialBalanceDto.ResolveBalanceStatus(balance, c.CreditLimit)
                );
            }).ToList();

            return Result<PagedResult<CustomerBalanceReportDto>>.Success(
                PagedResult<CustomerBalanceReportDto>.Create(dtos, total, page, pageSize));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching customer balance report");
            return Result<PagedResult<CustomerBalanceReportDto>>.Failure("حدث خطأ أثناء تحميل تقرير أرصدة العملاء");
        }
    }

    public Result<PagedResult<CustomerAgingReportDto>> GetCustomerAgingReport(int page, int pageSize)
    {
        try
        {
            var (items, total) = _uow.Customers.GetPaged(
                null,
                q => q.OrderByDescending(c => c.Id),
                page, pageSize, false);

            // F-06 (D-07-3): الرصيد الحقيقي وشريحة التقادم من الفواتير المرحّلة غير المسددة — بلا قيم 0 ثابتة
            var today = DateTime.Today;
            var aging = PartyBalanceCalculator.GetCustomerAging(
                _uow, items.Select(c => c.Id).ToList(), today);

            var dtos = items.Select(c =>
            {
                if (!aging.TryGetValue(c.Id, out var info))
                    info = new CustomerAgingInfo(0m, PartyBalanceCalculator.NoOutstandingBucket);

                return new CustomerAgingReportDto(
                    c.Id, c.Name, c.Phone,
                    info.CurrentBalance,
                    info.AgingBucket,
                    today);
            }).ToList();

            return Result<PagedResult<CustomerAgingReportDto>>.Success(
                PagedResult<CustomerAgingReportDto>.Create(dtos, total, page, pageSize));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching customer aging report");
            return Result<PagedResult<CustomerAgingReportDto>>.Failure("حدث خطأ أثناء تحميل تقرير أعمار العملاء");
        }
    }

    private static CustomerDto MapToDto(Customer c, decimal currentBalance)
    {
        return new CustomerDto(
            c.Id,
            c.Name,
            c.Phone,
            c.Email,
            c.Address,
            c.CreditLimit,
            c.IsActive,
            CategoryId: c.CategoryId,
            Notes: c.Notes,
            CurrentBalance: currentBalance,
            CreatedByUserName: c.CreatedByUserName,
            UpdatedByUserName: c.UpdatedByUserName
        );
    }
}
