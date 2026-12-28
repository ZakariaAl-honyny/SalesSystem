using SalesSystem.DTO;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Desktop.Helpers;

/// <summary>
/// RULE-N268 — حدث إرجاع الاختيار (DataBack) من منتقٍ إلى الشاشة الطالبة: يحمل <b>الكائن المحمَّل كاملاً</b>
/// (وليس <c>Id</c> فقط) فيُطلَق عند الاختيار وقبل إغلاق الحوار، وتستهلكه الشاشة الطالبة بلا إعادة قراءة من الخدمة.
/// <para>
/// البيت الواحد للمفوّض — ممنوع أن يعرّف كل منتقٍ مفوّضه الخاص (<c>RULE-N169</c>/<c>RULE-N172</c>).
/// </para>
/// <para>
/// المنشأ: نمط <c>DataBackEventHandler</c> في مرجع المالك <c>DVLD_System</c> (<c>V2_Archive/Version 14/</c> — <c>People/frmFindPerson.cs</c>).
/// </para>
/// </summary>
/// <typeparam name="T">نوع الكائن المحمَّل الذي يُرجعه المنتقي (DTO).</typeparam>
/// <param name="sender">المنتقي الذي أطلق حدث الاختيار.</param>
/// <param name="value">الكائن المختار كاملاً (نفس الكائن الذي تحمله الخاصية <c>SelectedX</c>).</param>
public delegate void DataBackEventHandler<T>(object sender, T value);

/// <summary>
/// RULE-N268 — حمولة منتقي الأصناف <c>frmProductSelection</c>: الصنف المحمَّل كاملاً + الوحدة المختارة (قد تكون <c>null</c>).
/// تُمرَّر عبر <c>DataBack</c> مرة واحدة في مسار القبول فتُستهلك بلا إعادة قراءة من الخدمة.
/// </summary>
/// <param name="Product">الصنف المحمَّل من الخدمة (نفس <c>SelectedProduct</c>).</param>
/// <param name="Unit">الوحدة المختارة في المنتقي (نفس <c>SelectedUnit</c> — قد تكون <c>null</c> عند اختيار الصنف بلا وحدة).</param>
public readonly record struct ProductSelectionData(ProductDto Product, ProductUnitDto? Unit);
