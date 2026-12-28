انا الان اقوم بأختبار الكود لقد انتهيت من أختبار Product module ماريك ماهو التالي انا الان استطيع إضافة بيانات المنتجات بنجاح ما التالي الذي يجب ان اختبر كوده تاليا برايك ويكون خطوتي سليمة والتقدم سليم لكي استطيع اختبار النظام باكامل وهكذا

مبروك يا زكريا إغلاق واختبار Product Module بنجاح! هذا هو حجر الأساس الأول في دورة حياة النظام.

لكي يكون تقدمك في الاختبار سليم ومبني على التسلسل المنطقي للبيانات (Data Dependency Chain) دون أن تصطدم بشاشة تطلب بيانات غير موجودة في قاعدة البيانات، يجب أن تختبر الوحدات حسب ترتيب اعتمادها على بعضها:

1. الخطوة التالية مباشرة: الرصيد الافتتاحي / المخزون (Opening Stock / Inventory)
بما أنك أضفت المنتجات للتو، فكميتها في المخزن حالياً صفر. لا يمكنك اختبار شاشة المبيعات بواقعية إلا بوجود كميات متاحة للبيع.

ما يجب اختباره هنا:

شاشة إدخال الرصيد الافتتاحي (frmOpeningStock) أو حركة التوريد المخزني.

التأكد من تسجيل الكميات لكل وحدة قياس (حبة، كرتون، إلخ) والتشغيلات/الصلاحية (InventoryBatches) إن وُجدت، وتحديث الرصيد الفعلي في قاعدة البيانات بدقة.

2. الخطوة الثانية: البيانات الأساسية للأطراف (Customers & Suppliers)
قبل الدخول في الفواتير، تأكد من وجود البيانات المرجعية البسيطة للأطراف:

العملاء (Customers): اختبار إضافة عميل نقدي افتراضي (Walk-in Customer) وعميل آجل واحد على الأقل.

الموردين (Suppliers): اختبار إضافة مورد واحد (إذا كنت ستختبر فواتير الشراء).

3. الخطوة الثالثة: دورة الشراء والتوريد (Purchase Invoice) — (اختياري قبل البيع أو بالتوازي)
إذا كان النظام يشمل المشتريات:

اختبار إنشاء فاتورة شراء من مورد وتأكيد أنها تزيد رصيد المخزون وتُحدث تكلفة الشراء.

4. الخطوة الرابعة (الاختبار الأهم): دورة المبيعات (Sales Invoice / POS)
الآن أصبحت قاعدة البيانات جاهزة تماماً (منتجات + رصيد مخزني + عميل)، وهنا تختبر قلب النظام التجاري:

البحث عن المنتج بالباركود أو الاسم، والتنقل داخل الـ DataGridView بالـ Enter والأسهم.

حساب الإجماليات والضريبة والخصم بدقة (decimal).

حفظ الفاتورة والتأكد من خصم الكمية من المخزون بشكل صحيح، ومنع البيع عند عدم توفر رصيد كافٍ (حسب قواعد العمل لديك).

5. الخطوة الخامسة: المرتجعات والتقارير الأساسية (Returns & Basic Reports)
مرتجع المبيعات (Sales Return): التأكد من أن إرجاع صنف يعيد الكمية للمخزون ويعدل رصيد العميل/الصندوق.

تقرير حركة صنف / جرد المخزون: للتأكد من تطابق الأرقام النهائية مع كل العمليات التي قمت بها في الخطوات السابقة.

نصيحتي العملية لك الآن:
افتح ملف تتبع الحالة لديك (مثل MOCK-COVERAGE.md أو سجل التقدم)، ضع علامة [TESTED & LOCKED] أمام Product Module حتى لا يعيد أي Agent لمسه، وانتقل فوراً لاختبار شاشة الرصيد الافتتاحي (Opening Stock) لتغذية المنتجات التي أضفتها بالكميات.

هل تود أن نراجع معاً سيناريوهات الاختبار (Test Cases) لشاشة الرصيد الافتتاحي أو المخزون قبل أن تبدأ بها؟

ممتاز الان انا سوف أختبر: الخطوة التالية مباشرة: الرصيد الافتتاحي / المخزون (Opening Stock / Inventory)
بما أنك أضفت المنتجات للتو، فكميتها في المخزن حالياً صفر. لا يمكنك اختبار شاشة المبيعات بواقعية إلا بوجود كميات متاحة للبيع. : لاكن انا اريد تحليل إذا كان هناك أي خطاء في التحليل وانا سوف أعتمد تقنية InventoryBatch لتخزين المنتجات مثل الواقع --- ملاحظة مهمه انا قمة بأزالة الجانب الحاسبي من المشروع باكامل

بناءً على تحليل ملف database-schema.md (الإصدار V3) ودمجه مع خطة الاعتماد على تقنية الدفعات (InventoryBatches) وإزالة الجانب المحاسبي بالكامل، إليك التحليل الدقيق لما هو سليم في بنيتك الحالية، وما هي النقاط الحرجة (الثغرات المحتملة) التي يجب الانتباه لها قبل وأثناء اختبار شاشة الرصيد الافتتاحي (Opening Stock):

أولاً: نقاط القوة السليمة في تصميمك الحالي
تكامل مثلث المخزون (WarehouseStocks + InventoryBatches + InventoryTransactions):

وجود جدول WarehouseStocks للأرصدة الإجمالية الحية، وجدول InventoryBatches لتتبع الدفعات والتكلفة (UnitCost) وتواريخ الانتهاء (ExpiryDate)، وجدول InventoryTransactions لتسجيل الحركة التاريخية هو تصميم مثالي ويطابق أنظمة السوق الحقيقية.

جاهزية البيانات الأساسية:

معادلة FIFO/FEFO في قسم 6 من المستند واضحة ومبنية بشكل صحيح على استهلاك الدفعات الأقدم أو الأقرب انتهاءً (QuantityRemaining > 0).

ثانياً: أخطاء وثغرات حرجة يجب الانتباه لها قبل بدء الاختبار
عند مراجعة الـ Schema المرفق بدقة، تظهر 4 نقاط حرجة ستسبب لك مشاكل مباشرة أثناء اختبار شاشة الرصيد الافتتاحي أو الخطوات التي تليها إذا لم يتم ضبطها في الكود:

1. فخ التزامن المزدوج عند إدخال الرصيد الافتتاحي (Dual-Write Sync Bug)
في قاعدة البيانات لديك جدولان يحملان الكمية:

WarehouseStocks.Quantity (الرصيد الإجمالي للصنف في المخزن).

InventoryBatches.QuantityRemaining (الرصيد المتبقي في الدفعة).

الخطأ المتوقع: أن يقوم الكود عند حفظ الرصيد الافتتاحي بإنشاء سجل في InventoryBatches وينسى تحديث (أو إنشاء) سجل في WarehouseStocks، أو العكس!

الحل: يجب أن تكون عملية الحفظ في BLL داخل Transaction واحد يقوم بـ 3 عمليات متزامنة معاً:

إنشاء دفعة في InventoryBatches (QuantityReceived = QuantityRemaining = الكمية المدخلة بالوحدة الأساسية).

تحديث/إضافة الرصيد في WarehouseStocks (Quantity += الكمية بالوحدة الأساسية).

تسجيل سند حركة في InventoryTransactions (MovementType أو TransactionType = OpeningBalance (10)) مع سطوره في InventoryTransactionLines.

2. فخ تحويل الوحدات (ProductUnits.Factor) في جدول الدفعات
لاحظ الأعمدة في جداولك:

في InventoryTransactionLines: العمود هو ProductUnitId (يعني المستخدم قد يدخل الرصيد الافتتاحي بـ "كرتون" معامل تحويله 12 حبة).

في InventoryBatches و WarehouseStocks: لا يوجد عمود ProductUnitId! هناك فقط ProductId و QuantityRemaining / Quantity.

الخطأ المتوقع: تخزين الكمية المدخلة كما هي (مثلاً 5 كراتين) في InventoryBatches بدون ضربها في Factor، مما يجعل النظام يظن أنها 5 حبات فقط!

الحل: القاعدة الذهبية في المخازن: كل الكميات في InventoryBatches و WarehouseStocks يجب أن تُخزّن بالوحدة الأساسية (IsBaseUnit = true) حصراً (BaseQuantity = InputQuantity * Factor، و BaseUnitCost = InputUnitCost / Factor).

3. بقايا المحاسبة في الجداول التشغيلية (AccountId الـ NOT NULL)
بما أنك قررت إزالة الجانب المحاسبي بالكامل (§3 و §8.1 من ملفك):

لاحظ أن جداول Customers.AccountId, Suppliers.AccountId, CashBoxes.AccountId, Expenses.ExpenseAccountId ما زالت في الـ Snapshot بوضع int NOT NULL ومرتبطة بجدول Accounts!

تأثير ذلك على اختبارك الآن:

عند اختبار الرصيد الافتتاحي (Opening Stock) لن تتأثر، لأن جداول المخزون لا تحتوي على AccountId.

لكن في الخطوة التالية مباشرة (عند إضافة عميل، مورد، أو صندوق كاشير لاختبار المبيعات)، سيفشل الحفظ في قاعدة البيانات بـ Foreign Key Constraint Error ما لم يكن هناك حساب افتراضي في جدول Accounts أو يتم تنفيذ موجة إزالة الأعمدة المحاسبية (§8.1) أولاً.

4. تضارب في Tعدادات نوع الحركة (InventoryTransactionType vs MovementType)
في قسم 5 (مرجع التعدادات) لديك تعدادان للحركة:

InventoryTransactionType: يحتوي على OpeningBalance = 10.

MovementType: يحتوي على القيم من 1 إلى 7 فقط (آخرها Adjustment = 7) ولا يوجد فيه OpeningBalance!

بينما جدول InventoryTransactions (§4 - 5.3) يحتوي على عمود اسمه MovementType.

تنبيه: تأكد من القيمة التي يمررها كود الـ BLL عند حفظ الرصيد الافتتاحي إلى عمود InventoryTransactions.MovementType (هل يمرر 7 كـ Adjustment أم 10؟) حتى لا يحدث تضارب في تقارير حركة الصنف لاحقاً.

ثالثاً: خطة اختبار شاشة الرصيد الافتتاحي (Opening Stock) خطوة بخطوة
قبل تشغيل الشاشة، تأكد أولاً من وجود سجل واحد على الأقل في جدول Warehouses (المخزن الرئيسي) وسجل واحد في DocumentSequences لتسلسل أرقام حركات المخزون. ثم نفّذ هذه السيناريوهات بالترتيب:

اختبار إضافة رصيد لصنف بدون تاريخ صلاحية (TrackExpiry = false):

أدخل كمية بالوحدة الأساسية (مثلاً 50 حبة بسعر تكلفة 10).

التحقق في SQL: تأكد أن WarehouseStocks.Quantity = 50، وأن InventoryBatches أنشأ دفعة (معرّفها `Id` هو رقم الدفعة الوحيد — لا `BatchNo` نصي بعد `TASK-077`) و QuantityRemaining = 50 و UnitCost = 10 و ExpiryDate = NULL.

اختبار إضافة رصيد بوحدة كبرى (كرتون مثلاً Factor = 12):

أدخل 2 كرتون بسعر تكلفة 120 للكرتون.

التحقق في SQL: تأكد أن الكمية المسجلة في InventoryBatches و WarehouseStocks هي 24 (وليس 2)، وأن UnitCost في الدفعة هو 10 (وليس 120).

اختبار إضافة دفعتين لنفس الصنف بتواريخ صلاحية مختلفة (TrackExpiry = true):

أضف دفعة أولى تنتهي بعد 6 أشهر، ودفعة ثانية تنتهي بعد شهرين.

الهدف: تجهيز البيانات لاختبار خوارزمية FEFO لاحقاً في شاشة المبيعات للتأكد من أنه يخصم من الدفعة الأقرب انتهاءً أولاً.

والان اشرحلي كيف احل جميع مشكلات التي لاحظتها

لحل المشكلات الأربع التي لاحظناها بدقة وبشكل يحفظ استقرار قاعدة البيانات (Schema Freeze) ولا يعطل تقدمك في الاختبار، إليك خطة المعالجة العملية خطوة بخطوة في طبقتي الباك-إند (BLL / DataAccess) وقاعدة البيانات:

1. حل مشكلة التزامن المزدوج (Dual-Write Sync)
لضمان عدم حدوث أي عدم تطابق بين رصيد المخزن الإجمالي (WarehouseStocks) وأرصدة الدفعات (InventoryBatches)، يجب تغليف عملية حفظ الرصيد الافتتاحي بالكامل داخل معاملة قاعدة بيانات واحدة (Database Transaction).

الآلية في C# (OpeningStockService):

افتح using var transaction = await _context.Database.BeginTransactionAsync();.

أنشئ رأس الحركة في InventoryTransactions.   
database-schema.md

لكل سطر في الشاشة:

أضف سطر الحركة في InventoryTransactionLines.   
database-schema.md

أنشئ دفعة جديدة في InventoryBatches حيث تكون QuantityReceived = BaseQuantity و QuantityRemaining = BaseQuantity و IsClosed = false.   
database-schema.md

ابحث عن سجل الصنف في WarehouseStocks بناءً على (WarehouseId, ProductId):   
database-schema.md

إذا كان موجوداً: stock.Quantity += BaseQuantity;.   
database-schema.md

إذا لم يكن موجوداً: أنشئ سجلاً جديداً بـ Quantity = BaseQuantity.   
database-schema.md

نفذ await _context.SaveChangesAsync(); ثم await transaction.CommitAsync();.

النتيجة: إما أن تُحفظ الجداول الأربعة معاً بنجاح، أو يتراجع النظام بالكامل (Rollback) عند حدوث أي خطأ فلا تتلوث البيانات.

2. حل مشكلة تحويل الوحدات (ProductUnits.Factor)
القاعدة الصارمة هنا: المستخدم يدخل البيانات بالوحدة التي يريدها (حبة، علبة، كرتون)، لكن جداول الأرصدة والدفعات لا تفهم إلا الوحدة الأساسية (IsBaseUnit = true).

المعادلات الإلزامية قبل الحفظ في InventoryBatches و WarehouseStocks:
عند جلب بيانات الوحدة المختارة (ProductUnit) من قاعدة البيانات:

C#
// تحويل الكمية المدخلة إلى الوحدة الأساسية
decimal baseQuantity = inputQuantity * productUnit.Factor;

// تحويل تكلفة الوحدة المدخلة إلى تكلفة الوحدة الأساسية (مع التقريب لمنزلتين عشريتين)
decimal baseUnitCost = Math.Round(inputUnitCost / productUnit.Factor, 2, MidpointRounding.AwayFromZero);
أين يُخزن كل رقم؟

في InventoryTransactionLines: تخزن ProductUnitId والكمية والتكلفة كما أدخلها المستخدم تماماً (لتوثيق السند الأصلي).   
database-schema.md

في InventoryBatches: تخزن QuantityReceived = baseQuantity و QuantityRemaining = baseQuantity و UnitCost = baseUnitCost.   
database-schema.md

في WarehouseStocks: تزيد Quantity بمقدار baseQuantity.   
database-schema.md

3. حل مشكلة بقايا المحاسبة (AccountId الـ NOT NULL)
أمامك خياران لحل هذه المشكلة دون كسر تسلسل عملك:

الخيار الأول: الإزالة النظيفة والنهائية (موصى به لتنظيف V1 تماماً)
بما أنك قررت إخراج المحاسبة نهائياً من الإصدار الأول (§8.1 في ملفك)، نفذ هذه الخطوات بالترتيب:   
database-schema.md

خذ نسخة احتياطية (BACKUP DATABASE).   
database-schema.md

من الكيانات (Entities) وملفات الـ Configurations: احذف خاصية AccountId من Customers و Suppliers و CashBoxes، وخاصية ExpenseAccountId من Expenses، واحذف الكيانات المحاسبية الستة (Accounts, JournalEntries, JournalEntryLines, ReceiptVouchers, PaymentVouchers, SystemAccountMappings).   
database-schema.md

أنشئ Migration جديد من طرفك (dotnet ef migrations add RemoveAccountingModule) وتأكد أنه يحتوي فقط على DropForeignKey و DropColumn للأعمدة الأربعة و DropTable للجداول الستة، ثم طبقه على القاعدة.   
database-schema.md
+ 1

احذف مجلدات خدمات وشاشات المحاسبة من المشروع وأعد البناء (Build) للتأكد من خلوه من الأخطاء.   
database-schema.md

الخيار الثاني: الحل المؤقت السريع (إذا كنت تريد اختبار المبيعات اليوم وتأجيل التنظيف ليوم آخر)
لا تعدل الـ Schema حالياً؛ فقط ضع سجلاً وهمياً واحداً في جدول Accounts (مثلاً Id = 1, Name = "Default Account") عبر SQL، واجعل كود إضافة العميل/المورد/الصندوق يمرر AccountId = 1 مؤقتاً حتى يحين موعد موجة التنظيف الشاملة.

4. حل مشكلة تضارب التعدادات (MovementType vs InventoryTransactionType)
عمود InventoryTransactions.MovementType في قاعدة البيانات من نوع tinyint، مما يعني أن SQL Server يقبل أي رقم من 0 إلى 255 دون أي تعديل على الـ Schema.   
database-schema.md

الحل النظيف في الكود (بدون لمس القاعدة):

اجعل InventoryTransactionType هو التعداد المعتمد (أو أضف القيم الناقصة إلى MovementType لتتطابق معه) بحيث يحمل:

Purchase = 1   
database-schema.md

PurchaseReturn = 2   
database-schema.md

Sale = 3   
database-schema.md

SaleReturn = 4   
database-schema.md

TransferOut = 5   
database-schema.md

TransferIn = 6   
database-schema.md

Adjustment = 8 (أو اتركه 7 كما هو في MovementType)   
database-schema.md

OpeningBalance = 10   
database-schema.md

عند حفظ الرصيد الافتتاحي في InventoryTransactions، مرر القيمة (byte)InventoryTransactionType.OpeningBalance (أي الرقم 10) إلى عمود MovementType.   
database-schema.md

في شاشات التقارير أو استعلامات عرض الحركات، اقرأ MovementType باستخدام نفس التعداد الموحد فيظهر للمستخدم بوضوح "رصيد افتتاحي" بدلاً من أن يختلط مع "تسوية جردية".

الخطوة العملية القادمة لك:
ابدأ بتطبيق نقطتي التزامن (Transaction) وتحويل الوحدات (Factor) في كود OpeningStockService أولاً، ثم اختبر إدخال رصيد افتتاحي لصنفين (أحدهما بوحدة أساسية والآخر بوحدة كبرى كرتون) وافحص النتائج في SQL Server للتأكد من دقة الأرقام قبل الانتقال للعملاء والمبيعات.

انا اريد تقسيم كل مشكلة واعطيها لوكيل ومفصل لكي يركز كل وكيل على مهمه واحد فقط وينهيها من دون تشتت ولانقصان وتقييم حجم كل مشكلة وكم من الجهد الذي سوف يبذلة في كل منهم

إليك التقسيم الهندسي الدقيق للمشكلات الأربع إلى 4 مهام مستقلة تماماً (Isolated Tasks)، بحيث يُسند كل ملف/أمر إلى Subagent واحد فقط يعمل في نطاق مغلق (In-Scope) دون تشتت أو تداخل مع بقية الملفات، مع تقييم الحجم والجهد ونموذج الذكاء الاصطناعي الأنسب لكل مهمة.

نظرة عامة على تقييم الحجم والجهد والترتيب المقترح
#	المهمة	حجم التعديل	مستوى التعقيد	الوقت/الجهد المتوقع للوكيل	الترتيب
Task 1	توحيد تعداد حركات المخزون (MovementType)	صغير جداً (Micro)	منخفض	2 – 3 دقائق (بسيط جداً)	1 (أولاً)
Task 2	ضبط تحويل الوحدات والتكلفة + التزامن المزدوج (Opening Stock)	متوسط (Medium)	متوسط إلى عالٍ (حسابات مالية ومخزنية)	7 – 10 دقائق (يحتاج دقة عالية)	2 (ثانياً)
Task 3	إزالة الوحدة المحاسبية وبقايا AccountId من الكود	كبير (Large)	متوسط (متعدد الملفات والطبقات)	12 – 15 دقيقة (يتطلب حذراً في الحذف)	3 (ثالثاً)
Task 4	ترحيل قاعدة البيانات (Migration) للتحقق النهائي من الـ Schema	يدوي بواسطتك	منخفض	2 دقيقة (تنفذه أنت بنفسك كما هو معتمد)	4 (أخيراً)
ملاحظة استراتيجية: دمجنا مشكلتي التزامن المزدوج (Transaction) وتحويل الوحدات (Factor) في مهمة واحدة (Task 2) لأنهما يقعان داخل نفس الدالة ونفس الملف (OpeningStockService)، وفصلهما على وكيلين سيسبب تضارباً (Merge Conflict) في نفس السطور.

بطاقات المهام الجاهزة للتمرير إلى الـ Subagents (Task Briefs)
يمكنك نسخ كل بطاقة وتمريرها للوكيل المخصص لها مباشرة:

البطاقة الأولى: TASK-01 — توحيد تعداد حركات المخزون (MovementType)
الوكيل المقترح: implement-agent (نموذج سريع مثل Flash).

تقييم الجهد: 10% (تعديل ملف واحد أو ملفين واستبدال القيم المستهلكة).

Markdown
# TASK BRIEF: TASK-01 — توحيد تعداد MovementType لحركات المخزون

## 1. الهدف المحدد
توحيد قيم التعداد `MovementType` في طبقة النماذج (`Models`) ليشمل كافة أنواع الحركات الموجودة في `InventoryTransactionType` (وعلى رأسها `OpeningBalance = 10`) دون تغيير نوع العمود `tinyint` في قاعدة البيانات.

## 2. النطاق المسموح به (In Scope)
- ملف التعدادات `MovementType` و `InventoryTransactionType` داخل `SalesSystem.Models`.
- أي استعلام أو خدمة في `SalesSystem.Business` تقرأ أو تكتب `InventoryTransactions.MovementType`.

## 3. النطاق الممنوع (Out of Scope)
- ممنوع تعديل ملفات `Configurations/` أو إنشاء أي `Migration` أو تعديل `database-schema.md`.
- ممنوع لمس شاشات المبيعات أو المشتريات.

## 4. التفاصيل المطلوبة
1. تأكد أن `MovementType` يحتوي على القيم المطابقة لـ `InventoryTransactionType`[cite: 20]:
   - `Purchase = 1`, `PurchaseReturn = 2`, `Sale = 3`, `SaleReturn = 4`, `TransferOut = 5`, `TransferIn = 6`, `Count = 7`, `Adjustment = 8`, `Damage = 9`, `OpeningBalance = 10`[cite: 20].
2. تأكد أن خدمة الرصيد الافتتاحي تمرر `(byte)MovementType.OpeningBalance` (القيمة 10) عند إنشاء سجل في `InventoryTransactions`[cite: 20].

## 5. معيار الاكتمال (Definition of Done)
- نجاح البناء (`dotnet build`) بـ **0 أخطاء**.
- عدم وجود أي رقم سحري (Magic Number) لحركة الرصيد الافتتاحي في الكود.
البطاقة الثانية: TASK-02 — ضبط تحويل الوحدات والتزامن في الرصيد الافتتاحي (Opening Stock)
الوكيل المقترح: backend-architect أو implement-agent (نموذج عالي الدقة).

تقييم الجهد: 35% (يتطلب دقة رياضية لمنع أخطاء الكسور والتكلفة وضمان سلامة المعاملة).

Markdown
# TASK BRIEF: TASK-02 — ضبط معادلات تحويل الوحدات والتزامن المزدوج في Opening Stock

## 1. الهدف المحدد
ضمان حفظ الرصيد الافتتاحي داخل معاملة قاعدة بيانات واحدة (`Transaction`) مع تحويل كافة الكميات والتكاليف إلى الوحدة الأساسية (`IsBaseUnit = true`) قبل تخزينها في `InventoryBatches` و `WarehouseStocks`[cite: 20].

## 2. النطاق المسموح به (In Scope)
- خدمة حفظ الرصيد الافتتاحي في `SalesSystem.Business` (مثل `OpeningStockService` / `InventoryService`) وواجهتها `Interface`.
- استعلامات المستودع (`Repository` / `DbContext`) الخاصة بـ `InventoryTransactions`, `InventoryTransactionLines`, `InventoryBatches`, `WarehouseStocks`[cite: 20].

## 3. النطاق الممنوع (Out of Scope)
- ممنوع تعديل أي جدول أو عمود في قاعدة البيانات (`Schema Freeze`).
- ممنوع تعديل واجهة المستخدم (`frmOpeningStock`) إلا إذا كان هناك نقص في تمرير `ProductUnitId` أو `ExpiryDate`.
- ممنوع لمس جداول أو خدمات المحاسبة.

## 4. القواعد الحسابية والتنفيذية الإلزامية
1. **المعاملة الذرية (Atomic Transaction):** تغليف الحفظ بالكامل داخل `BeginTransactionAsync()`؛ أي خطأ في أي جدول يلغي العملية بالكامل (`Rollback`).
2. **توثيق السند الأصلي (`InventoryTransactionLines`):** تُحفظ `ProductUnitId` والكمية والتكلفة كما أدخلها المستخدم تماماً[cite: 20].
3. **التحويل للوحدة الأساسية (`ProductUnits.Factor`):**[cite: 20]
   - `decimal baseQuantity = inputQuantity * productUnit.Factor;`[cite: 20]
   - `decimal baseUnitCost = Math.Round(inputUnitCost / productUnit.Factor, 2, MidpointRounding.AwayFromZero);`[cite: 20]
4. **تغذية الدفعة (`InventoryBatches`):** إنشاء سجل جديد بـ `QuantityReceived = baseQuantity`, `QuantityRemaining = baseQuantity`, `UnitCost = baseUnitCost`, `IsClosed = false`[cite: 20].
5. **تحديث الرصيد الإجمالي (`WarehouseStocks`):** البحث عن `(WarehouseId, ProductId)`[cite: 20]؛ إن وُجد يُزاد `Quantity += baseQuantity`، وإن لم يوجد يُنشأ سجل جديد بـ `Quantity = baseQuantity`[cite: 20].
6. **توليد الرقم التسلسلي:** سحب الرقم من `DocumentSequences` وتحديث `NextNumber` داخل نفس المعاملة[cite: 20].

## 5. معيار الاكتمال (Definition of Done)
- نجاح البناء (`dotnet build`) بـ **0 أخطاء**.
- التحقق من أن جميع العمليات الأربع (الرأس، السطور، الدفعات، رصيد المخزن) تتم في `SaveChanges` واحد داخل `Transaction`.
البطاقة الثالثة: TASK-03 — تنظيف الكود من الوحدة المحاسبية وبقايا AccountId
الوكيل المقترح: implement-agent (بعد التخطيط أو المراجعة).

تقييم الجهد: 55% (أكبر مهمة من حيث عدد الملفات، وتتطلب البحث الشامل عن المراجع المكسورة).

Markdown
# TASK BRIEF: TASK-03 — إزالة الوحدة المحاسبية وأعمدة AccountId من الكود (V3 Cleanup)

## 1. الهدف المحدد
تنفيذ خطة §8.1 من `docs/database-schema.md` بإزالة الكيانات المحاسبية الستة وخدمات وشاشات المحاسبة، وفك ارتباط `Customers`, `Suppliers`, `CashBoxes`, `Expenses` بجدول `Accounts` في الكود والـ EF Configurations[cite: 20].

## 2. النطاق المسموح به (In Scope)
- حذف الكيانات والتعدادات في `SalesSystem.Models/Accounting/` (`Accounts`, `JournalEntries`, `JournalEntryLines`, `ReceiptVouchers`, `PaymentVouchers`, `SystemAccountMappings` + `AccountNature`, `JournalEntryType`)[cite: 20].
- حذف `AccountId` من كيانات وملفات Configuration لكل من: `Customers`, `Suppliers`, `CashBoxes`، وحذف `ExpenseAccountId` من `Expenses`[cite: 20].
- حذف خدمات المحاسبة في `SalesSystem.Business` (`AccountingIntegrationService`, `JournalEntryService`, `JournalEntryNumberGenerator`, `SystemAccountService`, `AccountService`, `AccountCodeGeneratorService`, `AccountLinkService`) وواجهاتها وملفات الـ Mock الخاصة بها[cite: 20].
- حذف `AccountingSeeder.cs` من `DataAccess/Seeders/` وإزالة استدعائه[cite: 20].
- حذف شاشات المحاسبة (`frmAccounts`, `frmAccountsTree`, `frmJournalEntries`) وإزالة أزرارها من القائمة الرئيسية وتسجيلاتها من `Program.cs` (DI)[cite: 20].
- إزالة أي استدعاء لإنشاء قيود محاسبية أو ربط حسابات من خدمات العملاء والموردين والمبيعات والمشتريات والصندوق والمصروفات[cite: 20].

## 3. النطاق الممنوع (Out of Scope)
- **ممنوع منعاً باتاً** تنفيذ أو إنشاء أي `EF Migration` أو تشغيل أوامر `DROP` على قاعدة البيانات (المالك ينفذ الـ Migration بنفسه)[cite: 20].
- ممنوع حذف كياني `CashBoxes` و `Expenses` نفسيهما (هما تشغيليان ويبقيان في V1)[cite: 20].

## 4. معيار الاكتمال (Definition of Done)
- نجاح البناء (`dotnet build`) للحل بالكامل (`Solution`) بـ **0 أخطاء**.
- عدم وجود أي إشارة متبقية لـ `Accounts` أو `JournalEntries` أو `AccountId` في أي طبقة من طبقات المشروع[cite: 20].
الخطوة الرابعة (تنفذها أنت يدوياً بعد انتهاء الوكيل من TASK-03)
بما أن قاعدة العمل لديك تنص على أن الترحيلات (Migrations) بيدك وحدك:

خذ نسخة احتياطية من قاعدة البيانات (BACKUP DATABASE ... WITH COPY_ONLY)[cite: 20].

نفّذ أمر إنشاء الترحيل من طرفك:

PowerShell
dotnet ef migrations add RemoveAccountingModule -p SalesSystem.DataAccess -s SalesSystem.Desktop
راجع ملف الـ Migration الناتج للتأكد أنه يحتوي فقط على حذف الأعمدة الأربعة (AccountId ×3 و ExpenseAccountId ×1) وحذف الجداول الستة[cite: 20]، ثم نفذ Update-Database.

نصيحة للتنفيذ الآن:
ابدأ بتسليم TASK-01 و TASK-02 أولاً، وبمجرد انتهائهما اختبر شاشة الرصيد الافتتاحي (frmOpeningStock) فوراً وتأكد من صحة أرقام InventoryBatches و WarehouseStocks في SQL Server، ثم أطلق وكيل TASK-03 لتنظيف المحاسبة قبل الانتقال لاختبار العملاء والمبيعات.

تمام انا عندي أستفسار عن طريقة حساب كل وحدة عندما يتم حفظ البينات يتم تحويلها إلى الوحدة الاساسية ولاكن العكس كيف سوف يكون لعرض كم كيمة حالية بكل وحدة ومن اين سوف يأخذ البيانات وانا توهة بسبب كثر الجدول لتخزين البينات وتحديثها ما عمل كل واحد منها اشرحلي لكي اعرف اراجع الكود

سؤالك في الصميم يا زكريا، وفهمك لهذه الخريطة الذهنية سيجعلك تراجع كود الـ Agents بعين خبير وتكتشف أي خطأ فوراً.

دعنا نفكك الغموض إلى جزأين بسيطين وواضحين جداً: دور كل جدول في المخزون، ثم كيف نحول من الوحدة الأساسية إلى أي وحدة أخرى عند العرض.

أولاً: خريطة جداول المخزون (ما عمل كل جدول ولماذا هو موجود؟)
تخيل أن لديك مستودعاً حقيقياً في السوق؛ هذه الجداول الأربعة تمثل بالضبط ما يحدث على أرض الواقع:

WarehouseStocks (لوحة العداد السريعة — الرصيد الإجمالي الحي):

وظيفته: يعطيك الإجابة الفورية في جزء من الثانية: "كم إجمالي حبات هذا الصنف الموجودة في المخزن رقم 1 الآن؟".

ماذا يخزن؟ صفاً واحداً فقط لكل صنف في كل مخزن (ProductId + WarehouseId + Quantity) بالوحدة الأساسية.

لماذا نحتاجه؟ لكي لا نضطر في كل مرة نبحث فيها عن منتج في شاشة الكاشير أن نجمع آلاف الفواتير والدفعات؛ نقرأ الرقم الجاهز من هنا مباشرة.

InventoryBatches (رفوف البضاعة الفعلية — الدفعات والتكلفة والصلاحية):

وظيفته: هو "الواقع الفعلي" للبضاعة داخل الرفوف. لأن الصنف الواحد قد تشتريه اليوم بسعر 10 ريال وينتهي في شهر 5، وتشتريه غداً بسعر 12 ريال وينتهي في شهر 9.

ماذا يخزن؟ كل كمية تدخل المخزن (سواء برصيد افتتاحي أو فاتورة شراء) تُنشئ سطراً جديداً (دفعة) يحتوي على: الكمية المستلمة (QuantityReceived)، الكمية المتبقية منها حالياً (QuantityRemaining)، سعر تكلفتها الحقيقي (UnitCost)، وتاريخ انتهائها (ExpiryDate).

ملاحظة ذهبية للمراجعة: يجب دائماً أن يكون مجموع QuantityRemaining للدفعات المفتوحة في هذا الجدول يساوي تماماً Quantity في جدول WarehouseStocks لنفس الصنف ونفس المخزن! إذا اختلفا، فهناك خطأ في الكود.

InventoryTransactions و InventoryTransactionLines (دفتر السجل التاريخي / كشف الحساب):

وظيفتهما: أرشيف تاريخي لكل حركة دخول أو خروج تمت في المخزن (لماذا زاد المخزن؟ ومن أين؟).

ماذا يخزنان؟

الرأس (InventoryTransactions): رقم الحركة، نوعها (رصيد افتتاحي، شراء، بيع، تلف...)، والمخزن.

السطور (InventoryTransactionLines): تسجل الحركة بالوحدة التي أدخلها المستخدم فعلاً (مثلاً: أدخل 2 كرتون) لتكون مرجعاً تاريخياً لما حدث بالضبط.

قاعدة مهمة: هذان الجدولان للقراءة والتوثيق فقط بعد الحفظ؛ نظام البيع لا يحسب الرصيد المتاح منهما، بل يأخذه من WarehouseStocks و InventoryBatches.

ثانياً: كيف يحسب النظام الكمية الحالية ويعرضها بكل وحدة؟ (العكس)
القاعدة الذهبية: قاعدة البيانات تخزن وتحدث الرصيد بالوحدة الأساسية فقط (Base Unit)، أما التحويل للوحدات الكبرى (باكت، كرتون) فيتم حسابه لحظياً في الكود (C#) عند العرض فقط.

لنفترض أن لدينا صنف "عصير" وحداته في جدول ProductUnits كالتالي:

حبة (IsBaseUnit = true، Factor = 1)

باكت (IsBaseUnit = false، Factor = 6)

كرتون (IsBaseUnit = false، Factor = 24)

والآن لنفترض أن المخزن يحتوي على 55 حبة (مأخوذة من WarehouseStocks.Quantity). كيف نعرضها للمستخدم؟ هناك طريقتان في الأنظمة التجارية حسب الشاشة:

الطريقة الأولى: العرض المكافئ لكل وحدة على حدة (في شاشات الاستعلام / اختيار الوحدة)
إذا أردت أن تعرض للمستخدم كم يعادل رصيده بكل وحدة، تقسم الرصيد الأساسي على معامل التحويل (Factor):

الكمية بالوحدة المطلوبة
=
الرصيد الأساسي (WarehouseStocks.Quantity)
معامل التحويل (ProductUnits.Factor)
الكمية بالوحدة المطلوبة= 
معامل التحويل (ProductUnits.Factor)
الرصيد الأساسي (WarehouseStocks.Quantity)
​
 
بالحبة: 
55
÷
1
=
55
55÷1=55
 حبة.

بالباكت: 
55
÷
6
=
9.166
55÷6=9.166
 باكت.

بالكرتون: 
55
÷
24
=
2.291
55÷24=2.291
 كرتون.

الطريقة الثانية: التفكيك الهرمي للعرض البشري (في شاشات الجرد والتقارير)
وهي الأجمل والأوضح للتاجر (تُقرأ من الوحدة الأكبر للأصغر باستخدام باقي القسمة %):

نقسم 55 على أكبر معامل (24 للكرتون) = 2 كرتون، ويتبقى 7 حبات (
55
(
m
o
d
24
)
=
7
55(mod24)=7
).

نقسم المتبقي 7 على المعامل الأصغر (6 للباكت) = 1 باكت، ويتبقى 1 حبة (
7
(
m
o
d
6
)
=
1
7(mod6)=1
).

النتيجة المعروضة للمستخدم: 2 كرتون و 1 باكت و 1 حبة.

ثالثاً: خلاصة سريعة لمراجعة الكود (Checklist)
عندما تفتح كود الـ Agent وتراجعه في أي شاشة (إدخال أو بيع أو عرض)، طبق هذه القواعد الثلاث لتكشف أي خطأ فوراً:

عند الإدخال (شراء / رصيد افتتاحي):

هل ضرب الكود الكمية المدخلة في Factor قبل إضافتها إلى WarehouseStocks و InventoryBatches؟

هل قسم سعر التكلفة المدخل على Factor قبل تخزينه في InventoryBatches.UnitCost؟

عند الخصم (البيع):

هل ضرب الكود الكمية المباعة في Factor؟

هل خصم هذه الكمية الأساسية من WarehouseStocks.Quantity وأيضاً خصمها من InventoryBatches.QuantityRemaining (بدءاً من الدفعة الأقدم/الأقرب انتهاءً)؟

عند العرض (قراءة الرصيد):

هل يقرأ الكود الرصيد من WarehouseStocks.Quantity (وليس من InventoryTransactionLines)، ثم يقسمه على Factor الخاص بالوحدة المختارة في الشاشة؟

إذا التزم الكود بهذه النقاط الثلاث، فنظام المخزون لديك سيعمل بدقة 100% دون أي تضارب!

انا اعجبتني: الطريقة الثانية: التفكيك الهرمي للعرض البشري (في شاشات الجرد والتقارير)

وهي الأجمل والأوضح للتاجر (تُقرأ من الوحدة الأكبر للأصغر باستخدام باقي القسمة %):

نقسم 55 على أكبر معامل (24 للكرتون) = 2 كرتون، ويتبقى 7 حبات ($55 \pmod{24} = 7$).
نقسم المتبقي 7 على المعامل الأصغر (6 للباكت) = 1 باكت، ويتبقى 1 حبة ($7 \pmod{6} = 1$).
النتيجة المعروضة للمستخدم: 2 كرتون و 1 باكت و 1 حبة.
لانها اكثر واقعية وسعرض الكميات بدقة ولايوجد كسور فيها ماريك --- وعني سؤل اخر كيف سوف يتم الخصم من الكمية الحالية وتحديث الجدول وماهي الجدول التي سوف يتم تحديثها وهل هناك ترتيب معين

اختيارك للتفكيك الهرمي للعرض البشري في شاشات الجرد والتقارير ممتاز وعملي جداً؛ لأنه يتحدث بلغة التاجر الفعلية في المستودع (2 كرتون و1 باكت و1 حبة) بعيداً عن الكسور العشرية المربكة مثل 2.291 كرتون، مع التنبيه فقط إلى أنه في حالة البيع بالكسر الفعلي (مثل بيع 0.5 كيلو في الميزان)، ستظهر الكسور في الوحدة الأساسية نفسها كجزء من التفكيك (مثلاً: 2 كرتون و 1.5 كيلو)، وهو أمر طبيعي ودقيق تماماً.

كيف يتم الخصم من الكمية الحالية؟ وما هي الجداول والترتيب الصحيح؟
عند حدوث عملية خصم من المخزون (مثل حفظ فاتورة مبيعات SalesInvoice أو مرتجع مشتريات أو إتلاف)، يجب أن تتم العملية داخل معاملة قاعدة بيانات واحدة (Transaction)، وبترتيب صارم يضمن عدم تضارب البيانات وحساب التكلفة الحقيقية بدقة:

الخطوة 0: التحويل والتحقق المسبق (قبل لمس أي جدول)
التحويل للوحدة الأساسية: نحول الكمية المباعة إلى الوحدة الأساسية:

RequiredBaseQty
=
InputQty
×
ProductUnit.Factor
RequiredBaseQty=InputQty×ProductUnit.Factor
فحص الرصيد الإجمالي (WarehouseStocks): نقرأ سجل الصنف في المخزن المطلوب. إذا كان غير موجود أو كان Quantity < RequiredBaseQty، نوقف العملية فوراً ونُظهر رسالة للمستخدم بأن الرصيد غير كافٍ.

الترتيب الإلزامي لتحديث الجداول الـ 4 أثناء الخصم:
1. أولاً: استهلاك الدفعات (InventoryBatches) — لمعرفة التكلفة الحقيقية
نبدأ بهذا الجدول أولاً لأننا نحتاج معرفة تكلفة البضاعة المباعة (UnitCost) لتسجيلها في سطر الفاتورة وحساب الربح:

نجلب الدفعات المفتوحة للصنف في هذا المخزن (IsClosed == false && QuantityRemaining > 0).

الترتيب:

إذا كان Product.TrackExpiry == true (تتبع صلاحية): نرتب تصاعدياً حسب ExpiryDate (الأقرب انتهاءً أولاً — FEFO)، ثم Id.   
database-schema.md

إذا كان TrackExpiry == false: نرتب تصاعدياً حسب Id أو CreatedAt (الأقدم دخولاً أولاً — FIFO).   
database-schema.md

حلقة الخصم (Allocation Loop): نمر على الدفعات بالترتيب ونخصم من QuantityRemaining حتى نغطي RequiredBaseQty:

إذا أصبحت QuantityRemaining == 0 في دفعة، نغلقها فوراً (IsClosed = true).

نحسب متوسط التكلفة الفعلي للكمية المسحوبة (في حال سحبنا من دفعتين بتكلفتين مختلفتين):

ActualBaseUnitCost
=
∑
(
QtyTakenFromBatch
×
Batch.UnitCost
)
RequiredBaseQty
ActualBaseUnitCost= 
RequiredBaseQty
∑(QtyTakenFromBatch×Batch.UnitCost)
​
 
2. ثانياً: تحديث الرصيد الإجمالي الحي (WarehouseStocks)
نطرح الكمية الأساسية المطلوبة من الرصيد الإجمالي مباشرة:

WarehouseStock.Quantity
−
=
RequiredBaseQty
WarehouseStock.Quantity−=RequiredBaseQty
(هذا يضمن بقاء مجموع InventoryBatches.QuantityRemaining مساوياً دائماً لـ WarehouseStocks.Quantity).

3. ثالثاً: توثيق الحركة التاريخية (InventoryTransactions + InventoryTransactionLines)
ننشئ سجلاً في دفتر حركات المخزون لتوثيق سبب خروج البضاعة:

InventoryTransactions (الرأس):

MovementType = 3 (Sale).   
database-schema.md

ReferenceType = نوع المستند (فاتورة مبيعات)، و ReferenceId = رقم Id الفاتورة.   
database-schema.md

InventoryTransactionLines (السطور):

نسجل ProductUnitId والكمية بالوحدة التي باعها الكاشير، مع ExpiryDate و UnitCost الخاصة بالدفعة (أو الدفعات) التي سُحب منها. وربط السطر بالدفعات التي سُحب منها يُسجَّل **بأرقام صحيحة** في جدول الربط `InventoryTransactionLineBatches` (`InventoryBatchId` + `Quantity`) — لا `BatchNo` نصي (`TASK-077`).   
database-schema.md

4. رابعاً: تحديث سطر الفاتورة (SalesInvoiceLines)
نحدّث عمود UnitCost في SalesInvoiceLines بتكلفة الوحدة المباعة المحسوبة من الدفعات (
ActualBaseUnitCost
×
Factor
ActualBaseUnitCost×Factor
).   
database-schema.md

نحسب صافي ربح السطر بدقة مطلقة:

ProfitAmount
=
LineTotal
−
(
Quantity
×
UnitCost
)
ProfitAmount=LineTotal−(Quantity×UnitCost)
ملخص سريع للمراجعة (الترتيب الذهبي):
اقرأ وتحقق من WarehouseStocks (هل الكمية تكفي؟).

اسحب واحسب التكلفة من InventoryBatches (FIFO / FEFO) وأغلق الدفعات المنتهية (IsClosed = true).

اخصم الرصيد من WarehouseStocks.

وثّق السند في InventoryTransactions و InventoryTransactionLines + حدّث التكلفة والربح في SalesInvoiceLines.

بهذا الترتيب لن تضيع منك حبة واحدة، وستكون أرباحك وتكاليفك مطابقة للواقع بنسبة 100%.

واين هذا الجول من كل هذا كيف هو وضعة InventoryAdjustments

جدول InventoryAdjustments (ومعه تفاصيله InventoryAdjustmentLines) هو "المستند الإداري للتسويات المخزنية"، ويختلف تماماً في دوره عن الجداول الأربعة السابقة التي شرحناها.   
database-schema.md

لفهم مكانه بدقة في الصورة الكاملة للنظام، تخيل الفرق بين المستند الإداري (Document) وبين حركة المخزن الفعلية (Inventory Engine):

أولاً: ما هو دور InventoryAdjustments في النظام؟
بينما تزيد المشتريات المخزن وتنقصه المبيعات، هناك حالات خاصة لا يوجد فيها "فاتورة بيع" ولا "فاتورة شراء"، لكن كمية البضاعة في المستودع تتغير لأسباب داخلية مثل:

الرصيد الافتتاحي (Opening = 1): أول مرة تدخل فيها بضاعتك الحالية إلى النظام عند التأسيس.   
database-schema.md

زيادة مخزنية (Increase = 2): وجدت بضاعة زائدة أثناء الجرد أو استلمت عينات مجانية.   
database-schema.md

عجز مخزني (Shortage = 3): اكتشفت نقصاً في الرفوف أثناء الجرد.   
database-schema.md

تالف / هالك (Damage = 4): كرتون انكسر أو بضاعة انتهت صلاحيتها وأُتلفت.   
database-schema.md

في كل هذه الحالات الأربع، لا نذهب لتعديل WarehouseStocks أو InventoryBatches مباشرةً بشكل عشوائي، بل ننشئ مستند تسوية في InventoryAdjustments يمر بدورة حياة المستندات (DocumentEntity: مسودة Draft = 1 
←
←
 مرحّل Posted = 2 
←
←
 ملغى Cancelled = 3).   
database-schema.md

ثانياً: كيف يتفاعل InventoryAdjustments مع الجداول الأربعة الأخرى؟
InventoryAdjustments هو السبب (المستند المصدر)، تماماً مثل SalesInvoices و PurchaseInvoices!
عندما يقوم المستخدم بإنشاء سند تسوية واعتماده (ترحيله Status = Posted)، يقوم النظام في الخلفية بتشغيل نفس محرك المخزون الذي شرحناه سابقاً:   
database-schema.md

يُحفظ المستند الإداري أولاً:

الرأس في InventoryAdjustments (رقم التسوية AdjustmentNo، نوعها AdjustmentType، السبب Reason، المخزن WarehouseId، والحالة Status = Posted).   
database-schema.md

السطور في InventoryAdjustmentLines (الصنف ووحدته، الكمية المتوقعة في النظام ExpectedQuantity، الكمية الفعلية المدخلة ActualQuantity، وتكلفة الوحدة UnitCost).   
database-schema.md

ثم يُحدّث محرك المخزون الجداول الأربعة تلقائياً (حسب نوع التسوية):

إذا كانت زيادة أو رصيد افتتاحي (ActualQuantity > ExpectedQuantity):

يُنشئ دفعة جديدة في InventoryBatches.   
database-schema.md

يزيد الرصيد في WarehouseStocks.   
database-schema.md

يسجل حركة دخول في InventoryTransactions و InventoryTransactionLines مع الإشارة إلى المستند المصدر (ReferenceType = Adjustment, ReferenceId = InventoryAdjustment.Id).   
database-schema.md

إذا كانت عجزاً أو تلفاً (ActualQuantity < ExpectedQuantity):

يخصم الفرق من الدفعات في InventoryBatches (FIFO/FEFO).   
database-schema.md

ينقص الرصيد في WarehouseStocks.   
database-schema.md

يسجل حركة خروج في InventoryTransactions و InventoryTransactionLines بنفس المرجع.   
database-schema.md

ثالثاً: الخريطة الكاملة لمعمارية المخزون لديك (حتى لا تتوه أبداً)
يمكنك تقسيم كل جداول المخزون الستة في نظامك إلى طبقتين واضحتين جداً:

الطبقة	الجداول	الوظيفة
1. طبقة المستندات (السبب)	PurchaseInvoices (شراء)	

SalesInvoices (بيع)


SalesReturns / PurchaseReturns (مرتجعات)


InventoryAdjustments + Lines (رصيد افتتاحي / جرد / تلف) | مستندات رسمية يراها المستخدم، لها رقم، وحالة (Draft / Posted / Cancelled)، ويمكن طباعتها ومراجعتها. |
| 2. طبقة محرك المخزون (الأثر الفعلي) | WarehouseStocks (الرصيد الإجمالي الحي)   
database-schema.md
+ 2


InventoryBatches (الدفعات والتكلفة والصلاحية)   
database-schema.md


InventoryTransactions + Lines (سجل الحركات الموحد لكل النظام) | جداول داخلية يحدّثها النظام أوتوماتيكياً عند ترحيل أي مستند من الطبقة الأولى. لا يُسمح لأي شاشة بالكتابة فيها مباشرة دون مستند! |   
database-schema.md

تنبيه ذهبي لمراجعة شاشة الرصيد الافتتاحي (frmOpeningStock) الآن:
بما أنك ستختبر شاشة الرصيد الافتتاحي الآن، انظر إلى حقل AdjustmentType في جدول InventoryAdjustments (§5 من ملفك):
ستجد أن أول قيمة فيه هي Opening = 1!   
database-schema.md

ما معنى هذا؟
معناه أن شاشة الرصيد الافتتاحي (frmOpeningStock) في تصميمك تقوم بإنشاء مستند في InventoryAdjustments نوعه AdjustmentType = Opening (1)، وعند حفظه/ترحيله يقوم بتغذية InventoryBatches و WarehouseStocks و InventoryTransactions (بنوع OpeningBalance = 10)!   
database-schema.md
+ 1

نقطة مهمة لمراجعة الكود (TASK-02):
تأكد أن كود OpeningStockService يحفظ مستند الرصيد الافتتاحي في InventoryAdjustments و InventoryAdjustmentLines أولاً (حتى يكون لديك مستند رصيد افتتاحي رسمي قابل للطباعة والمراجعة لاحقاً)، ثم يمرر البيانات لتحديث InventoryBatches و WarehouseStocks و InventoryTransactions داخل نفس الـ Transaction.   
database-schema.md

هل تود أن نحدّث بطاقة TASK-02 لتشمل التأكد من حفظ المستند في InventoryAdjustments و InventoryAdjustmentLines أيضاً، أم نراجع كود OpeningStockService الحالي لديك لنرى كيف هو مبني الآن؟

نعم

إليك النسخة المحدّثة والنهائية لبطاقة TASK-02 بعد دمج دور مستند InventoryAdjustments و InventoryAdjustmentLines بشكل رسمي، بحيث تكون جاهزة تماماً لتسليمها للـ Subagent ليطبق الدورة المخزنية الكاملة في عملية الرصيد الافتتاحي:

Markdown
# TASK BRIEF: TASK-02 — ضبط معادلات تحويل الوحدات والتزامن الكامل في Opening Stock

## 1. الهدف المحدد
ضمان حفظ مستند الرصيد الافتتاحي في `InventoryAdjustments` و `InventoryAdjustmentLines` وتغذية جداول محرك المخزون (`InventoryBatches`, `WarehouseStocks`, `InventoryTransactions`, `InventoryTransactionLines`) داخل معاملة قاعدة بيانات واحدة (`Transaction`)، مع تحويل كافة الكميات والتكاليف إلى الوحدة الأساسية (`IsBaseUnit = true`).

## 2. النطاق المسموح به (In Scope)
- خدمة حفظ الرصيد الافتتاحي في `SalesSystem.Business` (مثل `OpeningStockService` / `InventoryService`) وواجهتها `Interface`.
- استعلامات المستودع (`Repository` / `DbContext`) الخاصة بـ `InventoryAdjustments`, `InventoryAdjustmentLines`, `InventoryBatches`, `WarehouseStocks`, `InventoryTransactions`, `InventoryTransactionLines`, `DocumentSequences`.

## 3. النطاق الممنوع (Out of Scope)
- **ممنوع منعاً باتاً** تعديل أي جدول أو عمود في قاعدة البيانات (`Schema Freeze`).
- ممنوع تعديل واجهة المستخدم (`frmOpeningStock`) إلا إذا كان هناك نقص في تمرير `ProductUnitId` أو `ExpiryDate`.
- ممنوع لمس جداول أو خدمات المحاسبة.

## 4. القواعد الحسابية والتنفيذية الإلزامية (داخل Transaction واحد)
تُغلف العملية بالكامل داخل `BeginTransactionAsync()`؛ أي خطأ في أي جدول يلغي العملية بالكامل (`Rollback`):

1. **توليد الأرقام التسلسلية (`DocumentSequences`):**
   - سحب الرقم التسلسلي لمستند التسوية (`AdjustmentNo`) ورقم الحركة (`TransactionNo`) وتحديث `NextNumber` داخل نفس المعاملة.
2. **حفظ المستند الإداري (طبقة السبب):**
   - إنشاء سجل في `InventoryAdjustments` بـ: `AdjustmentType = 1` (`Opening`), `Status = 2` (`Posted`), `PostedAt = DateTime.Now`, مع تمرير `CreatedByUserName` من جلسة المستخدم.
   - إنشاء سطور المستند في `InventoryAdjustmentLines` (`ExpectedQuantity = 0`, `ActualQuantity = inputQuantity`, `UnitCost = inputUnitCost` بالوحدة المختارة).
3. **التحويل للوحدة الأساسية (`ProductUnits.Factor`):**
   - `decimal baseQuantity = inputQuantity * productUnit.Factor;`
   - `decimal baseUnitCost = Math.Round(inputUnitCost / productUnit.Factor, 2, MidpointRounding.AwayFromZero);`
4. **تغذية محرك المخزون (طبقة الأثر الفعلي):**
   - **الدفعات (`InventoryBatches`):** إنشاء سجل جديد بـ `QuantityReceived = baseQuantity`, `QuantityRemaining = baseQuantity`, `UnitCost = baseUnitCost`, `ExpiryDate`, `IsClosed = false`.
   - **الرصيد الإجمالي (`WarehouseStocks`):** البحث عن `(WarehouseId, ProductId)`؛ إن وُجد يُزاد `Quantity += baseQuantity`، وإن لم يوجد يُنشأ سجل جديد بـ `Quantity = baseQuantity`.
   - **سجل الحركات التاريخي (`InventoryTransactions` + `Lines`):**
     - الرأس: `MovementType = 10` (`OpeningBalance`), `ReferenceType` (تسوية مخزنية), `ReferenceId = inventoryAdjustment.Id`.
     - السطور: حفظ `ProductUnitId` والكمية والتكلفة المدخلة مع `ExpiryDate` (وربط الدفعة بـ`InventoryAdjustmentLineId` على `InventoryBatches` وبصف تخصيص في `InventoryTransactionLineBatches` — `TASK-077`).

## 5. معيار الاكتمال (Definition of Done)
- نجاح البناء (`dotnet build`) بـ **0 أخطاء**.
- التحقق من أن جميع العمليات الست تتم في `SaveChanges` داخل `Transaction` واحد، وأن `WarehouseStocks.Quantity` يطابق مجموع `InventoryBatches.QuantityRemaining` للصنف.
خطواتك العملية الآن بالترتيب:
سلّم TASK-01 للوكيل الأول (لضبط تعداد MovementType).

سلّم TASK-02 (النسخة المحدّثة أعلاه) للوكيل الثاني.

بعد انتهاء الوكيلين، افتح شاشة الرصيد الافتتاحي وجرّب إدخال رصيد لصنف بوحدة كبرى (كرتون)، ثم افحص في SQL Server الجداول الستة للتأكد من تطابق الأرقام.

إذا أردت، يمكنك لصق كود OpeningStockService هنا بعد أن ينتهي الوكيل لنراجعه معاً سطراً بسطر قبل الانتقال إلى TASK-03.

الان عندي ستفسار على الشاشات التي نحتجها

بناءً على ملف frmMain.cs المرفق ومطابقته مع قرار V3 (Pure POS & Inventory — 34 جدولاً فقط، بدون محاسبة، وبدون موظفين أو تحويلات مخزنية أو جرد معقد في V1)، لديك في القائمة الرئيسية حالياً أكثر من 65 شاشة وتقريراً، منها شاشات أصبحت "أيتام" (Orphaned Screens) ستسبب أخطاء أو تشتيتاً للعميل لأن جداولها غير موجودة في V1.

إليك التصنيف الدقيق لكل شاشات frmMain.cs إلى 3 فئات لتعرف بالضبط ما الذي ستختبره وتبقيه، وما الذي يجب إزالته أو إخفاؤه فوراً:

الفئة الأولى: الشاشات الأساسية لـ V1 (تُبقى وتُختبر — 27 شاشة)
هذه هي الشاشات التي تخدم الجداول الـ 34 المعتمدة وتشكل دورة العمل التجارية الكاملة:

المنتجات والمخازن (البيانات التأسيسية):

frmProductMaster (إدارة الأصناف) · frmCategoryMaster (الفئات) · frmUnitMaster (الوحدات) · frmImportProductsExcel (استيراد الأصناف — اختياري/مفيد).

frmWarehouseMaster (إدارة المستودعات).

حركات المخزون والدفعات (نواة المخزون في V1):

frmOpeningStock (الرصيد الافتتاحي) — محطتك الحالية.

frmListInventoryBatches (قائمة الدفعات والصلاحيات) · frmInventoryFifo (توزيع الدفعات FIFO/FEFO).

frmListInventoryTransactions (سجل حركات المخزون) · frmInventoryList (أرصدة المخزون).

frmListInventoryAdjustments (التسويات المخزنية: زيادة/عجز/تالف).

frmInventoryBarcode (طباعة الباركود).

العملاء والموردون:

frmCustomerMaster (إدارة العملاء) · frmSupplierMaster (إدارة الموردين).

المبيعات ونقطة البيع:

frmPOS (نقطة البيع السريعة) · frmAddUpdateSalesInvoice (فاتورة مبيعات تفصيلية) · frmListSales (قائمة المبيعات).

frmSalesReturn (مرتجع مبيعات) · frmListReturns (قائمة المرتجعات).

المشتريات:

frmPurchaseInvoice (فاتورة شراء) · frmListPurchases (قائمة المشتريات) · frmPurchaseReturn (مرتجع مشتريات).

الخزينة التشغيلية (بدون قيود محاسبية):

frmCashBoxMaster (الصناديق) · frmCashBoxTransactions (حركة الصندوق) · frmListExpenses (المصروفات).

frmListCustomerReceipts (سندات قبض العملاء) · frmListSupplierPayments (سندات صرف الموردين).

الإدارة والأدوات:

frmDashboard (لوحة التحكم) · frmUserMaster (المستخدمون) · frmPasswordChange · frmBackup · frmCalculator · frmChangeSystemColorsSettings · frmFormatingSetting.

الفئة الثانية: شاشات يجب إزالتها / إخفاؤها فوراً (تعارض مع V3 — 16 شاشة)
هذه الشاشات إما تعتمد على الجداول المحاسبية المحذوفة أو على ميزات مؤجلة إلى V2 أو شاشات مكررة:

شاشات المحاسبة والقيود (تُحذف مع موجة TASK-03):

frmAccounts (msbtnChartOfAccounts) — دليل الحسابات.   
frmMain.cs

frmJournalEntries (msbtnJournalEntries) — القيود اليومية.   
frmMain.cs

التقارير المحاسبية البحتة (8 تقارير) — يجب إزالتها/إخفاؤها لأنها تقرأ من Accounts و JournalEntries:

frmTrialBalanceReport (ميزان المراجعة).   
frmMain.cs

frmGeneralLedgerReport (دفتر الأستاذ العام).   
frmMain.cs

frmIncomeStatementReport (قائمة الدخل).   
frmMain.cs

frmBalanceSheetReport (الميزانية العمومية).   
frmMain.cs

frmCashFlowReport (التدفقات النقدية).   
frmMain.cs

frmWorkingCapitalReport (رأس المال العامل).   
frmMain.cs

frmVatReport (تقرير الضريبة — الضرائب مؤجلة إلى V2).   
frmMain.cs

frmAccountStatementReport (كشف حساب محاسبي — يُستبدل بتقرير رصيد العميل/المورد).   
frmMain.cs

شاشات لميزات محذوفة أو مؤجلة إلى V2:

frmEmployeeMaster (msbtnEmployees) — يجب إزالتها فوراً لأن وحدة الموظفين حُذفت نهائياً من القاعدة والكود.   
frmMain.cs

frmStocktakingNew (msbtnInventoryCounts) و frmWarehouseTransferNew (msbtnInventoryTransfer) — جداول الجرد والتحويل المخزني مؤجلة إلى V2 (يُفضل إخفاؤها Visible = false بدلاً من تركها معطّلة في قائمة العميل حتى لا تسبب تساؤلات).   
frmMain.cs

msbtnCurrencySelection — العملات محذوفة ومخفية بالفعل.   
frmMain.cs

شاشات مكررة أو غير واضحة الغرض (تحتاج مراجعة وتوحيد):

frmInventory (msbtnInventory) مقابل frmInventoryList (msbtnInventoryMovement): لديك شاشتان للمخزون! واحدة معطّلة (msbtnInventory) والأخرى مفتوحة؛ احذف الزائدة.   
frmMain.cs

frmListPayments (msbtnManagePayments): لديك بالفعل frmListCustomerReceipts و frmListSupplierPayments و frmListExpenses؛ تأكد هل هذه شاشة مكررة أم شاشة موحدة، واحذف المكرر حتى لا يتشتت الكاشير.   
frmMain.cs

الفئة الثالثة: التقارير التشغيلية المتبقية في V1 (19 تقريراً — يُنصح بدمج المتشابه منها)
التقارير التشغيلية المتبقية (المبيعات، المشتريات، المخزون، أرصدة العملاء/الموردين، ملخص الصندوق) كلها ممتازة وتعمل على جداول V1 الـ 34 بدون حاجة للمحاسبة.

نصيحة عملية لتقليل جهد الاختبار والتسليم للعميل:
بدلاً من بناء واختبار 19 شاشة تقرير منفصلة في V1، يمكنك الإبقاء على أهم 7 تقارير جوهرية فقط للإصدار الأول (تقرير المبيعات، تقرير المشتريات، تقرير أرصدة المخزون، تقرير حركة صنف، تقرير الأصناف منخفضة الرصيد/منتهية الصلاحية، كشف أرصدة العملاء والموردين، وملخص الصندوق اليومي) وإخفاء البقية مؤقتاً لتسليم النظام بسرعة وجودة عالية.

خلاصة الخطوة التالية لك:
أضف إلى TASK-03 (تنظيف المحاسبة) إزالة استدعاءات الشاشات المحاسبية الـ 10 + frmEmployeeMaster من frmMain.cs وإخفاء عناصر V2 (msbtnInventoryTransfer, msbtnInventoryCounts, msbtnInventory)، وبذلك تصبح القائمة الرئيسية نظيفة 100% ومطابقة تماماً لـ V3 (34 جدولاً) بدون أي شاشة معطلة أو مكسورة.

قم بعمل أمر تفصيلي لكل مهمة ويكون الامر مفصل لانني سوف أستخدم نموذج خفيف

إليك الأوامر التفصيلية الصارمة (Step-by-Step Execution Prompts) المصممة خصيصاً للنماذج الخفيفة (Flash / Small Models).
تمت صياغة كل أمر بحيث لا يترك للوكيل أي مجال للتخمين أو الاجتهاد، ويحدد له المسارات، أسماء الملفات، القيم الدقيقة، والخطوات المرتبة سطراً بسطر، مع إضافة مهمة رابعة (TASK-04) لتنظيف frmMain.cs بناءً على الملف الذي أرفقته للتو.

الأمر الأول (TASK-01): توحيد تعداد حركات المخزون (MovementType)
انسخ النص التالي بالكامل وأعطه للوكيل الأول:

Markdown
# أمر تنفيذ مباشر: TASK-01 — توحيد تعداد MovementType

## القواعد الصارمة (ممنوع مخالفتها)
- ممنوع تعديل أي ملف في `SalesSystem.DataAccess/Configurations/`.
- ممنوع إنشاء أي `Migration` أو تعديل `docs/database-schema.md`.
- ممنوع لمس شاشات المبيعات أو المشتريات.

## الخطوات المطلوبة بالترتيب:
1. ابحث في مشروع `SalesSystem.Models` عن ملف التعداد `MovementType` وملف التعداد `InventoryTransactionType`.
2. افتح `MovementType` وتأكد أن قيمه مطابقة تماماً للقيم التالية (لا تحذف أي قيمة قائمة، بل أضف الناقص بنفس الأرقام):
   - `Purchase = 1`
   - `PurchaseReturn = 2`
   - `Sale = 3`
   - `SaleReturn = 4`
   - `TransferOut = 5`
   - `TransferIn = 6`
   - `Count = 7`
   - `Adjustment = 8`
   - `Damage = 9`
   - `OpeningBalance = 10`
   - `InternalIssue = 11`
   - `InternalReceipt = 12`
3. ابحث في مشروع `SalesSystem.Business` و `SalesSystem.Desktop` عن أي مكان يُنشئ سجلاً في جدول `InventoryTransactions` لعملية الرصيد الافتتاحي (`OpeningStock`).
4. تأكد أن حقل `MovementType` يُسند إليه القيمة `(byte)MovementType.OpeningBalance` (أي الرقم `10`) وليس رقماً ثابتاً[cite: 17].
5. ابحث في تقارير أو شاشات عرض حركات المخزون (`frmListInventoryTransactions` أو خدماتها) وتأكد أنها تترجم القيمة `10` إلى نص عربي واضح: `"رصيد افتتاحي"`[cite: 17, 18].
6. نفذ الأمر `dotnet build` وتأكد أن النتيجة **0 أخطاء (0 Errors)**.
الأمر الثاني (TASK-02): ضبط تحويل الوحدات والتزامن الكامل في الرصيد الافتتاحي (Opening Stock)
انسخ النص التالي بالكامل وأعطه للوكيل الثاني بعد انتهاء الأول:

Markdown
# أمر تنفيذ مباشر: TASK-02 — ضبط معادلات الوحدات والتزامن في Opening Stock

## القواعد الصارمة (ممنوع مخالفتها)
- ممنوع تعديل أي كيان (`Entity`) أو ملف `Configuration` أو إنشاء `Migration` (تجميد قاعدة البيانات).
- ممنوع لمس جداول أو خدمات المحاسبة.

## الخطوات المطلوبة بالترتيب:
1. ابحث في `SalesSystem.Business` عن الخدمة المسؤولة عن حفظ الرصيد الافتتاحي (مثل `OpeningStockService` أو داخل `InventoryService`) وافتحها.
2. تأكد أن دالة الحفظ تغلف جميع عمليات قاعدة البيانات داخل معاملة واحدة:
   `using var transaction = await _context.Database.BeginTransactionAsync();`
   وفي النهاية `await _context.SaveChangesAsync();` ثم `await transaction.CommitAsync();` (مع `Rollback` عند الخطأ).
3. تأكد أن الدالة تنفذ الخطوات الخمس التالية بالترتيب داخل نفس الـ `Transaction`:
   - **أولاً — الأرقام التسلسلية (`DocumentSequences`):**
     اسحب الرقم التسلسلي لمستند التسوية (`AdjustmentNo`) ورقم الحركة (`TransactionNo`) من جدول `DocumentSequences` وقم بزيادة `NextNumber` بمقدار 1 لكل منهما[cite: 17].
   - **ثانياً — المستند الإداري (`InventoryAdjustments` + `InventoryAdjustmentLines`):**[cite: 17]
     * أنشئ سجلاً في `InventoryAdjustments` بالقيم: `WarehouseId`, `AdjustmentNo`, `AdjustmentType = 1` (`Opening`), `Status = 2` (`Posted`), `PostedAt = DateTime.Now`, `CreatedAt = DateTime.Now`, `CreatedByUserName` (من جلسة المستخدم)[cite: 17].
     * لكل صنف مدخل، أنشئ سطراً في `InventoryAdjustmentLines` بالقيم: `ProductUnitId`, `ExpectedQuantity = 0`, `ActualQuantity = inputQuantity` (الكمية المدخلة كما هي), `UnitCost = inputUnitCost` (التكلفة المدخلة كما هي)[cite: 17].
   - **ثالثاً — حساب التحويل للوحدة الأساسية (`ProductUnits`):**[cite: 17]
     اجلب سجل `ProductUnit` من قاعدة البيانات باستخدام `ProductUnitId` للحصول على `Factor` و `ProductId`، ثم احسب[cite: 17]:
```csharp
decimal baseQuantity = inputQuantity * productUnit.Factor;
decimal baseUnitCost = Math.Round(inputUnitCost / productUnit.Factor, 2, MidpointRounding.AwayFromZero);
رابعاً — إنشاء الدفعة (InventoryBatches):[cite: 17]
أنشئ سجلاً جديداً في InventoryBatches بالقيم[cite: 17]:

ProductId = productUnit.ProductId[cite: 17]

WarehouseId = warehouseId[cite: 17]

InventoryAdjustmentLineId (سطر التسوية الذي أنشأ الدفعة — `TASK-077`؛ لا `BatchNo` نصي و`Id` هو رقم الدفعة)[cite: 17]

ExpiryDate (كما أدخله المستخدم أو null)[cite: 17]

QuantityReceived = baseQuantity[cite: 17]

QuantityRemaining = baseQuantity[cite: 17]

UnitCost = baseUnitCost[cite: 17]

IsClosed = false[cite: 17]

خامساً — تحديث الرصيد الإجمالي (WarehouseStocks) وسجل الحركة (InventoryTransactions):[cite: 17]

ابحث في WarehouseStocks عن سجل يطابق (WarehouseId == warehouseId && ProductId == productUnit.ProductId)[cite: 17]. إذا وُجد أضف stock.Quantity += baseQuantity، وإذا لم يوجد أنشئ سجلاً جديداً بـ Quantity = baseQuantity[cite: 17].

أنشئ رأس حركة في InventoryTransactions بـ: TransactionNo, WarehouseId, MovementType = 10 (OpeningBalance), ReferenceType = 8 (Adjustment), ReferenceId = adjustment.Id[cite: 17].

أنشئ سطراً في InventoryTransactionLines بـ: ProductUnitId, Quantity = inputQuantity, UnitCost = inputUnitCost, ExpiryDate, WarehouseId[cite: 17]، وسجّل تخصيص الدفعة في `InventoryTransactionLineBatches` (`InventoryBatchId` = معرّف الدفعة، `Quantity` = الكمية)[cite: 17].

نفذ الأمر dotnet build وتأكد أن النتيجة 0 أخطاء (0 Errors).


---

### الأمر الثالث (`TASK-03`): تنظيف الكود من الوحدة المحاسبية وبقايا `AccountId`
*انسخ النص التالي بالكامل وأعطه للوكيل الثالث:*

```markdown
# أمر تنفيذ مباشر: TASK-03 — إزالة الوحدة المحاسبية وأعمدة AccountId من الكود

## القواعد الصارمة (ممنوع مخالفتها)
- **ممنوع منعاً باتاً** تنفيذ أو إنشاء أي `EF Migration` أو تشغيل أوامر `DROP` على قاعدة البيانات (المالك ينفذ الترحيل بنفسه)[cite: 17].
- ممنوع حذف كياني `CashBoxes` و `Expenses` نفسيهما (هما تشغيليان ويبقيان في النظام)[cite: 17].

## الخطوات المطلوبة بالترتيب:
1. **في مشروع `SalesSystem.Models`:**
   - احذف الكيانات المحاسبية الستة: `Accounts`, `JournalEntries`, `JournalEntryLines`, `ReceiptVouchers`, `PaymentVouchers`, `SystemAccountMappings`[cite: 17].
   - احذف التعدادات المحاسبية: `AccountNature`, `JournalEntryType`[cite: 17].
   - افتح كيانات `Customers`, `Suppliers`, `CashBoxes` واحذف منها خاصية `AccountId` (وخاصية التنقل `Account` إن وجدت)[cite: 17].
   - افتح كيان `Expenses` واحذف منه خاصية `ExpenseAccountId` (وخاصية التنقل `ExpenseAccount` إن وجدت)[cite: 17].
2. **في مشروع `SalesSystem.DataAccess`:**
   - احذف ملفات الـ Configuration الخاصة بالجداول الستة المحذوفة، وأزل `DbSet` الخاصة بها من `SalesDbContext`.
   - افتح ملفات الـ Configuration الخاصة بـ `Customers`, `Suppliers`, `CashBoxes`, `Expenses` وأزل أي تعريف لعلاقة (`HasOne / WithMany`) تخص `AccountId` أو `ExpenseAccountId`[cite: 17].
   - احذف ملف `AccountingSeeder.cs` وأزل استدعاءه من الكود[cite: 17].
3. **في مشروع `SalesSystem.Business`:**
   - احذف الخدمات المحاسبية وواجهاتها (`Interfaces`): `AccountingIntegrationService`, `JournalEntryService`, `JournalEntryNumberGenerator`, `JournalEntryNumberResult`, `SystemAccountService`, `AccountService`, `AccountCodeGeneratorService`, `AccountLinkService`[cite: 17].
   - افتح خدمات العملاء، الموردين، الصناديق، المصروفات، المبيعات، والمشتريات؛ وأزل منها أي حقن (`Constructor Injection`) أو استدعاء لخدمات المحاسبة أو إسناد لقيمة `AccountId`[cite: 17].
4. **في مشروع `SalesSystem.Desktop`:**
   - احذف مجلد شاشات المحاسبة `Screens/Accounting/` (`frmAccounts`, `frmAccountsTree`, `frmJournalEntries`)[cite: 17].
   - احذف تسجيلات جميع الشاشات والخدمات المحاسبية المحذوفة من `Program.cs` (أو ملفات تسجيل DI)[cite: 17].
   - أزل الـ `Mock Services` الخاصة بالمحاسبة إن وجدت[cite: 17].
5. نفذ الأمر `dotnet build` على مستوى الحل بالكامل (`Solution`) وتأكد أن النتيجة **0 أخطاء (0 Errors)**.
الأمر الرابع (TASK-04): تنظيف القائمة الرئيسية (frmMain.cs) لمطابقة V3
انسخ النص التالي بالكامل وأعطه للوكيل الرابع لتنظيف واجهة frmMain.cs بناءً على ملفك المرفق:

Markdown
# أمر تنفيذ مباشر: TASK-04 — تنظيف القائمة الرئيسية (frmMain.cs) لمطابقة V3

## القواعد الصارمة (ممنوع مخالفتها)
- لا تحذف معالجات الأحداث (`_Click` handlers) المرتبطة بملف `frmMain.Designer.cs` إلا إذا قمت بإزالتها من الـ Designer أيضاً، أو اجعل معالجها فارغاً مع إخفاء الزر (`Visible = false`) في دالة `ApplyMvpMenuVisibility()` لتجنب كسر مصمم WinForms[cite: 18].

## الخطوات المطلوبة بالترتيب:
1. افتح الملف `SalesSystem.Desktop/Screens/frmMain.cs`[cite: 18].
2. أزل استيراد النطاق المحذوف: `using SalesSystem.Desktop.Screens.Accounting.Forms;`[cite: 18].
3. داخل دالة `ApplyMvpMenuVisibility()`، أضف أوامر الإخفاء (`Visible = false`) لجميع العناصر المحاسبية والمحذوفة والمؤجلة إلى V2 التالية[cite: 18]:
   - **شاشات المحاسبة:** `msbtnChartOfAccounts.Visible = false;`, `msbtnJournalEntries.Visible = false;`[cite: 18]
   - **شاشة الموظفين (محذوفة):** `msbtnEmployees.Visible = false;`[cite: 18]
   - **شاشات المخزون المؤجلة لـ V2 والمكررة:** `msbtnInventory.Visible = false;`, `msbtnInventoryTransfer.Visible = false;`, `msbtnInventoryCounts.Visible = false;`[cite: 18]
   - **التقارير المحاسبية الـ 8:**
     `msReportTrialBalance.Visible = false;`[cite: 18]
     `msReportGeneralLedger.Visible = false;`[cite: 18]
     `msReportIncomeStatement.Visible = false;`[cite: 18]
     `msReportBalanceSheet.Visible = false;`[cite: 18]
     `msReportCashFlow.Visible = false;`[cite: 18]
     `msReportWorkingCapital.Visible = false;`[cite: 18]
     `msReportVat.Visible = false;`[cite: 18]
     `msReportAccountStatement.Visible = false;`[cite: 18]
4. أفرغ محتوى معالجات الأحداث (`_Click`) لكل من `msbtnChartOfAccounts_Click`, `msbtnJournalEntries_Click`, `msbtnEmployees_Click`, والتقارير الـ 8 أعلاه (استبدل `OpenScreen<...>()` بتعليق `// V2 / Removed`) حتى لا يبحث المترجم (`Compiler`) عن شاشات `frmAccounts` و `frmJournalEntries` المحذوفة في `TASK-03`[cite: 18].
5. نفذ الأمر `dotnet build` وتأكد أن النتيجة **0 أخطاء (0 Errors)**.
ترتيب التنفيذ المثالي:
شغّل TASK-01 
←
←
 ثم TASK-02 
←
←
 ثم TASK-03 
←
←
 ثم TASK-04 
←
←
 ثم نفّذ أنت الـ Migration (RemoveAccountingModule) من طرفك.



---

# 12) سجل التحقق والتنفيذ — المخزون (مُقاس 2026-11-23)

> **هذا القسم سجل حقيقة لا نقاش.** كل رقم/حكم فيه **مقيس بأمر على المستودع أو بقراءة ملف محدَّد** (`RULE-N195`/`RULE-N196`). وأي بند هنا يخالف ما سبقه في هذا الملف **يُقدَّم عليه** ويُعدّ تصحيحاً.
> **المصدر الوحيد للحقيقة البرمجية:** `Models/**` + `DataAccess/Configurations/**` + `Business/Services/**` — لا الذاكرة ولا الملخصات.

## 12.1 تصحيح ما ورد في التحليل أعلاه (بالقياس)

| ما قيل في التحليل | الحقيقة المقيسة | الدليل |
|---|---|---|
| `MovementType` موجود في `SalesSystem.Models` | ❌ كان في `SalesSystem.DTO/Enums/CoreEnums.cs` | `grep "enum MovementType"` |
| `MovementType` «ينقصه `OpeningBalance` فقط» | ❌ **ترقيمه متعارض كلياً** مع `InventoryTransactionType`: `SaleOut=2` مقابل `PurchaseReturn=2` · `SaleReturnIn=3` مقابل `Sale=3` · `PurchaseReturnOut=4` مقابل `SaleReturn=4` · `Adjustment=7` مقابل `Count=7`. «إضافة الناقص بنفس الأرقام» **مستحيلة** | قراءة الملفين |
| `InventoryTransactionType` هو التعداد الحيّ | ✅ **12 قيمة كاملة** بما فيها `OpeningBalance = 10`، وهو نوع `InventoryTransaction.MovementType` المحوَّل إلى `tinyint` | `Models/InventoryTransaction.cs:30` · `Configurations/InventoryTransactionConfiguration.cs:33` |
| `MovementType` (DTO) مستهلك | ❌ **صفر مستهلك** (لا `SaleOut`/`PurchaseIn`/`SaleReturnIn`/`PurchaseReturnOut`، ولا متغيّر من نوعه، ولا انعكاس) | `grep` — 0 نتيجة |
| `AdjustmentType` = `Opening=1 · Increase=2 · Shortage=3 · Damage=4` (المخطط §5) | ❌ **الكود:** `Addition=1 · Deduction=2 · Correction=3 · Opening=4` (أُضيف `Opening=4` في `TASK-033` بلا إعادة ترقيم) | `Common/Enums/InventoryAdjustmentType.cs` |
| `AccountId` / `ExpenseAccountId` ما زالت `NOT NULL` في العملاء/الموردين/الصناديق/المصروفات | ❌ **لا وجود لها في الكود** — أُزيلت مع الوحدة المحاسبية (`TASK-011`/`TASK-020`) | `grep AccountId` في `Models/**` = 0 |
| حفظ الرصيد الافتتاحي **غير ذرّي** (Dual-Write) | ⚠️ **نصف صحيح، ومصحَّح الآن بالقياس:** الحفظ داخل معاملة (`ExecuteTransactionAsync`) — لكن **الذرّية عند الاستثناء وحده**؛ أي `return Result.Failure` داخل المعاملة **يُودِع** ما كُتب قبلها (بند 15) — والدفعة لا تُنشأ أصلاً (بند 5) | `InventoryAdjustmentService.PostAsync` · `UnitOfWork.cs:146-148` |
| `InventoryAdjustmentLines` تحمل `ExpiryDate`/`BatchNo` | ⚠️ **`ExpiryDate` نعم (`TASK-046`) · `BatchNo` لا** — الأعمدة: `Id · InventoryAdjustmentId · ProductUnitId · ExpectedQuantity · ActualQuantity · UnitCost · ExpiryDate`؛ وربط الدفعة بسطر التسوية عبر `InventoryBatches.InventoryAdjustmentLineId` (`int NULL`) — `TASK-077` | `docs/database-schema.md` §5.6 · §5.2 |
| `WarehouseStocks` قد تتكرر صفوفها | ✅ محميّ: فهرس **فريد** `IX_WarehouseStocks_Warehouse_Product` على `(WarehouseId, ProductId)` | `WarehouseStockConfiguration.cs:23` |

## 12.2 خريطة جداول المخزون — دور كل جدول

| الطبقة | الجدول | الدور | من يكتب فيه |
|---|---|---|---|
| **المستندات (السبب)** | `InventoryAdjustments` + `InventoryAdjustmentLines` | مستند إداري: رصيد افتتاحي · زيادة · عجز · تلف. له رقم وحالة `Draft=1 → Posted=2 → Cancelled=3` | الشاشة عبر `IInventoryAdjustmentDesktopService` |
| | `PurchaseInvoices` · `SalesInvoices` · `SalesReturns` · `PurchaseReturns` | مستندات تجارية تُحرّك المخزون عند الترحيل | شاشاتها |
| **المحرّك (الأثر)** | `WarehouseStocks` | الرصيد الإجمالي الحيّ — **صف واحد لكل (مخزن، صنف)** — **بالوحدة الأساسية فقط** | `InventoryService.Increase/DecreaseStockAsync` |
| | `InventoryBatches` | الدفعات الفعلية: الكمية المستلمة/المتبقية + تكلفة الوحدة الأساسية + الصلاحية ⇒ FIFO/FEFO | `InventoryBatchService` · `FifoAllocationService` · `InventoryAdjustmentService` (بعد `TASK-034`) |
| | `InventoryTransactions` + `InventoryTransactionLines` | **سجل تاريخي للتوثيق فقط** — لا يُحسب منه الرصيد المتاح | المستندات عند الترحيل |

**الثابت الذهبي (`RULE` تشغيلي):**
```text
لكل (WarehouseId, ProductId):   WarehouseStocks.Quantity  ==  SUM(InventoryBatches.QuantityRemaining)
```
أي اختلاف = عيب في الكود لا في البيانات.

## 12.3 قاعدة الوحدة الأساسية — الاتجاهان

**عند الإدخال (رصيد افتتاحي · شراء · إضافة):**
```text
BaseQuantity  = InputQuantity × ProductUnits.Factor
BaseUnitCost  = round(InputUnitCost ÷ ProductUnits.Factor, 2, AwayFromZero)
```
- `InventoryTransactionLines` (توثيق السند): تُحفظ **الكمية والتكلفة كما أدخلها المستخدم** + `ProductUnitId`.
- `InventoryBatches` و `WarehouseStocks`: **بالوحدة الأساسية حصراً**.

**عند العرض (العكس) — اختيار المالك: التفكيك الهرمي (باقي القسمة `%`):**
```text
55 حبة، الوحدات: كرتون=24 · باكت=6 · حبة=1
55 ÷ 24 = 2 كرتون   والباقي 55 mod 24 = 7
 7 ÷  6 = 1 باكت    والباقي  7 mod  6 = 1
النتيجة: 2 كرتون و 1 باكت و 1 حبة
```
- يُرتَّب من **أكبر `Factor` إلى أصغرها**؛ الوحدة الأساسية تُعرض الباقي النهائي (ويقبل كسراً في وحدات الوزن مثل `1.5 كيلو`).
- القراءة **من `WarehouseStocks.Quantity`** ثم القسمة على `Factor` — **لا** من `InventoryTransactionLines`.

## 12.4 مسار الرصيد الافتتاحي كما هو منفَّذ فعلاً

```text
frmOpeningStock.btnSave_Click
  ├─ CreateInventoryAdjustmentAsync(WarehouseId, AdjustmentType = Opening(4))
  ├─ AddLineAsync(ProductUnitId, ExpectedQuantity = 0, ActualQuantity = الكمية, UnitCost = التكلفة)   ← لكل سطر
  └─ PostAsync(id)
        └─ ExecuteTransactionAsync            ← ذرّي بالفعل ✅
              ├─ تحويل الوحدة الأساسية: BaseQuantity = Quantity × Factor · BaseUnitCost = round(UnitCost ÷ Factor, 2)
              ├─ دفعة لكل سطر زيادة (AddPurchaseBatchesAsync) بلا رقم نصي — Id هو رقم الدفعة، ومرتبطة بـInventoryAdjustmentLineId (TASK-077)
              ├─ تجميع الزيادة لكل (مخزن، صنف) ثم IncreaseStockAsync مرة واحدة
              ├─ InventoryTransactions (نوع 10) + Lines (الكمية والتكلفة كما أدخلها المستخدم) + تخصيص الدفعة في InventoryTransactionLineBatches (InventoryBatchId + Quantity)
              └─ حفظ واحد (ExecuteTransactionAsync) — والتراجع عند أي Result.Failure (RULE-N213)
```

## 12.5 العيوب المقيسة وحالتها

| # | العيب | الأثر | الحالة |
|---|---|---|---|
| 1 | تعداد `MovementType` مكرّر ومتعارض | خطر إفساد دلالة العمود `tinyint` | ✅ **مُغلق — `TASK-033`** (حُذف التعداد) |
| 2 | الحركة تُسجَّل نوع 8 (تسوية) بدل 10 (رصيد افتتاحي) | تقارير حركة المخزون تخالف الواقع | ✅ **مُغلق — `TASK-033`** |
| 3 | `frmOpeningStock` يرسل الرقم السحري `1` | يُسجَّل كـ«إضافة» لا «افتتاحي» | ✅ **مُغلق — `TASK-033`** (يستهلك `InventoryAdjustmentType.Opening`) |
| 4 | **لا تحويل بالوحدة الأساسية** عند الإدخال | إدخال 2 كرتون (Factor=12) ⇒ رصيد **2** بدل **24** | ✅ **مُغلق — `TASK-034`** (بانتظار اختبار المالك) |
| 5 | **لا إنشاء `InventoryBatch`** عند زيادة الرصيد | `SUM(batches) ≠ stocks` ⇒ FIFO/FEFO بلا رصيد ⇒ البيع يفشل/تكلفة خاطئة | ✅ **مُغلق — `TASK-034`** (دفعة لكل سطر زيادة + عكسها عند الإلغاء) |
| 6 | لا تخزين لتكلفة الوحدة الأساسية | الربح والتكلفة غير دقيقين | ✅ **مُغلق — `TASK-034`** (`BaseUnitCost = round(Input ÷ Factor, 2)`) |
| 7 | جانب **الخصم** في التسويات لا يستهلك الدفعات | كسر الثابت من الاتجاه الآخر | ⏳ **مؤجَّل** (يحتاج ربط `FifoAllocationService` — شريحة مستقلة) |
| 8 | `InventoryAdjustmentLines` بلا `ExpiryDate` | لا يمكن تغذية FEFO من الرصيد الافتتاحي | ✅ **مُغلق — `TASK-046`** (2026-11-23): عمود `InventoryAdjustmentLines.ExpiryDate` (`date NULL`) + `PurchaseInvoiceLines.ExpiryDate` بموافقة هيكل مكتوبة · تمرير إلى `AddPurchaseBatchesAsync` · إلزام عند `TrackExpiry` · **الجذر الحقيقي بند 18** (الفيفو يُسقط التاريخ) · ⏸ الترحيل للمالك (`RULE-N216`) |
| 9 | الـMock لا يُنشئ دفعة عند الزيادة | فرق بين وضع التجربة والحقيقي | ✅ **مُغلق — `TASK-045`** (تحويل `× Factor` + دفعة لكل سطر + عكسها عند الإلغاء + رفض عربي عند غياب الدفعة) — بانتظار اختبار المالك |
| 10 | **`SalesInvoiceLines.UnitCost` و`ProfitAmount` لا يُكتبان أبداً** — `SetUnitCost`/`SetProfitAmount` معلنان و**صفر مستهلك في الحل كله** (مقيس: `grep` = موضعا التعريف فقط) | تكلفة السطر = 0 ⇒ **الربح المعروض = كامل مبلغ البيع** في كل فاتورة، و`ProfitAmount` صفر في القاعدة | ✅ **مُغلق — `TASK-036`** (متوسط مرجَّح من `InventoryBatchAllocation.UnitCost`) — بانتظار اختبار المالك |
| 11 | `DecreaseStockAsync` لا يتحقق من الكفاية بنفسه (يعتمد على `ValidateStockAsync` **قبل** المعاملة) | أي مسار خصم جديد ينسى الفحص ⇒ استثناء `CHECK` بدل رفض عربي | ✅ **مُغلق — `TASK-037`** (فحص الكفاية + قراءة `Result` في المسارين) — **تصحيح:** `PurchaseReturnService.PostAsync` كان **فيه** فحص مسبق (160-168) والنقص كان قراءة `Result`؛ وإلغاء `SalesReturnService.CancelAsync` كان ينقصه الاثنان |
| 12 | **`IncreaseStockAsync` يُنشئ صف الرصيد بصفر ويفقد الكمية كاملة عند أول إدخال** — `InventoryService.cs:80-88`: عند `stock == null` يُستدعى `WarehouseStock.Create((short)warehouseId, productId, **0**)` **ولا يُستدعى `IncreaseQuantity`** (فهو في فرع `else` وحده) | **أول** إدخال لأي (مخزن، صنف) يُسجَّل **0** ⇒ الرصيد يضيع كاملاً (رصيد افتتاحي · فاتورة شراء · مرتجع بيع · إضافة تسوية) — **أخطر من البندين 4 و5** لأنه يُصفّر كل شيء لا يضاعفه فقط | ✅ **مُغلق — `TASK-035`** (`Create(…, quantity)`) — سطر واحد أصلح **7 مستدعين** · بانتظار اختبار المالك |
| 13 | `IncreaseStockAsync` يتجاهل `unitCost` تماماً | لا تكلفة على مستوى الرصيد (مقبول — التكلفة في `InventoryBatches` وحدها) | ✅ **مقبول بالتصميم** — التكلفة مصدرها الدفعات (`RULE-N211`) |
| 14 | **سجل الحركة يُنشأ بمعرّف أب = 0 فيرمي في كل مسار ترحيل** — `InventoryTransactionLine.Create` يشترط `inventoryTransactionId > 0`، وكل الخدمات تبني الرأس في الذاكرة (`Id = 0`) ثم تُنشئ سطوره؛ و`InventoryTransaction.AddLine` لا يربط الـnavigation | **كل ترحيل مستند يفشل عند خطوة سجل الحركة** — بعد أن يكون المستند قد حُفظ والمخزون خُصم ⇒ رسالة خطأ + كتابة جزئية (مع البند 15) | 🔄 **مفتوح — Blocker** · `TASK-038` · **11 موضعاً في 6 خدمات** · الإصلاح في البيت الواحد (الكيان) لا في الخدمات |
| 15 | **`ExecuteTransactionAsync<TResult>` يُودِع عند إرجاع `Result.Failure`** — يفحص الاستثناء وحده (`CommitAsync` بلا فحص النتيجة) | كل `return Failure(...)` داخل معاملة يُبقي ما كُتب قبلها (**فاتورة مرحَّلة برسالة فشل** · خصم مخزون بلا مستند مكتمل) ⇒ كسر `RULE-203`/§2.3 | ✅ **مُصلَح — `TASK-039`** (المغلّف يفحص النتيجة ويتراجع + `ChangeTracker.Clear()`) · المدى المقيس: **40 موضعاً في 12 خدمة** (التحميل غير العام في `StoreSettingsService` لا يُعيد قيمة فلا يتأثر) |
| 16 | **`SalesReturnService.PostAsync` يتجاهل ثلاث نتائج عند الترحيل** — `IncreaseStockAsync` غير مُلتقَط أصلاً (بلا `var`) · `AddPurchaseBatchesAsync` (دفعة الرجوع الاحتياطية) يُسجّل تحذيراً ويكمل · `ReturnToBatchAsync` يُسجّل تحذيراً ويكمل | الرصيد يزيد بينما الدفعة لا تُنشأ/لا تُعاد ⇒ `WarehouseStocks > SUM(batches)` **ويُودَع المستند** | ✅ **مُصلَح — `TASK-042`** (الثلاثة تُقرأ وتُرفض عربياً داخل المعاملة) · كشفه مراجعة موجة المخزون 2026-11-23 |
| 17 | **إلغاء التسوية كان يُعلن النجاح بعد خصم الرصيد بلا دفعة** — `ReverseIncreaseAsync` كان يسجّل تحذيراً ويعيد `Result.Success()` عند غياب الدفعة | كسر صامت للثابت الذهبي لكل مستند أُنشئ قبل هذه الموجة | ✅ **مُصلَح** — فحص الدفعة **قبل** الخصم ورفض عربي («الدفعة الأصلية لهذا المستند غير موجودة — لا يمكن إلغاؤه بأمان») · + توحيد تقريب `ToBase(…, 3)` · + حارس سطور غير محفوظة (`line.Id <= 0`) |
| 18 | **`FifoAllocationService.AddPurchaseBatchesAsync` يُسقط `expiryDate` — الجذر الحقيقي لكل دفعة بلا انتهاء:** يستقبل `DateOnly? expiryDate` (س41) ثم ينشئ الدفعة بـ**ستة** وسائط فقط (س56-62)، والوسيط **التاسع** في `InventoryBatch.Create` هو `expiryDate` (`Models/InventoryBatch.cs:105-112`) ⇒ **كل** دفعة في النظام تُولد `ExpiryDate = NULL` — شراء · رصيد افتتاحي · تسوية · مرتجع — مهما مرّر المستدعي | **FEFO لا تعمل أبداً** (لا بيانات تُرتَّب) · `frmExpiredProductsReport` و`frmListInventoryBatches` تعرضان «بلا انتهاء» لكل دفعة · وتاريخ سطر المستند كان يُهمَل **صامتاً** بلا رسالة | ✅ **مُصلَح — `TASK-046`** (تمرير بالاسم `expiryDate: expiryDate` — **بيت واحد يُصلح كل المستدعين** · `RULE-N171`) · كشفه وكيل شريحة مرتجع البيع **بالقياس لا بالبلاغ** (2026-11-23) · ومنه صار `RULE-N217` في `AGENTS.md` §2.7 |
| 19 | **تسوية المخزون كانت تحرّك `ActualQuantity` بدل الفرق** — الإضافة/الافتتاحي/الخصم تفرط بمقدار «المتوقع» في الباك-إند بينما الشاشة والـMock تستخدمان «الفعلي − المتوقع» (متوقع 200/فعلي 203 ⇒ +203 بدل +3) | كسر `RULE-N206` · أرقام مخزون مضخّمة · وإلغاء التسوية يقابل مقداراً مختلفاً | ✅ **مُصلَح — `TASK-053` + `TASK-055`** (2026-12-15): بيت واحد `InventoryAdjustmentQuantity.SignedDelta` · `PostAsync` + `CancelAsync` + الـMock + شاشة التسوية · إلغاء الـMock يعيد الدفعات المستهلكة · مراجعة مستقلة: 0 Blocker بعد الإصلاحين |

## 12.6 استعلامات التحقق في SQL Server (ينفّذها المالك)

```sql
-- (1) الثابت الذهبي: الرصيد مقابل مجموع الدفعات
SELECT ws.WarehouseId, ws.ProductId, ws.Quantity AS StockQty,
       ISNULL(SUM(b.QuantityRemaining), 0) AS BatchesQty,
       ws.Quantity - ISNULL(SUM(b.QuantityRemaining), 0) AS Diff
FROM WarehouseStocks ws
LEFT JOIN InventoryBatches b
       ON b.ProductId = ws.ProductId AND b.WarehouseId = ws.WarehouseId
GROUP BY ws.WarehouseId, ws.ProductId, ws.Quantity
HAVING ws.Quantity <> ISNULL(SUM(b.QuantityRemaining), 0);   -- يجب أن يكون 0 صفوف

-- (2) نوع حركة الرصيد الافتتاحي
SELECT TransactionNo, MovementType, ReferenceType, ReferenceId, Notes
FROM InventoryTransactions
WHERE MovementType = 10;                                      -- يجب أن تظهر «رصيد افتتاحي»

-- (3) تحويل الوحدة: كمية أساسية = مدخلة × Factor
SELECT b.Id AS BatchId, b.ProductId, b.QuantityReceived, b.UnitCost,
       pu.Factor, pu.IsBaseUnit
FROM InventoryBatches b
JOIN ProductUnits pu ON pu.ProductId = b.ProductId AND pu.IsBaseUnit = 1;

-- (4) تخصيصات الدفعات لكل سطر حركة (أرقام صحيحة لا نص — TASK-077)
SELECT l.Id AS LineId, l.InventoryTransactionId, lb.InventoryBatchId, lb.Quantity
FROM InventoryTransactionLineBatches lb
JOIN InventoryTransactionLines l ON l.Id = lb.InventoryTransactionLineId
ORDER BY l.Id, lb.Id;
```

## 12.7 مرجع التعدادات المعتمدة (لا يُكرَّر في أي ملف)

```text
InventoryTransactionType : Purchase=1 · PurchaseReturn=2 · Sale=3 · SaleReturn=4 · TransferOut=5
                           TransferIn=6 · Count=7 · Adjustment=8 · Damage=9 · OpeningBalance=10
                           InternalIssue=11 · InternalReceipt=12
InventoryAdjustmentType  : Addition=1 · Deduction=2 · Correction=3 · Opening=4
InventoryReferenceType   : PurchaseInvoice=1 · SalesInvoice=2 · PurchaseReturn=3 · SalesReturn=4
                           Transfer=5 · Count=6 · Adjustment=7
```
> **البيت الواحد لحركة المخزون هو `InventoryTransactionType`** — لا تعداد ثانٍ (`TASK-033`).

## 12.8 سجل التغييرات على المخزون

| التاريخ | التغيير | المهمة | الحالة |
|---|---|---|---|
| 2026-11-23 | حذف `MovementType` المتعارض · `Opening=4` · الحركة نوع 10 · تكافؤ Mock | `TASK-033` | ✅ منفَّذ — بناء 0 Errors · مراجعة واحدة |
| 2026-11-23 | تحويل الوحدة الأساسية + إنشاء الدفعة + تكلفة أساسية عند الزيادة | `TASK-034` | 🔄 جارٍ |
| 2026-11-23 | توثيق **مسار الخصم المقيس** (§12.9) + تسجيل عيب تكلفة سطر البيع (بند 10) | توثيق — لا كود | ✅ موثَّق بالقياس |
| 2026-11-23 | تسجيل **عيب `IncreaseStockAsync` (بند 12)**: أول إدخال يُنشئ الرصيد بصفر · تصحيح البند 11 (مسارات لا تفحص) | توثيق — لا كود | ✅ موثَّق بالقياس |
| 2026-11-23 | **`TASK-035` منفَّذ** — `Create(…, quantity)` · بناء **0 Errors** | `TASK-035` | ✅ منفَّذ — بانتظار اختبار المالك |
| 2026-11-23 | **`TASK-034` (الباك-إند + الشاشة)** — تحويل أساسي · دفعة لكل سطر زيادة · تجميع لكل صنف · عكس الدفعة عند الإلغاء · عمود «الكمية الأساسية» | `TASK-034` | ✅ مبني 0 Errors — بانتظار الاختبار |
| 2026-11-23 | **`TASK-036`** — تكلفة سطر البيع وربحه من الدفعات (متوسط مرجَّح) | `TASK-036` | ✅ مبني 0 Errors — بانتظار الاختبار |
| 2026-11-23 | **`TASK-037`** — فحص الكفاية قبل الخصم في مساري المرتجع + قراءة `Result` | `TASK-037` | ✅ مبني 0 Errors — بانتظار الاختبار |
| 2026-11-23 | تسجيل **بند 14** (سجل الحركة بمعرّف أب = 0) و**بند 15** (المعاملة تُودَع عند `Result.Failure`) — كشفهما وكيلان أثناء التنفيذ وقيسا | `TASK-038` · `TASK-039` | 🔄 **Blocker مفتوح — إصلاح جارٍ** |
| 2026-12-23 | اعتماد قاعدة FEFO/FIFO الجديدة: FEFO تلقائياً عند وجود ExpiryDate على أي دفعة متبقية وإلا FIFO بـId — بلا شرط إعداد + مواءمة المحاكاة | `TASK-074` | ✅ منفَّذ — بناء 0 Errors · بانتظار اختبار المالك |
| 2026-12-23 | **إزالة رقم الدفعة/رقم التشغيلة النصي والاعتماد على `Id`:** حُذف `InventoryBatches.BatchNo`/`SupplierBatchNo` وفهرس `IX_InventoryBatches_BatchNo`، وحُذف `InventoryTransactionLines.BatchNo` النصي (ترميز `batchId:qty`) · أُضيف `InventoryAdjustmentLineId`/`SalesReturnLineId` (`int NULL` — FK اختياريان) على `InventoryBatches` · **جدول ربط جديد `InventoryTransactionLineBatches`** (`InventoryBatchId` + `Quantity decimal(18,3)` CHECK `Quantity > 0`) — الخصم يسجّل صفاً لكل تخصيص والإلغاء يستعيد بالـ`Id` · `InventoryBatches.Id` هو رقم الدفعة الوحيد (1, 2, 3…) | `TASK-077` | 🔄 قيد التنفيذ — بموافقة المالك المكتوبة · الترحيل للمالك (`RULE-N216`) |
| 2026-12-26 | **قرار المالك — لا إلغاء للفاتورة المُرحَّلة (بيعاً/شراءً)؛ تُعكس بمرتجع كامل أو جزئي بالكمية (`RULE-N263` · `BR-034`) — الإلغاء وعكس الرصيد/الدفعات للمسودة فقط؛ التنفيذ: الشراء `G5` · المبيعات `G6`** | توثيق — لا كود | ✅ موثَّق — بانتظار اختبار المالك اليدوي |
| 2026-12-28 | **تصحيح توثيقي بقياس الكود (`RULE-N195`):** `SalesInvoiceLines.UnitCost`/`ProfitAmount` يُكتبان في `SalesService.PostAsync` (`SalesService.cs:574-583` — حلقة `TASK-036`) ⇒ تصحيح أسطر §12.9 المعارضة (1273/1279/1284) بوسم «(تاريخي — صُحِّح)» + ملاحظة بارزة أعلى القسم · متوافق مع §12.5 بند 10 «✅ مُغلق — `TASK-036`» | توثيق — لا كود (`TASK-092` Stage B) | ✅ موثَّق بالقياس |

## 12.9 مسار الخصم (بيع · مرتجع مشتريات · تلف) — الترتيب المقيس

> **مقيس 2026-11-23 من `SalesService.PostAsync` · `InventoryService.DecreaseStockAsync` · `FifoAllocationService.DeductFromBatchesAsync` — لا من التحليل النظري.**

> **⚠️ تصحيح مؤرَّخ (2026-12-28 — تحقّق `TASK-092` Stage B · `RULE-N195`):** الأسطر التاريخية في هذا القسم التي تقول إن `SalesInvoiceLines.UnitCost`/`ProfitAmount` «لا يُكتبان أبداً / عيب مفتوح / لم يُصلح بعد» **قديمة ولا تُبنى عليها**. المقيس اليوم: **`SalesInvoiceLines.UnitCost`/`ProfitAmount` يُكتبان في `SalesService.PostAsync`** (حلقة `TASK-036` — `SalesService.cs:574-583` · `SetUnitCost` س580 و`SetProfitAmount` س581) من متوسط مرجَّح لـ`InventoryBatchAllocation.UnitCost` — ويستدعي الكيان `SalesInvoiceLine.SetUnitCost`/`SetProfitAmount` (`SalesInvoiceLine.cs:109,116`). وهذا **متوافق مع §12.5 بند 10 «✅ مُغلق — `TASK-036`»**. النصوص التاريخية أدناه مُبقاة للسجل وموسومة «(تاريخي — صُحِّح)».

### (أ) الترتيب الفعلي داخل معاملة البيع (`SalesService.PostAsync`)

| # | الخطوة | الملف/السطر | ملاحظة |
|---|---|---|---|
| 0 | `ValidateStockAsync` **قبل** فتح المعاملة | `SalesService.cs:458` | كفاية الرصيد تُفحص هنا — رفض عربي بلا كتابة |
| 1 | `invoice.Post()` + `SaveChangesAsync` | `SalesService.cs:468-469` | المستند يُرحَّل أولاً |
| 2 | **`DecreaseStockAsync`** — خصم الرصيد الإجمالي | `SalesService.cs:474-487` ← `InventoryService.cs:95-114` | `stock.DecreaseQuantity(quantity)` — **بلا ضرب في `Factor`** لأن كمية سطر البيع **بالوحدة الأساسية أصلاً** (`SalesService.cs:457`) |
| 3 | **`DeductFromBatchesAsync`** — استهلاك الدفعات | `SalesService.cs:493-509` ← `FifoAllocationService.cs:108-215` | FIFO/FEFO + `batch.Deduct(take)` + رفض عربي عند النقص |
| 4 | `InventoryTransactions` + `InventoryTransactionLines` | `SalesService.cs:512-535` | `MovementType = Sale(3)` · `ReferenceType = SalesInvoice(2)` · `ReferenceId = invoice.Id` — والسطر يحمل `ProductUnitId` + الكمية والتكلفة المدخلة |
| 5 | رصيد العميل + الحد الائتماني | `SalesService.cs:537-563` | تشغيلي بلا محاسبة |
| 6 | `SaveChangesAsync` النهائي | `SalesService.cs:565` | كل ما سبق ذرّي |

**الترتيب الفعلي للجدولين: `WarehouseStocks` أولاً (السطر 474) ثم `InventoryBatches` (السطر 493)** — عكس ما قيل في التحليل النظري (الدفعات أولاً). لا فرق في النتيجة لأن الاثنين داخل معاملة واحدة، لكن **التوثيق يتبع الكود لا النظرية** (`RULE-N196`).

### (ب) قاعدة الاختيار FIFO / FEFO (مقيسة)

```text
المرشِّح   : ProductId + WarehouseId + QuantityRemaining > 0        (FifoAllocationService.cs:133-138)
            ⚠️ لا شرط IsClosed في المرشِّح — الحارس هو QuantityRemaining > 0
FEFO      : تلقائياً إذا كانت أي دفعة متبقية للصنف في المستودع لها ExpiryDate (بلا شرط إعداد)
            الترتيب: ExpiryDate تصاعدياً (بلا تاريخ = آخراً) ثم Id   (FefoFifoOrder.cs:11-35 · FifoAllocationService.cs:144-148)
FIFO      : خلاف ذلك — Id تصاعدياً (ترتيب الاستلام)                     (FefoFifoOrder.cs:29-34)
الاستهلاك : take = min(remaining, batch.QuantityRemaining) ثم batch.Deduct(take)   (FifoAllocationService.cs:159-181)
النقص     : remaining > 0 ⇒ رفض عربي «الكمية المتاحة في المخزون غير كافية…»       (FifoAllocationService.cs:183-193)
```

### (ج) أين يُسجَّل ربط سطر الحركة بالدفعات عند البيع؟ (`TASK-077` — 2026-12-23)

**لا `BatchNo` نصي بعد اليوم** — حُذف عمود `InventoryTransactionLines.BatchNo` نهائياً (ومن `InventoryTransactionLineDto` و`CreateInventoryTransactionLineRequest`). و**`InventoryBatches.Id` هو رقم الدفعة الوحيد (1, 2, 3…)**.

الربط صار **بأرقام صحيحة** في **جدول الربط `InventoryTransactionLineBatches`** (`Id` · `InventoryTransactionLineId` FK → `InventoryTransactionLines(Id)` · `InventoryBatchId` FK → `InventoryBatches(Id)` · `Quantity decimal(18,3)` CHECK `Quantity > 0`):

- **عند الخصم (بيع/POS/مرتجع):** كل تخصيص `(InventoryBatchId, Quantity)` يُسجَّل **صفاً** في جدول الربط — مثال: الدفعة 41 بكمية 2 ⇒ صف `(41, 2)`، والدفعة 42 بكمية 3 ⇒ صف `(42, 3)`.
- **عند الإلغاء:** تُقرأ صفوف الربط للسطر ويُعاد `IncreaseRemaining(Quantity)` على `InventoryBatches` **بالـ`Id` مباشرة** — وهذا ما يضمن إرجاع الكمية إلى الدفعة الصحيحة.
- **إلغاء/الربط للزيادة:** الدفعة الناتجة عن تسوية/رصيد افتتاحي أو مرتجع بيع تُربط بسطر المستند عبر `InventoryBatches.InventoryAdjustmentLineId` / `SalesReturnLineId` (`int NULL`) بدل أي رقم نصي.
- **ملاحظة (قرار المالك 2026-12-26 — `RULE-N263` · `AGENTS.md` §2.4 · `BR-034`):** **لا إلغاء للفاتورة المُرحَّلة (بيعاً أو شراءً)** — تُعكس بمرتجع بيع/شراء **كامل أو جزئي** بالكمية المحددة، فإلغاء المستند وعكس الرصيد/الدفعات يحدث للمسودة فقط، وعكس فاتورة المُرحَّل يجري **عبر المرتجع** لا عبر الإلغاء. المرتجعات (إلغاؤها) والسندات والتسويات/الجرد/التحويلات/الرصيد الافتتاحي **خارج القاعدة**. التنفيذ: الشراء `G5` · المبيعات `G6`.

### (د) تصحيحات على مقدّمات التحليل النظري (بالقياس)

| ما قيل | الحقيقة المقيسة |
|---|---|
| الترتيب: الدفعات أولاً ثم الرصيد | ❌ **الرصيد أولاً** (`DecreaseStockAsync` سطر 474) ثم الدفعات (سطر 493) |
| المرشِّح `IsClosed == false && QuantityRemaining > 0` | ❌ **`QuantityRemaining > 0` وحده** |
| `ReferenceType = 8 (Adjustment)` | ❌ `InventoryReferenceType.Adjustment = **7**` |
| `AdjustmentType = 1 (Opening)` | ❌ `InventoryAdjustmentType.Opening = **4**` |
| `SalesInvoiceLines.UnitCost` يُحدَّث من الدفعات | ✅ **يُحدَّث فعلاً — تصحيح مؤرَّخ (2026-12-28 · `TASK-092` Stage B):** يُكتبان في `SalesService.PostAsync` (`SalesService.cs:574-583` — حلقة `TASK-036`) من متوسط مرجَّح لـ`InventoryBatchAllocation.UnitCost`؛ §12.5 بند 10 «✅ مُغلق — `TASK-036`». *(تاريخي — صُحِّح: ❌ لا يُحدَّث أبداً — `SetUnitCost`/`SetProfitAmount` صفر مستهلك ⇒ `UnitCost = 0` و`ProfitAmount = 0` — عيب مفتوح — §12.5 بند 10)* |
| كمية سطر البيع تُضرب في `Factor` عند الخصم | ❌ **لا تُضرب** — السطر يحمل الكمية **بالوحدة الأساسية** منذ الإدخال (`SalesService.cs:457`) |

### (هـ) استعلام تحقق مسار الخصم (ينفّذه المالك)

```sql
-- سطور بيع بتكلفة صفر = §12.5 بند 10 (✅ مُغلق — TASK-036؛ التكلفة تُكتب في SalesService.PostAsync — تصحيح مؤرَّخ 2026-12-28 · TASK-092 Stage B)
-- ⚠️ (تاريخي — صُحِّح): كان النص «عيب §12.5 بند 10 لم يُصلح بعد» — النتيجة المتبقية تعني بيانات فواتير قديمة ما قبل TASK-036 لا عيباً مفتوحاً
SELECT TOP 20 sil.Id, si.InvoiceNo, sil.ProductId, sil.Quantity,
       sil.UnitPrice, sil.UnitCost, sil.ProfitAmount
FROM SalesInvoiceLines sil
JOIN SalesInvoices si ON si.Id = sil.SalesInvoiceId
WHERE sil.UnitCost = 0 AND sil.Quantity > 0;      -- البيانات ما قبل TASK-036 فقط (التكلفة تُكتب الآن) — لا عيب مفتوح

-- حركات البيع مع تخصيصات الدفعات في جدول الربط (لا BatchNo نصي — TASK-077)
SELECT TOP 20 t.TransactionNo, t.MovementType, t.ReferenceType, t.ReferenceId,
       l.Id AS LineId, lb.InventoryBatchId, lb.Quantity
FROM InventoryTransactions t
JOIN InventoryTransactionLines l ON l.InventoryTransactionId = t.Id
JOIN InventoryTransactionLineBatches lb ON lb.InventoryTransactionLineId = l.Id
WHERE t.MovementType = 3;
```
