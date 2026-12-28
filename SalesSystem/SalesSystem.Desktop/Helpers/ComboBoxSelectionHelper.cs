namespace SalesSystem.Desktop.Helpers;

/// <summary>
/// البيت الواحد لقراءة المعرّف المختار من قوائم <c>ComboBox</c> (<c>RULE-N169</c>…<c>RULE-N172</c>):
/// كانت <c>TryGetSelectedId</c> مكرّرة حرفياً في أربعة محرّرات بمجلد
/// <c>Screens/CashDocuments/Controls</c> — نُقلت هنا مرة واحدة بنفس الجسم بلا تغيير سلوك.
/// </summary>
public static class ComboBoxSelectionHelper
{
    /// <summary>معرّف العنصر المختار في قائمة منسدلة (بلا تحويل صريح قد يرمي على معرّف <c>short</c>).</summary>
    public static int? TryGetSelectedId(ComboBox combo) => combo.SelectedValue switch
    {
        int id => id > 0 ? id : null,
        short shortId => shortId > 0 ? shortId : null,
        byte byteId => byteId > 0 ? byteId : null,
        long longId when longId is > 0 and <= int.MaxValue => (int)longId,
        _ => null
    };
}
