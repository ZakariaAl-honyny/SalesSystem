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
