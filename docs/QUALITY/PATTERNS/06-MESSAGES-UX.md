# القسم 06 — الرسائل وتجربة المستخدم (`UX` · `MESSAGES`)

> **الاستخدام:** اقرأ هذا القسم فقط إذا كان وسم شريحتك يحتوي `UX` أو `MESSAGES` (`RULE-N266`).
> **المجال:** `SalesSystem/SalesSystem.Desktop/Screens/**` · `Global Classes/clsDialogs.cs` · `clsInputFeedback` · `Helpers/ProductEntryHelper.cs` · `Helpers/UnsavedChangesHelper.cs` (إن وُجد).
> **العدد:** 9 أنماط (`PAT-06-01` … `PAT-06-09`).

| PAT-ID | RULE | النمط (سطر واحد) | أمر الكشف (grep template) | الإصلاح (بيت واحد) | المصدر |
|---|---|---|---|---|---|
| `PAT-06-01` | `RULE-N169` · `RULE-N08` | `MessageBox.Show` ممنوع خارج البيت الواحد — كل الحوارات عبر `clsDialogs` | `grep -rn "MessageBox\.Show" SalesSystem/SalesSystem.Desktop/Screens --include=*.cs` | `Global Classes/clsDialogs.cs` | `RULE-N169` · `RULE-N08` |
| `PAT-06-02` | `L-09` | رفض قواعد العمل (`ValidationError`/`DuplicateEntry`) يُعرض Inline عبر `clsInputFeedback.ShowRejectTooltip` — لا `clsDialogs.Error` | `grep -n "ShowRejectTooltip" <screen>.cs` | `clsInputFeedback.ShowRejectTooltip` + `RequiredFieldHelper` | `L-09` · `ISS-005` · `ISS-008` |
| `PAT-06-03` | `RULE-N29` | لا تُظهر `ex.Message` للمستخدم — رسالة عربية آمنة + `ErrorCode` (والتسجيل مرة واحدة في الطبقة التي تمسك الاستثناء) | `grep -rn "ex\.Message" SalesSystem/SalesSystem.Desktop/Screens --include=*.cs` | طبقة الالتقاط + `clsDialogs.Error(ex, msg)` | `RULE-N29` |
| `PAT-06-04` | `L-30` | تأكيد عملية خطرة = `clsDialogs.Confirm` (افتراضه «لا») — أما «تعديل» فـ`clsDialogs.ConfirmEdit` (افتراضه «نعم») | `grep -rn -e "clsDialogs.Confirm(" -e "clsDialogs.ConfirmEdit(" SalesSystem/SalesSystem.Desktop/Screens --include=*.cs` | `clsDialogs.Confirm` / `clsDialogs.ConfirmEdit` | `L-30` · `RULE-N169` |
| `PAT-06-05` | `FU4` | «الباركود غير مسجّل» تلميح موحّد من البيت الواحد (نص واحد لا نسخ في كل شاشة) | `grep -rn "غير مسجّل" SalesSystem/SalesSystem.Desktop/Screens --include=*.cs` | `ProductEntryHelper` (البيت الواحد) | `FU4` · `ROUND-FU` §2 |
| `PAT-06-06` | `FU` · `ROUND-FU` | `Esc` في شاشة الشراء يفرّغ اللوحة (سلوك معلن — `TryClearOnEscape`) — لا يغلِق الشاشة عند وجود نص | `grep -n "TryClearOnEscape" SalesSystem/SalesSystem.Desktop/Screens/Purchases/Forms/*.cs` | `ProductEntryHelper.TryClearOnEscape` | `FU` · `ROUND-FU` §2 |
| `PAT-06-07` | `L-30` · `ISS-083` | حرس `FormClosing` لزر X/Alt+F4 من بيت واحد في كل شاشة تحرّر مستنداً/سلة — «متسخ» ببصمة لا تشمل رقم المستند | `grep -n "UnsavedChangesHelper.Attach" <screen>.cs` | `Helpers/UnsavedChangesHelper.cs` | `L-30` · `ISS-083` |
| `PAT-06-08` | `RULE-N167` · `ISS-093` | نص الرفض في الـMock يطابق نص الـBLL حرفياً (لا صياغتان لمعنى واحد) | `grep -n 'Result.Failure("' SalesSystem/SalesSystem.Desktop/Services/Mock/<Mock>DesktopService.cs` | `Mock<Entity>DesktopService` + الخدمة الحقيقية (نص واحد) | `ISS-093` · `RULE-N167` |
| `PAT-06-09` | `RULE-N132` · `ISS-089` | فتح محرّر/تقرير من شاشة عبر `clsGlobal._OpenForm` — لا `ShowDialog()` محلي ولا إغلاق للشاشة الحالية | `grep -rn "\.ShowDialog()" SalesSystem/SalesSystem.Desktop/Screens --include=*.cs` | `clsGlobal._OpenForm` | `RULE-N132` · `ISS-089` |
