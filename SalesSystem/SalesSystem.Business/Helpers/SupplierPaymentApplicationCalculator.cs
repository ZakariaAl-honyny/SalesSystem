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
/// <para>TASK-084 (R-20 — «العكس المرتبط بالفاتورة»): تُخصم <b>العكوس المُرحَّلة</b> المرتبطة بالفاتورة
/// (<c>CashReversal.OriginalInvoiceId</c> · الاتجاه <see cref="CashReversalDirection.SupplierPaymentReversal"/>)
/// من المخصص المُرحَّل — فيزيد المتبقي الفعلي لفاتورة الشراء بالمبلغ المعكوس.</para>
/// </summary>
public static class SupplierPaymentApplicationCalculator
{
    /// <summary>
    /// صافي المخصص لكل فاتورة شراء من سندات الصرف المرحّلة بعد خصم العكوس المرحّلة المرتبطة بها (استعلامان).
    /// </summary>
    public static Dictionary<int, decimal> GetPostedAppliedByInvoice(
        IUnitOfWork uow, IReadOnlyCollection<int> invoiceIds)
    {
        var ids = invoiceIds?.Distinct().ToList() ?? new List<int>();
        if (ids.Count == 0)
            return new Dictionary<int, decimal>();

        var applications = uow.SupplierPaymentApplications.ToList(
            a => ids.Contains(a.PurchaseInvoiceId)
                 && a.SupplierPayment != null
                 && a.SupplierPayment.Status == InvoiceStatus.Posted,
            q => q.Include(a => a.SupplierPayment));

        var applied = applications
            .GroupBy(a => a.PurchaseInvoiceId)
            .ToDictionary(g => g.Key, g => FinancialRounding.Money(g.Sum(a => a.AppliedAmount)));

        var reversed = GetPostedReversedByInvoice(uow, ids);

        var net = new Dictionary<int, decimal>();
        foreach (var invoiceId in applied.Keys.Union(reversed.Keys))
            net[invoiceId] = NetApplied(applied.GetValueOrDefault(invoiceId, 0m), reversed.GetValueOrDefault(invoiceId, 0m));
        return net;
    }

    /// <summary>مجموع العكوس المُرحَّلة المرتبطة بكل فاتورة شراء (اتجاه عكس سند صرف مورد) — استعلام واحد.</summary>
    public static Dictionary<int, decimal> GetPostedReversedByInvoice(
        IUnitOfWork uow, IReadOnlyCollection<int> invoiceIds)
    {
        var ids = invoiceIds?.Distinct().ToList() ?? new List<int>();
        if (ids.Count == 0)
            return new Dictionary<int, decimal>();

        var reversals = uow.CashReversals.ToList(
            r => r.Direction == CashReversalDirection.SupplierPaymentReversal
                 && r.Status == InvoiceStatus.Posted
                 && r.OriginalInvoiceId.HasValue
                 && ids.Contains(r.OriginalInvoiceId.Value),
            null);

        return reversals
            .GroupBy(r => r.OriginalInvoiceId!.Value)
            .ToDictionary(g => g.Key, g => FinancialRounding.Money(g.Sum(r => r.Amount)));
    }

    /// <summary>مجموع المخصص الصافي لفاتورة واحدة من سندات الصرف المرحّلة بعد العكوس المرحّلة.</summary>
    public static decimal GetPostedApplied(
        IUnitOfWork uow, int invoiceId)
    {
        var byInvoice = GetPostedAppliedByInvoice(uow, new[] { invoiceId });
        return byInvoice.GetValueOrDefault(invoiceId, 0m);
    }

    /// <summary>صافي المخصص المُرحَّل بعد خصم العكوس المُرحَّلة (بحد أدنى صفر).</summary>
    public static decimal NetApplied(decimal postedApplied, decimal postedReversed)
        => Math.Max(0m, FinancialRounding.Money(postedApplied - postedReversed));

    /// <summary>المدفوع الفعلي = المخزَّن عند الإنشاء + صافي المخصصات المرحّلة (بعد العكوس المرحّلة).</summary>
    public static decimal EffectivePaid(decimal storedPaidAmount, decimal postedApplied)
        => FinancialRounding.Money(storedPaidAmount + postedApplied);

    /// <summary>المتبقي الفعلي = NetTotal − المدفوع الفعلي (بحد أدنى صفر).</summary>
    public static decimal EffectiveRemaining(decimal netTotal, decimal storedPaidAmount, decimal postedApplied)
        => Math.Max(0m, FinancialRounding.Money(netTotal - EffectivePaid(storedPaidAmount, postedApplied)));
}
