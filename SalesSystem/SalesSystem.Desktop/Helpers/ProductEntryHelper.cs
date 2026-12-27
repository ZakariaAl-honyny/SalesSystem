using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Responses;
using Serilog;

namespace SalesSystem.Desktop.Helpers;

/// <summary>
/// البيت الواحد لسلوك «حقل إدخال الأصناف بالباركود» (<c>RULE-N42</c> · <c>RULE-N169</c>…<c>RULE-N172</c> ·
/// <c>RULE-N193</c>).
/// <para>
/// <b>يُوصَّل قبل</b> <c>KeyboardHelper.WireEnterAsTab</c> حتى يسبق معالج التنقل العام (<c>e.Handled = true</c>).
/// </para>
/// <list type="bullet">
/// <item><c>Enter</c> على حقل فارغ ⇒ <c>openSelection</c> (منتقي الأصناف).</item>
/// <item><c>Enter</c> (بلا معدِّل) على باركود مكتوب ⇒ <see cref="IProductDesktopService.ResolveBarcodeAsync"/> ثم يُعاد
/// الصنف <b>ووحدة المسح</b> (<c>ProductUnits.Barcode</c> هو مصدر الباركود الوحيد) إلى <c>onProductFound</c> —
/// وإن لم يوجد الباركود ⇒ <c>openSelection</c>. وتفريغ الحقل بعد النجاح مسؤولية <c>onProductFound</c> وحدها
/// (لا يُفرَّغ هنا فلا فراغ مزدوج — <c>RULE-N172</c>).</item>
/// <item><c>Esc</c> <b>لا يُوصَّل هنا</b> لأن <c>KeyPreview</c> يسبق <c>KeyDown</c> الحقل: اختصار Esc العام للشاشة
/// يسأل <see cref="TryClearOnEscape"/> أولاً — نصٌّ في الحقل ⇒ تفريغ فقط بلا إغلاق، وحقل فارغ ⇒ لا استهلاك فتُغلق الشاشة.</item>
/// </list>
/// </summary>
public static class ProductEntryHelper
{
    /// <summary>حارس التوصيل المزدوج (نمط <c>MarkWired</c> في <c>KeyboardHelper</c>) — الحقل يُوصَّل مرة واحدة فلا يتكرر المنتقي.</summary>
    private static readonly ConditionalWeakTable<TextBox, object> Wired = new();
    private static readonly object WiredMarker = new();

    /// <summary>
    /// يوصّل سلوك الباركود لحقل إدخال واحد — <b>مرة واحدة لكل حقل</b> (التوصيل الثاني يُتجاهل).
    /// <para>
    /// <b>يتطلب</b> <c>KeyboardHelper.WireEnterAsTab(scope, primaryButton)</c> (النسخة ثنائية الوسيط) ليُعلَن
    /// <c>Enter</c> مفتاحَ إدخال على الحقل (<c>PreviewKeyDown</c>) — وإلا ابتلعه <c>AcceptButton</c> (<c>RULE-N193</c>).
    /// </para>
    /// </summary>
    /// <param name="barcodeBox">حقل الباركود (TextBox قابل للكتابة).</param>
    /// <param name="serviceProvider">مزوّد الخدمات — يُحلّ منه <see cref="IProductDesktopService"/>.</param>
    /// <param name="openSelection">فتح منتقي الأصناف (يُستدعى للحقل الفارغ وللباركود غير الموجود).</param>
    /// <param name="onProductFound">تطبيق الصنف الموجود + وحدة المسح (قد تكون <c>null</c> إن تعذّر تحديدها) — وهو مسؤول وحده عن تفريغ الحقل بعد النجاح.</param>
    /// <param name="tip">تلميح الشاشة (اختياري) — يُظهر إشعار «الباركود غير مسجّل» قبل فتح المنتقي.</param>
    public static void Attach(
        TextBox barcodeBox,
        IServiceProvider serviceProvider,
        Func<Task> openSelection,
        Func<ProductDto, ProductUnitDto?, Task> onProductFound,
        ToolTip? tip = null)
    {
        ArgumentNullException.ThrowIfNull(barcodeBox);
        ArgumentNullException.ThrowIfNull(serviceProvider);
        ArgumentNullException.ThrowIfNull(openSelection);
        ArgumentNullException.ThrowIfNull(onProductFound);

        if (!MarkWired(barcodeBox)) return;

        bool busy = false;

        barcodeBox.KeyDown += async (_, e) =>
        {
            // Esc لا يُعالج هنا: اختصار الشاشة العام (KeyPreview) يسبقه ويسأل TryClearOnEscape — منطق واحد لا موضعان.
            if (e.KeyCode != Keys.Enter || e.Modifiers != Keys.None) return;

            // RULE-N42/N193 — استهلك Enter فلا ينقله محرّك التنقل العام أيضاً.
            e.Handled = true;
            e.SuppressKeyPress = true;

            if (busy) return;
            busy = true;

            try
            {
                await HandleEnterAsync(barcodeBox, serviceProvider, openSelection, onProductFound, tip);
            }
            catch (Exception ex)
            {
                // RULE-N205 — حدّ catch واحد لمعالج async void (البيت الواحد للرسالة).
                Log.Error(ex, "خطأ أثناء معالجة باركود الصنف");
                if (barcodeBox.FindForm() is { IsDisposed: false } form) form.Cursor = Cursors.Default;
                clsDialogs.Error("حدث خطأ أثناء البحث عن الصنف. يرجى إعادة المحاولة.");
            }
            finally
            {
                busy = false;
            }
        };
    }

    /// <summary>
    /// <c>Esc</c> داخل حقل الباركود (RULE-N42): <b>إن كان في الحقل نص</b> ⇒ يُفرَّغ فقط ولا يُغلق الشاشة؛
    /// <b>وإن كان فارغاً ⇒ لا يُستهلك</b> (<c>false</c>) فيُكمل Esc إلى إغلاق الشاشة.
    /// تُستدعى من اختصار <c>Esc</c> العام للشاشة <b>قبل</b> إغلاقها — لأن <c>KeyPreview</c> يسبق
    /// <c>KeyDown</c> الحقل فلا يرى الحقلُ الضغطةَ أولاً.
    /// </summary>
    /// <param name="barcodeBox">حقل الباركود.</param>
    /// <returns><c>true</c> إذا كان الحقل هو المركَّز وفيه نص ففُرِّغ (فلا يُغلق الشاشة).</returns>
    public static bool TryClearOnEscape(TextBox barcodeBox)
    {
        if (barcodeBox is null || barcodeBox.IsDisposed) return false;
        if (!barcodeBox.Focused && !barcodeBox.ContainsFocus) return false;
        if (string.IsNullOrWhiteSpace(barcodeBox.Text)) return false;

        barcodeBox.Clear();
        return true;
    }

    /// <summary>يسجّل الحقل في جدول التوصيل — يرجع <c>false</c> إذا كان موصولاً سابقاً (منع التوصيل المزدوج).</summary>
    private static bool MarkWired(TextBox box)
    {
        if (Wired.TryGetValue(box, out _)) return false;

        Wired.Add(box, WiredMarker);
        return true;
    }

    /// <summary>معالجة Enter: فارغ ⇒ المنتقي · باركود ⇒ بحث ثم تطبيق أو المنتقي.</summary>
    private static async Task HandleEnterAsync(
        TextBox barcodeBox,
        IServiceProvider serviceProvider,
        Func<Task> openSelection,
        Func<ProductDto, ProductUnitDto?, Task> onProductFound,
        ToolTip? tip)
    {
        string barcode = barcodeBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(barcode))
        {
            await openSelection();
            return;
        }

        var productService = serviceProvider.GetRequiredService<IProductDesktopService>();
        var form = barcodeBox.FindForm();

        try
        {
            if (form is { IsDisposed: false }) form.Cursor = Cursors.WaitCursor;

            var (product, scannedUnit) = await ResolveBarcodeAsync(productService, barcode);
            if (product is not null)
            {
                // تفريغ الحقل بعد النجاح مسؤولية onProductFound وحدها (موضع واحد — RULE-N172).
                await onProductFound(product, scannedUnit);
                return;
            }
        }
        finally
        {
            if (form is { IsDisposed: false }) form.Cursor = Cursors.Default;
        }

        // باركود غير مسجّل ⇒ منتقي الأصناف (نفس سلوك فاتورة البيع).
        if (tip is not null)
            clsInputFeedback.ShowInfoTooltip(barcodeBox, "الباركود غير مسجّل — سيُفتح منتقي الأصناف", tip);

        await openSelection();
    }

    /// <summary>
    /// يحلّ الباركود الممسوح إلى الصنف <b>ووحدة المسح</b> عبر <see cref="IProductDesktopService.ResolveBarcodeAsync"/>
    /// (مصدر الباركود <c>ProductUnits.Barcode</c> لا <c>ProductDto.Barcode</c> المشتق).
    /// </summary>
    private static async Task<(ProductDto? Product, ProductUnitDto? ScannedUnit)> ResolveBarcodeAsync(
        IProductDesktopService productService,
        string barcode)
    {
        var resolution = await productService.ResolveBarcodeAsync(barcode, default);
        if (!resolution.IsSuccess || resolution.Value is not { } hit) return (null, null);

        var productResult = await productService.GetByIdAsync(hit.ProductId, default);
        if (!productResult.IsSuccess || productResult.Value is not { } product)
        {
            Log.Warning("حُلّ الباركود {Barcode} إلى الصنف {ProductId} لكن تعذر تحميل بياناته: {Error}",
                barcode, hit.ProductId, productResult.Error);
            return (null, null);
        }

        ProductUnitDto? scannedUnit = null;
        var unitsResult = await productService.GetProductUnitsAsync(hit.ProductId, default);
        if (unitsResult.IsSuccess && unitsResult.Value is { } units)
            scannedUnit = units.FirstOrDefault(u => u.Id == hit.ProductUnitId);

        if (scannedUnit is null)
            Log.Warning("وحدة الباركود {ProductUnitId} للصنف {ProductId} غير موجودة في وحدات الصنف المحمَّلة",
                hit.ProductUnitId, hit.ProductId);

        return (product, scannedUnit);
    }
}
