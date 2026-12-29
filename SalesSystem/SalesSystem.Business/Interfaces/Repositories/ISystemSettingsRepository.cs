namespace SalesSystem.Business.Interfaces.Repositories;

public interface ISystemSettingsRepository
{
    string? GetString(string key, string? defaultValue = null);
    void SetString(string key, string value, string? category = null, int? userId = null);

    /// <summary>
    /// Reads a boolean setting with safe parsing. Logs a warning on parse failure and returns defaultValue.
    /// </summary>
    bool GetBool(string key, bool defaultValue = false);

    /// <summary>
    /// Reads an integer setting with safe parsing. Logs a warning on parse failure and returns defaultValue.
    /// </summary>
    int GetInt(string key, int defaultValue = 0);

    /// <summary>
    /// Reads a decimal setting with safe parsing. Logs a warning on parse failure and returns defaultValue.
    /// </summary>
    decimal GetDecimal(string key, decimal defaultValue = 0m);

    /// <summary>
    /// Gets ALL system settings as a key-value dictionary.
    /// </summary>
    Dictionary<string, string> GetAllSystemSettings();

    /// <summary>
    /// Batch updates multiple system settings and persists changes.
    /// </summary>
    void SetBatchSystemSettings(Dictionary<string, string> settings);

    /// <summary>
    /// Invalidates the in-memory cache for the given key, or all SystemSettings keys if key is null.
    /// </summary>
    void InvalidateCache(string? key = null);
}
