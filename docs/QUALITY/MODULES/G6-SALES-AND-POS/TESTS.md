# حالات اختبار المجموعة G6-SALES-AND-POS

> المرجع: \SLICE-CARD.md\ · كود الاختبارات الآلية في \SalesSystem/SalesSystem.Tests/\.

| Test ID | النوع | الوصف | الحالة | آخر نتيجة |
|---|---|---|---|---|
| `TC-G6-001` | Unit + Manual | إنشاء/تعديل مسودة بيع وإدخال أصناف/باركود ومجاميع (`LineTotal`/`NetTotal`) | Not Run | تكامل آلي بلا مزوّد EF — التحقق اليدوي بانتظار المالك |
| `TC-G6-002` | Integration + Manual | ترحيل بيع: خصم FIFO/FEFO (`RULE-N210`) ورفض كمية أكبر من الرصيد | Not Run | تكامل آلي بلا مزوّد EF — التحقق اليدوي بانتظار المالك |
| `TC-G6-003` | Integration + Manual | احتساب تكلفة السطر والربح من الدفعات (`RULE-N211`) وتطابق تقرير الربحية | Not Run | تكامل آلي بلا مزوّد EF — التحقق اليدوي بانتظار المالك |
| `TC-G6-004` | Integration + Manual | إلغاء مسودة بيع + رفض إلغاء فاتورة بيع مُرحَّلة (العكس بمرتجع بيع) | Not Run | تكامل آلي بلا مزوّد EF — التحقق اليدوي بانتظار المالك |
| `TC-G6-005` | Manual | بند تحقق المبيعات (تجزئة + جملة): تغيير وضع البيع يبدّل سعر الصنف المعروض/المحتسب ويُحسب `LineTotal` بالسعر الصحيح | Not Run | التحقق اليدوي بانتظار المالك |
| `Suite` | Unit | مجموعة `SalesSystem.Tests` (108 سابقة + اختبارا `SalesReportDtoTests` الجديدان) | `Passed` | `110/110` · 0 Failed · 0 Skipped (`dotnet test SalesSystem/SalesSystem.Tests/SalesSystem.Tests.csproj --no-build --nologo -p:ArtifactsPath=…ss-artifacts` · 2026-12-26) |
| `SalesReportDtoTests` | Unit | اختبارا `ISS-047` — `SalesReportDto.InvoiceNo` الحقيقي (لا `Id`) | `Passed` | `2/2` · 0 Failed · 0 Skipped (2026-12-26) |

