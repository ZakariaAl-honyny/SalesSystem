using System.Runtime.InteropServices;
using Microsoft.Extensions.Logging;
using QuestPDF.Fluent;
using SalesSystem.Business.Printing;
using SalesSystem.Business.Printing.Contracts;
using SalesSystem.DataAccess.Printing;
using SalesSystem.Business.Interfaces.Repositories;
using SalesSystem.DTO.Common;

namespace SalesSystem.DataAccess.Printing;

public class PrintService : IPrintService
{
    private readonly ILogger<PrintService> _logger;
    private readonly ISystemSettingsRepository _settingsRepo;
    private readonly ThermalReceiptGenerator _thermalGenerator;

    public PrintService(ILogger<PrintService> logger, ISystemSettingsRepository settingsRepo)
    {
        _logger = logger;
        _settingsRepo = settingsRepo;
        _thermalGenerator = new ThermalReceiptGenerator();
    }

    // ═══════════════════════════════════════════════
    // SHOW PREVIEW
    // ═══════════════════════════════════════════════
    public PrintResult PreviewA4(InvoicePrintDto invoice)
    {
        try
        {
            var pdfBytes = GeneratePdfBytes(invoice);

            var tempPath = Path.Combine(
                Path.GetTempPath(),
                $"Invoice_{invoice.InvoiceNumber}_{DateTime.Now:HHmmss}.pdf");

            File.WriteAllBytes(tempPath, pdfBytes);

            _logger.LogInformation(
                "Preview PDF generated for invoice {InvoiceNumber} at {Path}",
                invoice.InvoiceNumber, tempPath);

            return PrintResult.Success(tempPath);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate preview for invoice {Invoice}",
                invoice.InvoiceNumber);
            return PrintResult.Failure(
                $"تعذر فتح معاينة الطباعة:\n{GetUserFriendlyError(ex)}");
        }
    }

    // ═══════════════════════════════════════════════
    // PRINT A4
    // ═══════════════════════════════════════════════
    public PrintResult PrintA4(InvoicePrintDto invoice)
    {
        try
        {
            var printerName = GetA4PrinterName();

            if (string.IsNullOrWhiteSpace(printerName))
            {
                return PrintResult.Failure(
                    "لم يتم تحديد طابعة A4 في الإعدادات.\n" +
                    "يرجى الذهاب إلى الإعدادات ← إعداد الطباعة وتحديد الطابعة.");
            }

            var pdfBytes = GeneratePdfBytes(invoice);
            var tempPath = Path.GetTempFileName() + ".pdf";
            File.WriteAllBytes(tempPath, pdfBytes);

            var startInfo = new System.Diagnostics.ProcessStartInfo
            {
                FileName = tempPath,
                Verb = "printto",
                Arguments = $"\"{printerName}\"",
                CreateNoWindow = true,
                WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden,
                UseShellExecute = true
            };
            System.Diagnostics.Process.Start(startInfo);

            var copies = _settingsRepo.GetInt("PrintCopies", 1);
            if (copies > 1)
            {
                for (int i = 1; i < copies; i++)
                {
                    WaitMilliseconds(500);
                    var copyStartInfo = new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = tempPath,
                        Verb = "printto",
                        Arguments = $"\"{printerName}\"",
                        CreateNoWindow = true,
                        WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden,
                        UseShellExecute = true
                    };
                    System.Diagnostics.Process.Start(copyStartInfo);
                }
                _logger.LogInformation("Printed {Copies} copies of A4 invoice {InvoiceNumber}", copies, invoice.InvoiceNumber);
            }

            _logger.LogInformation(
                "A4 invoice {InvoiceNumber} sent to printer {Printer}",
                invoice.InvoiceNumber, printerName);

            TryDeleteFile(tempPath);
            return PrintResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "A4 print failed for invoice {Invoice}",
                invoice.InvoiceNumber);
            return PrintResult.Failure(
                $"فشل إرسال الفاتورة للطابعة:\n{GetUserFriendlyError(ex)}");
        }
    }

    // ═══════════════════════════════════════════════
    // PRINT THERMAL
    // ═══════════════════════════════════════════════
    public PrintResult PrintThermal(InvoicePrintDto invoice)
    {
        try
        {
            var printerName = GetThermalPrinterName();

            if (string.IsNullOrWhiteSpace(printerName))
            {
                return PrintResult.Failure(
                    "لم يتم تحديد الطابعة الحرارية بعد.\n" +
                    "يرجى الذهاب إلى الإعدادات ← إعداد الطباعة وتحديد الطابعة الحرارية.");
            }

            var escPosCodePage = GetEscPosCodePage();
            var escPosData = _thermalGenerator.GenerateEscPosCommands(invoice, escPosCodePage);

            SendRawToPrinter(printerName, escPosData);

            var copies = _settingsRepo.GetInt("PrintCopies", 1);
            if (copies > 1)
            {
                for (int i = 1; i < copies; i++)
                {
                    WaitMilliseconds(500);
                    SendRawToPrinter(printerName, escPosData);
                }
                _logger.LogInformation("Printed {Copies} copies of thermal receipt {InvoiceNumber}", copies, invoice.InvoiceNumber);
            }

            _logger.LogInformation(
                "Thermal receipt {InvoiceNumber} printed to {Printer}",
                invoice.InvoiceNumber, printerName);

            return PrintResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Thermal print failed for invoice {Invoice}",
                invoice.InvoiceNumber);
            return PrintResult.Failure(
                $"فشلت طباعة الإيصال الحراري:\n{GetUserFriendlyError(ex)}");
        }
    }

    // ═══════════════════════════════════════════════
    // SAVE PDF
    // ═══════════════════════════════════════════════
    public PrintResult SavePdf(InvoicePrintDto invoice, string filePath)
    {
        try
        {
            var pdfBytes = GeneratePdfBytes(invoice);
            File.WriteAllBytes(filePath, pdfBytes);

            _logger.LogInformation("PDF saved to {Path}", filePath);
            return PrintResult.Success(filePath);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to save PDF for invoice {Invoice}",
                invoice.InvoiceNumber);
            return PrintResult.Failure(
                $"تعذر حفظ ملف PDF:\n{GetUserFriendlyError(ex)}");
        }
    }

    // ═══════════════════════════════════════════════
    // GENERATE A4 PDF BYTES
    // ═══════════════════════════════════════════════
    public Result<byte[]> GenerateA4PdfBytes(InvoicePrintDto invoice)
    {
        try
        {
            var document = new A4InvoiceDocument(invoice);
            var bytes = document.GeneratePdf();
            return Result<byte[]>.Success(bytes);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate PDF for invoice {Invoice}", invoice.InvoiceNumber);
            return Result<byte[]>.Failure("فشل في إنشاء ملف PDF");
        }
    }

    // ─── Private Helpers ──────────────────────────

    private byte[] GeneratePdfBytes(InvoicePrintDto invoice)
    {
        var document = new A4InvoiceDocument(invoice);
        return document.GeneratePdf();
    }

    /// <summary>
    /// Gets the ESC/POS code page from settings (default 1256 for Arabic Windows).
    /// </summary>
    protected virtual int GetEscPosCodePage()
    {
        var codePageStr = _settingsRepo.GetString("EscPosCodePage", "1256");
        if (int.TryParse(codePageStr, out var codePage) && codePage > 0 && codePage <= 65535)
            return codePage;
        return 1256;
    }

    /// <summary>
    /// Gets the A4 printer name. 
    /// Override this method to read from settings repository.
    /// </summary>
    protected virtual string? GetA4PrinterName()
    {
        var printerName = _settingsRepo.GetString("A4PrinterName");
        if (!string.IsNullOrWhiteSpace(printerName))
            return printerName;
        // Fallback to system default
        return System.Drawing.Printing.PrinterSettings.InstalledPrinters
            .Cast<string>()
            .FirstOrDefault();
    }

    /// <summary>
    /// Gets the thermal printer name.
    /// Override this method to read from settings repository.
    /// </summary>
    protected virtual string? GetThermalPrinterName()
    {
        var printerName = _settingsRepo.GetString("ThermalPrinterName");
        if (!string.IsNullOrWhiteSpace(printerName))
            return printerName;
        // Fallback to system default
        return System.Drawing.Printing.PrinterSettings.InstalledPrinters
            .Cast<string>()
            .FirstOrDefault();
    }

    /// <summary>
    /// Sends raw bytes directly to printer bypassing Windows GDI.
    /// Required for ESC/POS commands.
    /// </summary>
    private static void SendRawToPrinter(string printerName, byte[] data)
    {
        var docInfo = new DOCINFOA
        {
            pDocName = "Thermal Receipt",
            pDataType = "RAW"
        };

        var handle = OpenPrinter(printerName, out var printerHandle, IntPtr.Zero);

        if (!handle)
            throw new PrinterException(
                $"لا يمكن الاتصال بالطابعة الحرارية '{printerName}'");

        try
        {
            StartDocPrinter(printerHandle, 1, ref docInfo);
            StartPagePrinter(printerHandle);

            var gcHandle = GCHandle.Alloc(data, GCHandleType.Pinned);
            WritePrinter(printerHandle, gcHandle.AddrOfPinnedObject(),
                data.Length, out _);
            gcHandle.Free();

            EndPagePrinter(printerHandle);
            EndDocPrinter(printerHandle);
        }
        finally
        {
            ClosePrinter(printerHandle);
        }
    }

    private static string GetUserFriendlyError(Exception ex) => ex switch
    {
        UnauthorizedAccessException => "ليس لديك صلاحية الوصول للطابعة.",
        PrinterException pe => pe.Message,
        _ when ex.Message.Contains("printer", StringComparison.OrdinalIgnoreCase)
            => "الطابعة غير متصلة أو لا تستجيب.",
        _ => "حدث خطأ غير متوقع. يرجى إعادة المحاولة."
    };

    /// <summary>
    /// حذف الملف المؤقت بعد إرسال الطباعة بأفضل جهد متزامن.
    /// نعيد المحاولة عند فشل الحذف (IOException) بحد أقصى 3 محاولات بفاصل 250ms
    /// لأن عملية الطباعة عبر shell قد تُبقي الملف مفتوحاً لحظات — بلا تجميد طويل للواجهة.
    /// </summary>
    private static void TryDeleteFile(string path)
    {
        for (int attempt = 0; attempt < 3; attempt++)
        {
            try
            {
                if (File.Exists(path))
                    File.Delete(path);
                return;
            }
            catch (IOException)
            {
                if (attempt < 2)
                    WaitMilliseconds(250);
            }
            catch
            {
                return; /* Best-effort cleanup */
            }
        }
    }

    // ─── Synchronous wait (P/Invoke) for multi-copy printing ─────────

    [DllImport("kernel32.dll")]
    private static extern void Sleep(uint dwMilliseconds);

    /// <summary>
    /// انتظار متزامن بين النسخ المتعددة (500ms) بديلاً عن المؤقّت غير المتزامن السابق.
    /// </summary>
    private static void WaitMilliseconds(uint milliseconds) => Sleep(milliseconds);

    // ─── Win32 API for raw printer access ─────────

    [DllImport("winspool.Drv", EntryPoint = "OpenPrinterA", SetLastError = true)]
    private static extern bool OpenPrinter(string pPrinterName,
        out IntPtr phPrinter, IntPtr pDefault);

    [DllImport("winspool.Drv", SetLastError = true)]
    private static extern bool ClosePrinter(IntPtr hPrinter);

    [DllImport("winspool.Drv", SetLastError = true)]
    private static extern bool StartDocPrinter(IntPtr hPrinter,
        int level, ref DOCINFOA pDocInfo);

    [DllImport("winspool.Drv", SetLastError = true)]
    private static extern bool EndDocPrinter(IntPtr hPrinter);

    [DllImport("winspool.Drv", SetLastError = true)]
    private static extern bool StartPagePrinter(IntPtr hPrinter);

    [DllImport("winspool.Drv", SetLastError = true)]
    private static extern bool EndPagePrinter(IntPtr hPrinter);

    [DllImport("winspool.Drv", SetLastError = true)]
    private static extern bool WritePrinter(IntPtr hPrinter, IntPtr pBytes,
        int dwCount, out int dwWritten);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
    private struct DOCINFOA
    {
        [MarshalAs(UnmanagedType.LPStr)] public string pDocName;
        [MarshalAs(UnmanagedType.LPStr)] public string? pOutputFile;
        [MarshalAs(UnmanagedType.LPStr)] public string pDataType;
    }
}
