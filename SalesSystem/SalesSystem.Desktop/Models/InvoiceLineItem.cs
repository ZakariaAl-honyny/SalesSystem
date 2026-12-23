using System.ComponentModel;

namespace SalesSystem.Desktop.Models;

public class InvoiceLineItem : INotifyPropertyChanged
{
    public Guid LineKey { get; private set; } = Guid.NewGuid();

    private int _lineId;
    /// <summary>معرّف سطر الفاتورة/المرتجع في قاعدة البيانات (0 للسطر الجديد غير المحفوظ) — RULE-N254.</summary>
    public int LineId
    {
        get => _lineId;
        set { _lineId = value; OnPropertyChanged(nameof(LineId)); }
    }

    private int _productId;
    public int ProductId { get => _productId; set { _productId = value; OnPropertyChanged(nameof(ProductId)); } }

    private string? _productCode;
    public string? ProductCode
    {
        get => _productCode;
        set { _productCode = value; OnPropertyChanged(nameof(ProductCode)); }
    }

    private string? _productName;
    public string? ProductName
    {
        get => _productName;
        set { _productName = value; OnPropertyChanged(nameof(ProductName)); }
    }

    public string? Barcode { get; set; }

    private string? _unitName;
    public string? UnitName
    {
        get => _unitName;
        set { _unitName = value; OnPropertyChanged(nameof(UnitName)); }
    }

    private int _productUnitId;
    public int ProductUnitId
    {
        get => _productUnitId;
        set { _productUnitId = value; OnPropertyChanged(nameof(ProductUnitId)); }
    }

    /// <summary>
    /// معامل التحويل إلى الوحدة الأساسية (1 للوحدة الأساسية، 12 لكرتونة من 12 حبة...).
    /// يُستخدم لتحويل كميات السطر إلى وحدات أساسية عند التحقق من المخزون.
    /// </summary>
    public decimal ConversionFactor { get; set; } = 1m;

    private decimal _quantity;
    public decimal Quantity
    {
        get => _quantity;
        set { _quantity = value; OnPropertyChanged(nameof(Quantity)); OnPropertyChanged(nameof(LineTotal)); }
    }

    private decimal _unitPrice;
    public decimal UnitPrice
    {
        get => _unitPrice;
        set { _unitPrice = value; OnPropertyChanged(nameof(UnitPrice)); OnPropertyChanged(nameof(LineTotal)); }
    }

    private decimal _unitCost;
    public decimal UnitCost
    {
        get => _unitCost;
        set { _unitCost = value; OnPropertyChanged(nameof(UnitCost)); OnPropertyChanged(nameof(LineTotal)); }
    }

    private decimal _discountAmount;
    public decimal DiscountAmount
    {
        get => _discountAmount;
        set { _discountAmount = value; OnPropertyChanged(nameof(DiscountAmount)); OnPropertyChanged(nameof(LineTotal)); }
    }

    /// <summary>
    /// تاريخ انتهاء صلاحية السطر — null يعني "بدون تاريخ انتهاء".
    /// </summary>
    private DateTime? _expiryDate;
    public DateTime? ExpiryDate
    {
        get => _expiryDate;
        set { _expiryDate = value; OnPropertyChanged(nameof(ExpiryDate)); }
    }

    /// <summary>
    /// إجمالي السطر — نفس صيغة الكيان/الخادم: (الكمية × سعر الوحدة) - خصم السطر.
    /// لا يوجد أي رجوع إلى UnitCost حتى لا تختلف قيمة الشاشة عن المحفوظ.
    /// </summary>
    public decimal LineTotal => (Quantity * UnitPrice) - DiscountAmount;

    public InvoiceLineItem Clone()
    {
        var copy = new InvoiceLineItem
        {
            LineId = LineId,
            ProductId = ProductId,
            ProductCode = ProductCode,
            ProductName = ProductName,
            Barcode = Barcode,
            UnitName = UnitName,
            ProductUnitId = ProductUnitId,
            ConversionFactor = ConversionFactor,
            Quantity = Quantity,
            UnitPrice = UnitPrice,
            UnitCost = UnitCost,
            DiscountAmount = DiscountAmount,
            ExpiryDate = ExpiryDate
        };
        copy.LineKey = LineKey;
        return copy;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(string name) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
