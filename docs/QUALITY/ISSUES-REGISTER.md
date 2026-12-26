# سجل العيوب الدائم التراكمي (`ISSUES-REGISTER`)

> **السياسة:** لا يُحذف أي عيب بعد إصلاحه — يُحدَّث إلى `Closed` مع حفظ السبب الجذري والإصلاح و`Test ID` وإصدار الإغلاق (`docs/GOVERNANCE/TESTING-AND-QUALITY-POLICY.md`).  
> **النطاق:** وحدات MVP الفعلية فقط. لا تُنشأ ملفات فارغة لوحدات مستقبلية.

## الحالات المعتمدة
`Discovered → Triaged → Assigned → In Progress → Fixed → Automated Verified → Awaiting Manual Verification → Verified → Closed`  
حالات خاصة موثقة بالسبب: `Deferred` · `Rejected/Not a Bug` · `Won't Fix`.

## السجل التراكمي

| Issue ID | Module / Screen | Found In | Type | Severity | Description (فعلي vs متوقع) | Root Cause | Fix Ref | Test IDs | Manual Test | Status | Closed In |
|---|---|---|---|---|---|---|---|---|---|---|---|
| `ISS-001` | `G1 / AuthService.cs` | `G1` | Business Logic | Critical | `ChangePasswordAsync` كان يفرض كلمة المرور الحالية حتى عند `MustChangePassword=true` | غياب شرط `!user.MustChangePassword` | `G1` | `UserAuthRulesTests` | ✅ مقبول من المالك | `Closed` | `REL-001-MVP` |
| `ISS-002` | `G1 / UserService + MockSecurityData + clsValidation` | `G1` | Parity / Security | Major | تعارض كلمة المرور الافتراضية (`12345678` vs `123456`) وطول `6` | عدم توحيد سياسة الديسكتوب المحلي | `G1` (`"1"` · MinLength=`1`) | `UserAuthRulesTests` | ✅ مقبول من المالك | `Closed` | `REL-001-MVP` |
| `ISS-003` | `G1 / DirectUserService.cs` | `G1` | Logging (`O-008`) | Major | ابتلاع الاستثناءات بلا تسجيل Serilog | `catch (Exception)` صامت | `G1` | — | غير مطلوب | `Closed` | `REL-001-MVP` |
| `ISS-004` | `G1 / BackupService.cs` | `G1` | Security | Major | `RestoreBackupAsync` لم يتحقق من أن المسار داخل `_defaultBackupFolder` وينتهي بـ`.bak` | غياب فحص المسار الكامل | `G1` | — | ✅ مقبول من المالك | `Closed` | `REL-001-MVP` |
| `ISS-005` | `G1 / frmCRUDUserMaster.cs` | `G1` | UI Messaging | Major | عرض `DuplicateEntry`/`ValidationError` بـ`clsDialogs.Error` + عدم إعلام المدير بكلمة المرور الافتراضية | عدم تفريق `ErrorCode` | `G1` | — | ✅ مقبول من المالك | `Closed` | `REL-001-MVP` |
| `ISS-006` | `G2 / frmImportProductsExcel + frmProductSelection` | `G2` | Crash (`L-01`) | Critical | `colTrackExpiry.Index` كان `null` (خطأ `NullReferenceException` مضمون عند المعاينة)، و`colUnitName.Index` غير محمي | مرجع مباشر لحقل عمود Designer قد يكون غير مهيأ | `G2` (بحث آمن عبر `DataPropertyName` / `Columns.Contains`) | — | ✅ مقبول من المالك | `Closed` | `REL-001-MVP` |
| `ISS-007` | `G2 / Direct{Category,Unit,Warehouse,Product}Service.cs` | `G2` | Logging (`O-008`) | Major | 30 كتلة `catch (Exception)` صامتة بلا تسجيل `Serilog.Log.Error` | ابتلاع الاستثناءات في الأغلفة المباشرة | `G2` (إضافة `Serilog.Log.Error` في 30 موضعاً) | — | غير مطلوب | `Closed` | `REL-001-MVP` |
| `ISS-008` | `G2 / frmCRUD{Category,Unit,Warehouse,Product,ProductUnit}Master.cs` | `G2` | UI Messaging (`L-09`) | Major | عرض أخطاء `ValidationError`/`DuplicateEntry`/`DuplicateBarcode` عبر `clsDialogs.Error` بدل تلميح الحقل | عدم تفريق `ErrorCode` عند الحفظ | `G2` (توجيه لـ`clsInputFeedback.ShowRejectTooltip`) | — | ✅ مقبول من المالك | `Closed` | `REL-001-MVP` |
| `ISS-009` | `G2 / frmCRUD{Category,Unit,Warehouse,Product}Master.Designer.cs` | `G2` | UI UX (`L-05`) | Minor | حقل رقم السجل `txtId` (سابقاً `txtCode`) للقراءة فقط بخلفية بيضاء `Color.White` | عدم تمييز الحقول غير القابلة للتعديل بصرياً | `G2` (`SystemColors.Control` + توحيد `txtId`) | — | ✅ مقبول من المالك | `Closed` | `REL-001-MVP` |
| `ISS-010` | `G3 / Direct{Customer,Supplier}Service.cs` | `G3` | Logging (`O-008`) | Major | 12 كتلة `catch (Exception)` صامتة بلا تسجيل `Serilog.Log.Error` | ابتلاع الاستثناءات في الأغلفة المباشرة | `G3` (إضافة `Serilog.Log.Error` في 12 موضعاً) | — | غير مطلوب | `Closed` | `REL-001-MVP` |
| `ISS-011` | `G3 / frmCRUD{Customer,Supplier}Master.cs` | `G3` | UI Messaging + UX (`L-07`/`L-09`/`L-15`) | Major | بقاء `cbFilterBy`، وعدم مزامنة `chkShowInactive` مع `cbStatus`، وعرض `ValidationError`/`DuplicateEntry` بـ`clsDialogs.Error` | تطبيق الدروس المتراكمة استباقيًا | `G3` (بحث مباشر + مزامنة الفلتر + `Tooltip`) | — | ✅ مقبول من المالك | `Closed` | `REL-001-MVP` |
| `ISS-012` | `G3 / frmCRUD{Customer,Supplier}Master.Designer.cs` | `G3` | UI UX (`L-05`) | Minor | حقل `txtId` بخلفية بيضاء وغير معطّل (`Enabled = true`) | فحص `txtCode` فقط وتجاوز `txtId` | `G3` (`Enabled = false` + `SystemColors.Control`) | — | ✅ معتمد مع `G3` | `Closed` | `REL-001-MVP` |
| `ISS-013` | `G3 / frm{Customer,Supplier}Selection.cs` | `G3` | UI Localization (`L-20`) | Minor | ظهور عناوين أعمدة إنجليزية (`Id`/`Name`/`Phone`/`Email`) في شبكة الاختيار | غياب `Caption`/`HeaderText` العربي عند ربط `DataTable` | `G3` (تعريب العناوين) | — | ✅ معتمد مع `G3` | `Closed` | `REL-001-MVP` |
| `ISS-014` | `G4 / frmImportOpeningStockExcel + frmListInventory{Batches,Transactions}` | `G4` | UI UX (`L-07`) | Minor | بقاء قائمة `cbFilterBy` وعنوانها في شاشات الاستيراد والقوائم | تطبيق معيار البحث المباشر استباقيًا | `G4` (حذف `cbFilterBy` + بحث مباشر شامل) | — | ✅ مقبول من المالك (2026-12-26) | `Closed` | `REL-001-MVP` |
| `ISS-015` | `G4 / ExcelTemplateStyleHelper.cs` | `G4` | UI UX (Excel) | Major | قوالب Excel (الأصناف 14 عموداً · الأرصدة 12) أعرض من شاشة عادية فتُطلب تمريراً أفقياً، والنص صغير | عروض/ارتفاعات/زوم/خط غير مضغوطة في البيت الواحد | `G4` (ضغط العروض + Zoom 85 + خط 10 + ارتفاعات محسوبة) | — | ✅ مقبول من المالك (2026-12-26) | `Closed` | `REL-001-MVP` |
| `ISS-016` | `G4 / 6 شاشات Designer (PlaceholderText)` | `G4` | UI UX (`L-07`) | Minor | نصوص إرشادية عامة/غير موجودة في حقول البحث | `PlaceholderText` غائب أو عام لا يذكر الأعمدة | `G4` (نص وصفي في 6 شاشات) | — | ✅ مقبول من المالك (2026-12-26) | `Closed` | `REL-001-MVP` |
| `ISS-017` | `G4 / frmListInventoryTransactions` | `G4` | UI UX (Control type) | Minor | الوارد/الصادر `CheckBox`ان متضاربان بدل حصر متبادل | نوع الكنترول غير مطابق للدلالة | `G4` (`pnlMovementFilter` + 3 `RadioButton` + معالج واحد) | — | ✅ مقبول من المالك (2026-12-26) | `Closed` | `REL-001-MVP` |
