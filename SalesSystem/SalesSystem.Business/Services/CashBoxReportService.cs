using Microsoft.Extensions.Logging;
using SalesSystem.Business.Helpers;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Services;
using SalesSystem.Common.Enums;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.Models;

namespace SalesSystem.Business.Services;

/// <summary>
/// Service for cash box summary reports.
/// Summary is computed from operational documents: sales, receipts, payments, and expenses.
/// </summary>
public class CashBoxReportService : ICashBoxReportService
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<CashBoxReportService> _logger;

    public CashBoxReportService(IUnitOfWork uow, ILogger<CashBoxReportService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    /// <summary>
    /// Gets cash box summary showing balance information per cash box.
    /// Computed from operational documents as of the specified date.
    /// </summary>
    public async Task<Result<List<CashBoxSummaryDto>>> GetCashBoxSummaryAsync(
        DateTime? asOfDate = null,
        CancellationToken ct = default)
    {
        try
        {
            var effectiveDate = (asOfDate ?? DateTime.Today).Date;
            _logger.LogInformation("Generating cash box summary as of {Date}", effectiveDate);

            // G8-F2: كل الصناديق بما فيها المعطَّلة — قراءة بلا فلتر IsActive العام (ignoreQueryFilters: true)
            // لأن الصندوق المعطّل قد تكون له حركات تاريخية ينبغي أن تظهر في الملخص/الإقفال.
            var cashBoxes = await _uow.CashBoxes.ToListAsync(
                predicate: null,
                queryConfig: null,
                ct: ct,
                ignoreQueryFilters: true);
            if (cashBoxes.Count == 0)
            {
                _logger.LogInformation("No cash boxes found for summary report");
                return Result<List<CashBoxSummaryDto>>.Success(new List<CashBoxSummaryDto>());
            }

            var results = new List<CashBoxSummaryDto>();

            foreach (var box in cashBoxes)
            {
                var boxId = box.Id;

                // D-07-2 (F-03): مصدر حركة نقدية موحّد — كل الحركات حتى نهاية asOfDate (حد اليوم كامل)
                var summary = await CashMovementCalculator.ComputeAsync(
                    _uow, boxId, from: null, to: effectiveDate, ct: ct);

                results.Add(new CashBoxSummaryDto(
                    CashBoxId: boxId,
                    CashBoxName: box.Name,
                    TotalIncome: summary.TotalIncome,
                    TotalExpense: summary.TotalExpense,
                    NetBalance: summary.ClosingBalance));

                _logger.LogDebug(
                    "CashBox {Id} ({Name}): Income={Income}, Expense={Expense}, Balance={Balance}",
                    boxId, box.Name, summary.TotalIncome, summary.TotalExpense, summary.ClosingBalance);
            }

            _logger.LogInformation("Cash box summary generated: {Count} boxes", results.Count);
            return Result<List<CashBoxSummaryDto>>.Success(results);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating cash box summary");
            return Result<List<CashBoxSummaryDto>>.Failure(
                "حدث خطأ أثناء إنشاء ملخص الصناديق النقدية");
        }
    }
}
