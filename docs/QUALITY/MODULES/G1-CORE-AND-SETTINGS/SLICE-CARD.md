# G1 — الدخول والتهيئة الأساسية والمستخدمون

- **الترتيب:** 1 من 9 · **الاعتمادية:** — · **الحالة:** `Owner Approved` (MVP — 2026-12-26)
- **ملاحظات MVP المؤجلة:** راجع `docs/QUALITY/FUTURE-BACKLOG.md` (`BL-G1-01`..`BL-G1-03`, `BL-G1-05` — أي ميزة أو حذف مستقبلي يخص `G1` يُعاد إلى هذا المجلد ويُحدَّث تراكميًا).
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
- [x] `dotnet build` ناجح من `orchestrator` (`0 Errors`)
- [x] الاختبارات الآلية المخوّلة ناجحة (`--no-build` — `92/92 Passed`)
- [x] مراجعة وتدقيق الكود والأدلة
- [x] اختبار المالك اليدوي واعتماد `G1` للنسخة الأولية (2026-12-26)
