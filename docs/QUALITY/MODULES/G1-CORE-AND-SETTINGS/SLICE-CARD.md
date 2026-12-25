# G1 — الدخول والتهيئة الأساسية والمستخدمون

- **الترتيب:** 1 من 9 · **الاعتمادية:** — · **الحالة:** `Planned`
- **الشاشات الفعلية (8):** `frmLogin`, `frmMain`, `frmDashboard`, `frmCRUDUserMaster`, `frmPasswordChange`, `frmFormatingSetting`, `frmChangeSystemColorsSettings`, `frmBackup`

## حالات الاختبار المرتبطة (`TC-G1-*`)
| Test ID | الوصف | النوع | الحالة |
|---|---|---|---|
| `TC-G1-001` | تسجيل الدخول الصحيح والخاطئ وتوجيه `frmMain` | Manual + Unit | Not Run |
| `TC-G1-002` | تغيير كلمة المرور وإدارة المستخدمين (بلا كشف أسرار) | Integration + Manual | Not Run |
| `TC-G1-003` | حفظ واسترجاع إعدادات التنسيق والألوان والنسخ الاحتياطي | Manual | Not Run |

## العيوب المرتبطة (`ISS-*`)
*(تُسجَّل في `docs/QUALITY/ISSUES-REGISTER.md` وتُذكر هنا بالمعرّف فقط)*

## بوابة الإغلاق
- [ ] `dotnet build` ناجح من `orchestrator`
- [ ] الاختبارات الآلية المخوّلة ناجحة (`--no-build`)
- [ ] مراجعة `code-reviewer` (`PASS`)
- [ ] اختبار المالك اليدوي (سياسة الرسائل الأربع: `Inline`/`Context`/`Error`/`Success`)
