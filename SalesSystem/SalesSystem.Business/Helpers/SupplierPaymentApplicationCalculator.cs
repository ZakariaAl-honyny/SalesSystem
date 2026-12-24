using Microsoft.EntityFrameworkCore;
using SalesSystem.Business.Interfaces;
using SalesSystem.Common.Enums;

namespace SalesSystem.Business.Helpers;

/// <summary>
/// البيت الواحد لحساب المدفوع/المتبقي الفعلي لفاتورة الشراء (RULE-N169/N172 — B1/B2/TASK-081):
/// <c>PurchaseInvoice.PaidAmount</c> المخزَّن = المبلغ المدفوع عند إنشاء الفاتورة فقط،
/// وتخصيصات سندات الصرف (<c>SupplierPaymentApplications</c>) لا تُضاف إليه ولا تُطرح منه.
/// القيمة الفعلية = المخزَّن + Σ تخصيصات السندات بحالة <see cref="InvoiceStatus.Posted"/> وحدها؛
/// وسندات الصرف تُخصم مرة واحدة من رصيد المورد في <see cref="PartyBalanceCalculator"/> فلا احتساب مزدوج.
/// </summary>
public static class SupplierPaymentApplicationCalculator
{
    /// <summary>مجموع المخصص لكل فاتورة شراء من سندات الصرف المرحّلة فقط (استعلام واحد).</summary>
    public static async Task<Dictionary<int, decimal>> GetPostedAppliedByInvoiceAsync(
        IUnitOfWork uow, IReadOnlyCollection<int> invoiceIds, CancellationToken ct = default)
    {
        var ids = invoiceIds?.Distinct().ToList() ?? new List<int>();
        if (ids.Count == 0)
            return new Dictionary<int, decimal>();

        var applications = await uow.SupplierPaymentApplications.ToListAsync(
            a => ids.Contains(a.PurchaseInvoiceId)
                 && a.SupplierPayment != null
                 && a.SupplierPayment.Status == InvoiceStatus.Posted,
            q => q.Include(a => a.SupplierPayment),
            ct);

        return applications
            .GroupBy(a => a.PurchaseInvoiceId)
            .ToDictionary(g => g.Key, g => FinancialRounding.Money(g.Sum(a => a.AppliedAmount)));
    }

    /// <summary>مجموع المخصص لفاتورة واحدة من سندات الصرف المرحّلة فقط.</summary>
    public static async Task<decimal> GetPostedAppliedAsync(
        IUnitOfWork uow, int invoiceId, CancellationToken ct = default)
    {
        var byInvoice = await GetPostedAppliedByInvoiceAsync(uow, new[] { invoiceId }, ct);
        return byInvoice.GetValueOrDefault(invoiceId, 0m);
    }

    /// <summary>المدفوع الفعلي = المخزَّن عند الإنشاء + مخصصات السندات المرحّلة.</summary>
    public static decimal EffectivePaid(decimal storedPaidAmount, decimal postedApplied)
        => FinancialRounding.Money(storedPaidAmount + postedApplied);

    /// <summary>المتبقي الفعلي = NetTotal − المدفوع الفعلي (بحد أدنى صفر).</summary>
    public static decimal EffectiveRemaining(decimal netTotal, decimal storedPaidAmount, decimal postedApplied)
        => Math.Max(0m, FinancialRounding.Money(netTotal - EffectivePaid(storedPaidAmount, postedApplied)));
}
