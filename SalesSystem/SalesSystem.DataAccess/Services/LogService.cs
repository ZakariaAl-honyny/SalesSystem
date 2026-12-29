using System;
using System.Linq;
using Microsoft.Extensions.Logging;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Services;
using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.Models;

namespace SalesSystem.DataAccess.Services;

/// <summary>
/// Stores client logs in the database via IUnitOfWork.
/// Also forwards critical logs to Serilog on the server side.
/// </summary>
public class LogService : ILogService
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<LogService> _logger;

    public LogService(IUnitOfWork uow, ILogger<LogService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public Result CreateLog(
        string logLevel,
        string message,
        string? exception,
        string? stackTrace,
        string? source,
        string? context,
        int? userId,
        string? machineName)
    {
        try
        {
            var level = logLevel switch
            {
                "Info" => (byte)1,
                "Warning" => (byte)2,
                "Error" => (byte)3,
                "Fatal" => (byte)4,
                _ => (byte)2
            };

            var log = SystemLog.Create(level, message, source, exception,
                actionName: context, ipAddress: null, userId: userId);
            _uow.SystemLogs.Add(log);
            _uow.SaveChanges();

            // Also log to Serilog on server side for visibility
            if (logLevel == "Error" || logLevel == "Fatal")
            {
                _logger.LogError("Client Log [{Source}]: {Message} | Context: {Context} | Machine: {Machine}",
                    source, message, context, machineName);
            }
            else
            {
                _logger.LogWarning("Client Log [{Source}]: {Message} | Context: {Context} | Machine: {Machine}",
                    source, message, context, machineName);
            }

            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to store client log");
            return Result.Failure("فشل تخزين السجل");
        }
    }

    public Result<PagedResult<SystemLogDto>> QueryLogs(
        int? level, string? source, string? search,
        DateTime? from, DateTime? to,
        int page, int pageSize)
    {
        try
        {
            var (items, totalCount) = _uow.SystemLogs.GetAll(level, source, search, from, to, page, pageSize);
            var dtos = items.Select(x => new SystemLogDto(
                x.Id,
                x.Level,
                x.Message,
                x.Exception,
                x.Source,
                x.ActionName,
                x.IpAddress,
                x.UserId,
                x.User?.UserName,
                x.CreatedAt)).ToList();

            return Result<PagedResult<SystemLogDto>>.Success(
                new PagedResult<SystemLogDto> { Items = dtos, TotalCount = totalCount, Page = page, PageSize = pageSize });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to query system logs");
            return Result<PagedResult<SystemLogDto>>.Failure("حدث خطأ أثناء استعلام سجلات النظام");
        }
    }
}
