using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

/// <summary>
/// Desktop wrapper over the BLL customer-receipt service (in-process, no HTTP).
/// </summary>
public class DirectCustomerReceiptService : ICustomerReceiptDesktopService
{
    private readonly BizInterfaces.ICustomerReceiptService _bll;
    private readonly ISessionService _session;

    public DirectCustomerReceiptService(BizInterfaces.ICustomerReceiptService bll, ISessionService session)
    {
        _bll = bll;
        _session = session;
    }

    private int UserId => _session.Current?.UserId ?? 0;

    public Result<IReadOnlyList<CustomerReceiptDto>> GetAll()
    {
        try
        {
            var result = _bll.GetAll();
            return result.IsSuccess
                ? Result<IReadOnlyList<CustomerReceiptDto>>.Success(
                    result.Value?.ToList() ?? new List<CustomerReceiptDto>())
                : Result<IReadOnlyList<CustomerReceiptDto>>.Failure(
                    result.Error ?? "تعذر تحميل سندات القبض.", result.ErrorCode);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCustomerReceiptService.GetAllAsync failed");
            return Result<IReadOnlyList<CustomerReceiptDto>>.Failure(
                "حدث خطأ غير متوقع أثناء تحميل سندات القبض.");
        }
    }

    public Result<CustomerReceiptDto> GetById(int id)
    {
        try
        {
            return _bll.GetById(id);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCustomerReceiptService.GetByIdAsync failed for id {Id}", id);
            return Result<CustomerReceiptDto>.Failure("حدث خطأ غير متوقع أثناء تحميل سند القبض.");
        }
    }

    public Result<CustomerReceiptDto> Create(CreateCustomerReceiptRequest request)
    {
        try
        {
            return _bll.Create(request, UserId);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCustomerReceiptService.CreateAsync failed");
            return Result<CustomerReceiptDto>.Failure("حدث خطأ غير متوقع أثناء إضافة سند القبض.");
        }
    }

    public Result<CustomerReceiptDto> Update(int id, UpdateCustomerReceiptRequest request)
    {
        try
        {
            return _bll.Update(id, request, UserId);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCustomerReceiptService.UpdateAsync failed for id {Id}", id);
            return Result<CustomerReceiptDto>.Failure("حدث خطأ غير متوقع أثناء تعديل سند القبض.");
        }
    }

    public Result Post(int id)
    {
        try
        {
            return _bll.Post(id, UserId);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCustomerReceiptService.PostAsync failed for id {Id}", id);
            return Result.Failure("حدث خطأ غير متوقع أثناء ترحيل سند القبض.");
        }
    }

    public Result<CustomerReceiptDto> AddApplication(
        int receiptId, AddReceiptApplicationRequest request)
    {
        try
        {
            return _bll.AddApplication(receiptId, request);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCustomerReceiptService.AddApplicationAsync failed for receipt {ReceiptId}", receiptId);
            return Result<CustomerReceiptDto>.Failure("حدث خطأ غير متوقع أثناء إضافة تخصيص سند القبض.");
        }
    }

    public Result Cancel(int id)
    {
        try
        {
            return _bll.Cancel(id, UserId);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCustomerReceiptService.CancelAsync failed for id {Id}", id);
            return Result.Failure("حدث خطأ غير متوقع أثناء إلغاء سند القبض.");
        }
    }
}
