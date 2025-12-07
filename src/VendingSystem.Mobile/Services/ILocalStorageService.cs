namespace VendingSystem.Mobile.Services;

public interface ILocalStorageService
{
    void SetString(string key, string value);
    string? GetString(string key);
    void Remove(string key);
    void Clear();
}

