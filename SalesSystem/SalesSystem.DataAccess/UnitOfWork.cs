using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Repositories;
using SalesSystem.Models;
using SalesSystem.DataAccess.Repositories;

using AppTransaction = SalesSystem.Business.Interfaces.IDbContextTransaction;
using EfTransaction = Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction;

namespace SalesSystem.DataAccess;

/// <summary>
/// Unit of Work implementation providing access to repositories and transaction management.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly SalesDbContext _context;
    private IGenericRepository<User>? _users;
    private IGenericRepository<Unit>? _units;
    private IGenericRepository<Product>? _products;
    private IGenericRepository<Warehouse>? _warehouses;
    private IGenericRepository<Supplier>? _suppliers;
    private IGenericRepository<Customer>? _customers;
    private IGenericRepository<DocumentSequence>? _documentSequences;
    private IGenericRepository<WarehouseStock>? _warehouseStocks;
    private IGenericRepository<SalesInvoice>? _salesInvoices;
    private IGenericRepository<PurchaseInvoice>? _purchaseInvoices;
    private IGenericRepository<SalesReturn>? _salesReturns;
    private IGenericRepository<PurchaseReturn>? _purchaseReturns;
    private IGenericRepository<SupplierPayment>? _supplierPayments;
    private ISystemLogRepository? _systemLogs;
    private IGenericRepository<SalesInvoiceLine>? _SalesInvoiceLines;
    private IGenericRepository<PurchaseInvoiceLine>? _PurchaseInvoiceLines;
    private IGenericRepository<ProductUnit>? _productUnits;
    private IGenericRepository<CashBox>? _cashBoxes;
    private IGenericRepository<SystemSetting>? _systemSettings;
    private IAuditLogRepository? _auditLogs;
    private IGenericRepository<InventoryBatch>? _inventoryBatches;

    // New entity repositories (v4.7+)
    private IGenericRepository<ProductCategory>? _productCategories;
    private IGenericRepository<InventoryAdjustment>? _inventoryAdjustments;
    private IGenericRepository<InventoryAdjustmentLine>? _inventoryAdjustmentLines;
    private IGenericRepository<Expense>? _expenses;
    private IGenericRepository<CustomerReceipt>? _customerReceipts;
    private IGenericRepository<CustomerReceiptApplication>? _customerReceiptApplications;
    private IGenericRepository<SupplierPaymentApplication>? _supplierPaymentApplications;
    private IGenericRepository<CashReversal>? _cashReversals;
    private IGenericRepository<CompanySettings>? _companySettings;

    // === New Inventory Module (v4.10+) ===
    private IGenericRepository<InventoryTransaction>? _inventoryTransactions;
    private IGenericRepository<InventoryTransactionLine>? _inventoryTransactionLines;

    public UnitOfWork(SalesDbContext context)
    {
        _context = context;
    }

    public IGenericRepository<User> Users => _users ??= new GenericRepository<User>(_context);
    public IGenericRepository<Unit> Units => _units ??= new GenericRepository<Unit>(_context);
    public IGenericRepository<Product> Products => _products ??= new GenericRepository<Product>(_context);
    public IGenericRepository<Warehouse> Warehouses => _warehouses ??= new GenericRepository<Warehouse>(_context);
    public IGenericRepository<Supplier> Suppliers => _suppliers ??= new GenericRepository<Supplier>(_context);
    public IGenericRepository<Customer> Customers => _customers ??= new GenericRepository<Customer>(_context);
    public IGenericRepository<DocumentSequence> DocumentSequences => _documentSequences ??= new GenericRepository<DocumentSequence>(_context);
    public IGenericRepository<WarehouseStock> WarehouseStocks => _warehouseStocks ??= new GenericRepository<WarehouseStock>(_context);
    public IGenericRepository<SalesInvoice> SalesInvoices => _salesInvoices ??= new GenericRepository<SalesInvoice>(_context);
    public IGenericRepository<PurchaseInvoice> PurchaseInvoices => _purchaseInvoices ??= new GenericRepository<PurchaseInvoice>(_context);
    public IGenericRepository<SalesReturn> SalesReturns => _salesReturns ??= new GenericRepository<SalesReturn>(_context);
    public IGenericRepository<PurchaseReturn> PurchaseReturns => _purchaseReturns ??= new GenericRepository<PurchaseReturn>(_context);
    public IGenericRepository<SupplierPayment> SupplierPayments => _supplierPayments ??= new GenericRepository<SupplierPayment>(_context);
    public ISystemLogRepository SystemLogs => _systemLogs ??= new SystemLogRepository(_context);
    public IGenericRepository<SalesInvoiceLine> SalesInvoiceLines => _SalesInvoiceLines ??= new GenericRepository<SalesInvoiceLine>(_context);
    public IGenericRepository<PurchaseInvoiceLine> PurchaseInvoiceLines => _PurchaseInvoiceLines ??= new GenericRepository<PurchaseInvoiceLine>(_context);
    public IGenericRepository<ProductUnit> ProductUnits => _productUnits ??= new GenericRepository<ProductUnit>(_context);
    public IGenericRepository<CashBox> CashBoxes => _cashBoxes ??= new GenericRepository<CashBox>(_context);
    public IGenericRepository<SystemSetting> SystemSettings => _systemSettings ??= new GenericRepository<SystemSetting>(_context);
    public IAuditLogRepository AuditLogs => _auditLogs ??= new AuditLogRepository(_context);
    public IGenericRepository<InventoryBatch> InventoryBatches => _inventoryBatches ??= new GenericRepository<InventoryBatch>(_context);
    // New entity repositories (v4.7+)
    public IGenericRepository<ProductCategory> ProductCategories => _productCategories ??= new GenericRepository<ProductCategory>(_context);
    public IGenericRepository<InventoryAdjustment> InventoryAdjustments => _inventoryAdjustments ??= new GenericRepository<InventoryAdjustment>(_context);
    public IGenericRepository<InventoryAdjustmentLine> InventoryAdjustmentLines => _inventoryAdjustmentLines ??= new GenericRepository<InventoryAdjustmentLine>(_context);
    public IGenericRepository<Expense> Expenses => _expenses ??= new GenericRepository<Expense>(_context);
    public IGenericRepository<CustomerReceipt> CustomerReceipts => _customerReceipts ??= new GenericRepository<CustomerReceipt>(_context);
    public IGenericRepository<CustomerReceiptApplication> CustomerReceiptApplications => _customerReceiptApplications ??= new GenericRepository<CustomerReceiptApplication>(_context);
    public IGenericRepository<SupplierPaymentApplication> SupplierPaymentApplications => _supplierPaymentApplications ??= new GenericRepository<SupplierPaymentApplication>(_context);
    public IGenericRepository<CashReversal> CashReversals => _cashReversals ??= new GenericRepository<CashReversal>(_context);
    public IGenericRepository<CompanySettings> CompanySettings => _companySettings ??= new GenericRepository<CompanySettings>(_context);

    // === New Inventory Module (v4.10+) ===
    public IGenericRepository<InventoryTransaction> InventoryTransactions => _inventoryTransactions ??= new GenericRepository<InventoryTransaction>(_context);
    public IGenericRepository<InventoryTransactionLine> InventoryTransactionLines => _inventoryTransactionLines ??= new GenericRepository<InventoryTransactionLine>(_context);

    public int SaveChanges()
    {
        try
        {
            return _context.SaveChanges();
        }
        catch
        {
            _context.ChangeTracker.Clear();
            throw;
        }
    }

    public AppTransaction BeginTransaction()
    {
        var transaction = _context.Database.BeginTransaction();
        return new DbContextTransactionWrapper(transaction);
    }

    public T Execute<T>(Func<T> operation)
    {
        var strategy = _context.Database.CreateExecutionStrategy();
        return strategy.Execute(operation);
    }

    public void ExecuteTransaction(Action operation)
    {
        var strategy = _context.Database.CreateExecutionStrategy();
        strategy.Execute<Action, bool>(operation, (ctx, op) =>
        {
            using var transaction = ctx.Database.BeginTransaction();
            try
            {
                op();
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                _context.ChangeTracker.Clear();
                throw;
            }

            return true;
        }, null);
    }

    public TResult ExecuteTransaction<TResult>(Func<TResult> operation)
    {
        var strategy = _context.Database.CreateExecutionStrategy();
        return strategy.Execute<Func<TResult>, TResult>(
            operation,
            (ctx, op) =>
            {
                using var transaction = ctx.Database.BeginTransaction();
                try
                {
                    var result = op();

                    // RULE-N213 — a failed Result must roll back: services return Failure instead of throwing.
                    if (result is SalesSystem.DTO.Common.Result failed && !failed.IsSuccess)
                    {
                        transaction.Rollback();
                        _context.ChangeTracker.Clear(); // discard mutations tracked during the aborted operation
                        return result;
                    }

                    transaction.Commit();
                    return result;
                }
                catch
                {
                    transaction.Rollback();
                    _context.ChangeTracker.Clear();
                    throw;
                }
            }, null);
    }

    /// <summary>
    /// Wrapper class that adapts EF Core's IDbContextTransaction to our custom IDbContextTransaction interface.
    /// </summary>
    private class DbContextTransactionWrapper : AppTransaction
    {
        private readonly EfTransaction _innerTransaction;

        public DbContextTransactionWrapper(EfTransaction innerTransaction)
        {
            _innerTransaction = innerTransaction;
        }

        public void Commit()
        {
            _innerTransaction.Commit();
        }

        public void Rollback()
        {
            _innerTransaction.Rollback();
        }

        public void Dispose()
        {
            _innerTransaction.Dispose();
        }
    }
}
