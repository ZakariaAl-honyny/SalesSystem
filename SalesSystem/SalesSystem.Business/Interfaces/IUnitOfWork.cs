using SalesSystem.Business.Interfaces.Repositories;
using SalesSystem.Common;
using SalesSystem.Models;

namespace SalesSystem.Business.Interfaces;

public interface IUnitOfWork
{
    IGenericRepository<User> Users { get; }
    IGenericRepository<Unit> Units { get; }
    IGenericRepository<Product> Products { get; }
    IGenericRepository<Warehouse> Warehouses { get; }
    IGenericRepository<Supplier> Suppliers { get; }
    IGenericRepository<Customer> Customers { get; }
    IGenericRepository<DocumentSequence> DocumentSequences { get; }
    IGenericRepository<WarehouseStock> WarehouseStocks { get; }
    IGenericRepository<SalesInvoice> SalesInvoices { get; }
    IGenericRepository<PurchaseInvoice> PurchaseInvoices { get; }
    IGenericRepository<SalesReturn> SalesReturns { get; }
    IGenericRepository<PurchaseReturn> PurchaseReturns { get; }
    IGenericRepository<SupplierPayment> SupplierPayments { get; }
    ISystemLogRepository SystemLogs { get; }
    IGenericRepository<SalesInvoiceLine> SalesInvoiceLines { get; }
    IGenericRepository<PurchaseInvoiceLine> PurchaseInvoiceLines { get; }
    IGenericRepository<ProductUnit> ProductUnits { get; }
    IGenericRepository<CashBox> CashBoxes { get; }
    IGenericRepository<SystemSetting> SystemSettings { get; }
    IGenericRepository<InventoryBatch> InventoryBatches { get; }
    IAuditLogRepository AuditLogs { get; }
    // New entity repositories (v4.7+)
    IGenericRepository<ProductCategory> ProductCategories { get; }
    IGenericRepository<InventoryAdjustment> InventoryAdjustments { get; }
    IGenericRepository<InventoryAdjustmentLine> InventoryAdjustmentLines { get; }
    IGenericRepository<Expense> Expenses { get; }
    IGenericRepository<CustomerReceipt> CustomerReceipts { get; }
    IGenericRepository<CustomerReceiptApplication> CustomerReceiptApplications { get; }
    IGenericRepository<SupplierPaymentApplication> SupplierPaymentApplications { get; }
    IGenericRepository<CashReversal> CashReversals { get; }
    IGenericRepository<CompanySettings> CompanySettings { get; }

    // === New Inventory Module (v4.10+) ===
    IGenericRepository<InventoryTransaction> InventoryTransactions { get; }
    IGenericRepository<InventoryTransactionLine> InventoryTransactionLines { get; }

    int SaveChanges();
    IDbContextTransaction BeginTransaction();
    T Execute<T>(Func<T> operation);

    /// <summary>
    /// Executes the given operation within an execution strategy + explicit transaction.
    /// Use this when multiple SaveChanges calls must be atomic.
    /// The execution strategy provides retry for transient failures; the transaction ensures atomicity.
    /// </summary>
    void ExecuteTransaction(Action operation);

    /// <summary>
    /// Executes the given typed operation within an execution strategy + explicit transaction.
    /// Returns the operation's result. Use when the operation must return a value atomically.
    /// </summary>
    TResult ExecuteTransaction<TResult>(Func<TResult> operation);
}

public interface IDbContextTransaction : IDisposable
{
    void Commit();
    void Rollback();
}
