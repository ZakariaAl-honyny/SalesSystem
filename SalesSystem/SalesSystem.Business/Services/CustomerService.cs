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

    public async Task<Result<CustomerDto>> GetByIdAsync(int id, CancellationToken ct)
    {
        var customer = await _uow.Customers.FirstOrDefaultIgnoreFiltersAsync(
            c => c.Id == id, ct);
        if (customer == null)
            return Result<CustomerDto>.Failure("العميل غير موجود", ErrorCodes.NotFound);

        var balances = await PartyBalanceCalculator.GetCustomerBalancesAsync(_uow, new[] { customer.Id }, ct);
        return Result<CustomerDto>.Success(MapToDto(customer, balances.GetValueOrDefault(customer.Id, 0m)));
    }

    public async Task<Result<PagedResult<CustomerDto>>> GetAllAsync(string? search, int page, int pageSize, bool includeInactive = false, CancellationToken ct = default)
    {
        Expression<Func<Customer, bool>>? predicate = null;

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search;
            predicate = c => c.Name.Contains(s) || (c.Phone != null && c.Phone.Contains(s));
        }

        var (items, total) = await _uow.Customers.GetPagedAsync(
            predicate, q => q.OrderByDescending(c => c.Id), page, pageSize, ct, includeInactive);

        var balances = await PartyBalanceCalculator.GetCustomerBalancesAsync(
            _uow, items.Select(c => c.Id).ToList(), ct);
        var dtos = items.Select(c => MapToDto(c, balances.GetValueOrDefault(c.Id, 0m))).ToList();
        return Result<PagedResult<CustomerDto>>.Success(PagedResult<CustomerDto>.Create(dtos, total, page, pageSize));
    }

    public async Task<Result<CustomerDto>> CreateAsync(CreateCustomerRequest request, int userId, CancellationToken ct)
    {
        return await _uow.ExecuteTransactionAsync<Result<CustomerDto>>(async () =>
        {
            try
            {
                var nameToCheck = request.Name.Trim();
                if (await _uow.Customers.AnyAsync(c => c.Name == nameToCheck, ct))
                    return Result<CustomerDto>.Failure("اسم العميل مستخدم بالفعل", ErrorCodes.DuplicateEntry);

                // Create Customer record with direct contact fields
                var customer = Customer.Create(
                    name: request.Name,
                    phone: request.Phone,
                    email: request.Email,
                    address: request.Address,
                    notes: request.Notes,
                    creditLimit: request.CreditLimit);
                await _uow.Customers.AddAsync(customer, ct);
                await _uow.SaveChangesAsync(ct);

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
        }, ct);
    }

    public async Task<Result<CustomerDto>> UpdateAsync(int id, UpdateCustomerRequest request, int userId, CancellationToken ct)
    {
        var customer = await _uow.Customers.FirstOrDefaultIgnoreFiltersAsync(
            c => c.Id == id, ct);
        if (customer == null)
            return Result<CustomerDto>.Failure("العميل غير موجود", ErrorCodes.NotFound);

        // التقاط الحالة السابقة لمزامنة الإيقاف/التنشيط قبل المعاملة
        var oldIsActive = customer.IsActive;

        return await _uow.ExecuteTransactionAsync<Result<CustomerDto>>(async () =>
        {
            try
            {
                var nameToCheck = request.Name.Trim();
                if (await _uow.Customers.AnyAsync(c => c.Name == nameToCheck && c.Id != id, ct))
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

                await _uow.Customers.UpdateAsync(customer, ct);
                await _uow.SaveChangesAsync(ct);

                _logger.LogInformation("Customer updated: {CustomerName} (ID: {CustomerId})", customer.Name, customer.Id);

                var balances = await PartyBalanceCalculator.GetCustomerBalancesAsync(_uow, new[] { customer.Id }, ct);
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
        }, ct);
    }

    public async Task<Result> DeleteAsync(int id, int userId, CancellationToken ct)
    {
        var customer = await _uow.Customers.FirstOrDefaultIgnoreFiltersAsync(c => c.Id == id, ct);
        if (customer == null)
            return Result.Failure("العميل غير موجود", ErrorCodes.NotFound);

        return await _uow.ExecuteTransactionAsync<Result>(async () =>
        {
            try
            {
                customer.MarkAsDeleted();
                await _uow.SaveChangesAsync(ct);

                _logger.LogInformation("Customer soft-deleted: {CustomerId} by user {UserId}", id, userId);
                return Result.Success();
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Error occurred while deleting customer {Id}", id);
                return Result.Failure("تعذر حذف العميل. يرجى إعادة المحاولة.");
            }
        }, ct);
    }

    public async Task<Result> PermanentDeleteAsync(int id, int userId, CancellationToken ct)
    {
        var customer = await _uow.Customers.FirstOrDefaultIgnoreFiltersAsync(c => c.Id == id, ct);
        if (customer == null)
            return Result.Failure("العميل غير موجود", ErrorCodes.NotFound);

        if (await _uow.SalesInvoices.AnyAsync(si => si.CustomerId == id, ct))
            return Result.Failure("لا يمكن حذف العميل نهائياً لأنه مرتبط بفواتير بيع");

        return await _uow.ExecuteTransactionAsync<Result>(async () =>
        {
            try
            {
                _uow.Customers.DeleteRange(new[] { customer });
                await _uow.SaveChangesAsync(ct);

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
        }, ct);
    }

    public async Task<Result> ReactivateAsync(int id, CancellationToken ct = default)
    {
        var customer = await _uow.Customers.FirstOrDefaultIgnoreFiltersAsync(c => c.Id == id, ct);
        if (customer == null)
            return Result.Failure("العميل غير موجود", ErrorCodes.NotFound);

        if (customer.IsActive)
            return Result.Failure("العميل نشط بالفعل");

        return await _uow.ExecuteTransactionAsync<Result>(async () =>
        {
            try
            {
                customer.Restore();
                await _uow.SaveChangesAsync(ct);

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
        }, ct);
    }

    public async Task<Result<PagedResult<CustomerBalanceReportDto>>> GetCustomerBalanceReportAsync(int page, int pageSize, string? search = null, CancellationToken ct = default)
    {
        try
        {
            Expression<Func<Customer, bool>>? predicate = null;
            if (!string.IsNullOrWhiteSpace(search))
                predicate = c => c.Name.Contains(search);

            var (items, total) = await _uow.Customers.GetPagedAsync(
                predicate,
                q => q.OrderByDescending(c => c.Id),
                page, pageSize, ct);

            // F-06 (D-07-3): الرصيد الحقيقي من المستندات المرحّلة عبر البيت الواحد PartyBalanceCalculator
            var balances = await PartyBalanceCalculator.GetCustomerBalancesAsync(
                _uow, items.Select(c => c.Id).ToList(), ct);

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

    public async Task<Result<PagedResult<CustomerAgingReportDto>>> GetCustomerAgingReportAsync(int page, int pageSize, CancellationToken ct = default)
    {
        try
        {
            var (items, total) = await _uow.Customers.GetPagedAsync(
                null,
                q => q.OrderByDescending(c => c.Id),
                page, pageSize, ct, false);

            // F-06 (D-07-3): الرصيد الحقيقي وشريحة التقادم من الفواتير المرحّلة غير المسددة — بلا قيم 0 ثابتة
            var today = DateTime.Today;
            var aging = await PartyBalanceCalculator.GetCustomerAgingAsync(
                _uow, items.Select(c => c.Id).ToList(), today, ct);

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
