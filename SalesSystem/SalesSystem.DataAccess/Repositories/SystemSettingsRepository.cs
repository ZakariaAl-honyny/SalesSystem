using System.Collections.Concurrent;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using SalesSystem.Business.Interfaces.Repositories;
using SalesSystem.Models;
using SalesSystem.DataAccess;

namespace SalesSystem.DataAccess.Repositories;

public class SystemSettingsRepository : ISystemSettingsRepository
{
    private readonly SalesDbContext _context;
    private readonly IMemoryCache _cache;
    private readonly ILogger<SystemSettingsRepository> _logger;

    private static readonly ConcurrentDictionary<string, byte> _cachedKeys = new();
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);

    public SystemSettingsRepository(
        SalesDbContext context,
        IMemoryCache cache,
        ILogger<SystemSettingsRepository> logger)
    {
        _context = context;
        _cache = cache;
        _logger = logger;
    }

    public string? GetString(string key, string? defaultValue = null)
    {
        var cacheKey = $"sys:{key}";
        return _cache.GetOrCreate(cacheKey, entry =>
        {
            _cachedKeys.TryAdd(cacheKey, 0);
            entry.SlidingExpiration = CacheDuration;

            var setting = _context.SystemSettings
                .AsNoTracking()
                .FirstOrDefault(s => s.SettingKey == key);

            return setting?.SettingValue ?? defaultValue;
        });
    }

    public void SetString(string key, string value, string? category = null, int? userId = null)
    {
        var setting = _context.SystemSettings
            .FirstOrDefault(s => s.SettingKey == key);

        if (setting != null)
        {
            setting.UpdateValue(value);
        }
        else
        {
            var newSetting = SystemSetting.Create(key, value, category: category ?? "General");
            _context.SystemSettings.Add(newSetting);
        }

        // Cache invalidation — caller is responsible for SaveChanges via IUnitOfWork
        InvalidateCacheSync(key);
        _logger.LogInformation("SystemSetting {Key} updated to {Value}", key, value);
    }

    public bool GetBool(string key, bool defaultValue = false)
    {
        var raw = GetString(key, null);
        if (raw == null)
            return defaultValue;

        if (bool.TryParse(raw, out var result))
            return result;

        _logger.LogWarning("Failed to parse SystemSetting '{Key}' value '{Value}' as bool. Using default '{Default}'.",
            key, raw, defaultValue);
        return defaultValue;
    }

    public int GetInt(string key, int defaultValue = 0)
    {
        var raw = GetString(key, null);
        if (raw == null)
            return defaultValue;

        if (int.TryParse(raw, out var result))
            return result;

        _logger.LogWarning("Failed to parse SystemSetting '{Key}' value '{Value}' as int. Using default '{Default}'.",
            key, raw, defaultValue);
        return defaultValue;
    }

    public decimal GetDecimal(string key, decimal defaultValue = 0m)
    {
        var raw = GetString(key, null);
        if (raw == null)
            return defaultValue;

        if (decimal.TryParse(raw, out var result))
            return result;

        _logger.LogWarning("Failed to parse SystemSetting '{Key}' value '{Value}' as decimal. Using default '{Default}'.",
            key, raw, defaultValue);
        return defaultValue;
    }

    public Dictionary<string, string> GetAllSystemSettings()
    {
        return _context.SystemSettings
            .AsNoTracking()
            .Select(s => new { s.SettingKey, s.SettingValue })
            .ToDictionary(s => s.SettingKey, s => s.SettingValue);
    }

    public void SetBatchSystemSettings(Dictionary<string, string> settings)
    {
        foreach (var kvp in settings)
        {
            var setting = _context.SystemSettings
                .FirstOrDefault(s => s.SettingKey == kvp.Key);

            if (setting != null)
            {
                setting.UpdateValue(kvp.Value);
            }
            else
            {
                var newSetting = SystemSetting.Create(kvp.Key, kvp.Value);
                _context.SystemSettings.Add(newSetting);
            }
        }

        // NO SaveChanges here — caller is responsible via IUnitOfWork (RULE-024)
        InvalidateCacheSync();
        _logger.LogInformation("Batch prepared {Count} SystemSettings for save", settings.Count);
    }

    /// <summary>
    /// Invalidates the in-memory cache for the given key, or all SystemSettings keys if key is null.
    /// </summary>
    public void InvalidateCache(string? key = null)
    {
        InvalidateCacheSync(key);
    }

    private void InvalidateCacheSync(string? key = null)
    {
        if (key != null)
        {
            var cacheKey = $"sys:{key}";
            _cache.Remove(cacheKey);
            _cachedKeys.TryRemove(cacheKey, out _);
        }
        else
        {
            foreach (var k in _cachedKeys.Keys)
                _cache.Remove(k);
            _cachedKeys.Clear();
        }
    }
}
