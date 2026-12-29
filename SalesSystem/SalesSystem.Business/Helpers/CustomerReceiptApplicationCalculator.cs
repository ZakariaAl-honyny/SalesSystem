using Microsoft.EntityFrameworkCore;
using SalesSystem.Business.Interfaces;
using SalesSystem.Common.Enums;

namespace SalesSystem.Business.Helpers;

/// <summary>
/// البيت الواحد لحساب المدفوع/المتبقي الفعلي لفاتورة البيع (RULE-N169/N172 — TASK-086 §16):
/// <c>SalesInvoice.PaidAmount</c> المخزَّن = المبلغ المدفوع عند إنشاء الفاتورة فقط،
/// وتخصيصات سندات القبض (<c>CustomerReceiptApplications</c>) لا تُضاف إليه ولا تُطرح منه.
/// القيمة الفعلية = المخزَّن + Σ تخصيصات السندات بحالة <see cref="InvoiceStatus.Posted"/> وحدها؛
/// وتخصيصات السندات الملغاة (أو المسودة) لا تُخصم من متبقي الفاتورة.
/// <para>TASK-084 (R-20 — «العكس المرتبط بالفاتورة»): تُخصم <b>العكوس المُرحَّلة</b> المرتبطة بالفاتورة
/// (<c>CashReversal.OriginalInvoiceId</c> · الاتجاه <see cref="CashReversalDirection.CustomerReceiptReversal"/>)
/// من المخصص المُرحَّل — فعكس 5,000 من قبض 10,000 على الفاتورة يُنقص المدفوع الفعلي 5,000 ويزيد المتبقي الفعلي 5,000.</para>
/// نظير حرفي لـ<c>SupplierPaymentApplicationCalculator</c> في المشتريات.
/// </summary>
public static class CustomerReceiptApplicationCalculator
{
    /// <summary>
    /// صافي المخصص لكل فاتورة بيع من سندات القبض المرحّلة بعد خصم العكوس المرحّلة المرتبطة بها (استعلامان).
    /// </summary>
    public static Dictionary<int, decimal> GetPostedAppliedByInvoice(
        IUnitOfWork uow, IReadOnlyCollection<int> invoiceIds)
    {
        var ids = invoiceIds?.Distinct().ToList() ?? new List<int>();
        if (ids.Count == 0)
            return new Dictionary<int, decimal>();

        var applications = uow.CustomerReceiptApplications.ToList(
            a => ids.Contains(a.SalesInvoiceId)
                 && a.CustomerReceipt != null
                 && a.CustomerReceipt.Status == InvoiceStatus.Posted,
            q => q.Include(a => a.CustomerReceipt));

        var applied = applications
            .GroupBy(a => a.SalesInvoiceId)
            .ToDictionary(g => g.Key, g => FinancialRounding.Money(g.Sum(a => a.AppliedAmount)));

        var reversed = GetPostedReversedByInvoice(uow, ids);

        var net = new Dictionary<int, decimal>();
        foreach (var invoiceId in applied.Keys.Union(reversed.Keys))
            net[invoiceId] = NetApplied(applied.GetValueOrDefault(invoiceId, 0m), reversed.GetValueOrDefault(invoiceId, 0m));
        return net;
    }

    /// <summary>مجموع العكوس المُرحَّلة المرتبطة بكل فاتورة (اتجاه عكس سند قبض عميل) — استعلام واحد.</summary>
    public static Dictionary<int, decimal> GetPostedReversedByInvoice(
        IUnitOfWork uow, IReadOnlyCollection<int> invoiceIds)
    {
        var ids = invoiceIds?.Distinct().ToList() ?? new List<int>();
        if (ids.Count == 0)
            return new Dictionary<int, decimal>();

        var reversals = uow.CashReversals.ToList(
            r => r.Direction == CashReversalDirection.CustomerReceiptReversal
                 && r.Status == InvoiceStatus.Posted
                 && r.OriginalInvoiceId.HasValue
                 && ids.Contains(r.OriginalInvoiceId.Value),
            null);

        return reversals
            .GroupBy(r => r.OriginalInvoiceId!.Value)
            .ToDictionary(g => g.Key, g => FinancialRounding.Money(g.Sum(r => r.Amount)));
    }

    /// <summary>مجموع المخصص الصافي لفاتورة بيع واحدة من سندات القبض المرحّلة بعد العكوس المرحّلة.</summary>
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
