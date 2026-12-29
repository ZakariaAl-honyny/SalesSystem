using Microsoft.Extensions.Logging;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Services;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;
using SalesSystem.Models;
using SalesSystem.Common.Exceptions;

namespace SalesSystem.Business.Services;

/// <summary>
/// تخصيصات سندات صرف الموردين على فواتير الشراء — تُستبقي عند إلغاء السند للسجل التاريخي (M2/TASK-081)،
/// والحسابات الفعلية تعتمد تخصيصات السندات المرحّلة فقط عبر <c>SupplierPaymentApplicationCalculator</c>.
/// </summary>
public class SupplierPaymentApplicationService : ISupplierPaymentApplicationService
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<SupplierPaymentApplicationService> _logger;

    public SupplierPaymentApplicationService(IUnitOfWork uow, ILogger<SupplierPaymentApplicationService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public Result<List<SupplierPaymentApplicationDto>> GetAll(int? supplierPaymentId, int? purchaseInvoiceId)
    {
        try
        {
            List<SupplierPaymentApplication> applications;
            if (supplierPaymentId.HasValue && purchaseInvoiceId.HasValue)
            {
                // F-34: عند تمرير الشرطين يُفلتر بهما معاً بدل تجاهل purchaseInvoiceId صامتاً
                applications = _uow.SupplierPaymentApplications
                    .ToList(
                        a => a.SupplierPaymentId == supplierPaymentId.Value
                          && a.PurchaseInvoiceId == purchaseInvoiceId.Value);
            }
            else if (supplierPaymentId.HasValue)
            {
                applications = _uow.SupplierPaymentApplications
                    .ToList(a => a.SupplierPaymentId == supplierPaymentId.Value);
            }
            else if (purchaseInvoiceId.HasValue)
            {
                applications = _uow.SupplierPaymentApplications
                    .ToList(a => a.PurchaseInvoiceId == purchaseInvoiceId.Value);
            }
            else
            {
                applications = _uow.SupplierPaymentApplications.ToList();
            }

            var dtos = applications.Select(MapToDto).ToList();
            return Result<List<SupplierPaymentApplicationDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving supplier payment applications");
            return Result<List<SupplierPaymentApplicationDto>>.Failure("حدث خطأ أثناء استرجاع تخصيصات المدفوعات");
        }
    }

    public Result<SupplierPaymentApplicationDto> GetById(int id)
    {
        try
        {
            var application = _uow.SupplierPaymentApplications.GetById(id);
            if (application == null)
                return Result<SupplierPaymentApplicationDto>.Failure("تخصيص الدفعة غير موجود", ErrorCodes.NotFound);

            return Result<SupplierPaymentApplicationDto>.Success(MapToDto(application));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving supplier payment application {Id}", id);
            return Result<SupplierPaymentApplicationDto>.Failure("حدث خطأ أثناء استرجاع بيانات تخصيص الدفعة");
        }
    }

    public Result<SupplierPaymentApplicationDto> Create(CreateSupplierPaymentApplicationRequest request)
    {
        try
        {
            var application = SupplierPaymentApplication.Create(
                request.SupplierPaymentId,
                request.PurchaseInvoiceId,
                request.AppliedAmount);

            _uow.SupplierPaymentApplications.Add(application);
            _uow.SaveChanges();

            _logger.LogInformation(
                "Supplier payment application created: Payment {PaymentId} → Invoice {InvoiceId}, Amount: {Amount}",
                request.SupplierPaymentId, request.PurchaseInvoiceId, request.AppliedAmount);

            return Result<SupplierPaymentApplicationDto>.Success(MapToDto(application));
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain rule violation creating supplier payment application: {Message}", ex.Message);
            return Result<SupplierPaymentApplicationDto>.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating supplier payment application");
            return Result<SupplierPaymentApplicationDto>.Failure("حدث خطأ أثناء إنشاء تخصيص الدفعة");
        }
    }

    // Minor #7 (TASK-081): التخصيص سجل تاريخي — لا حذف فعلي ولا كتابة على القاعدة
    public Result Delete(int id)
    {
        _logger.LogInformation(
            "Supplier payment application delete refused (ID: {Id}) — allocation is a historical record", id);
        return Result.Failure(
            "لا يمكن حذف تخصيص الدفعة — التخصيص سجل تاريخي يُحفظ عند إلغاء السند.",
            ErrorCodes.InvalidOperation);
    }

    private static SupplierPaymentApplicationDto MapToDto(SupplierPaymentApplication application)
    {
        return new SupplierPaymentApplicationDto(
            application.Id,
            application.SupplierPaymentId,
            application.PurchaseInvoiceId,
            null, // InvoiceNo — would need to load from PurchaseInvoice
            application.AppliedAmount,
            false // Entity — no IsActive
        );
    }
}
