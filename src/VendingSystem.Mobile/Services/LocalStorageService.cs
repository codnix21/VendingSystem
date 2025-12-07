namespace VendingSystem.Mobile.Services;

public class LocalStorageService : ILocalStorageService
{
    public void SetString(string key, string value)
    {
        Preferences.Set(key, value);
    }

    public string? GetString(string key)
    {
        return Preferences.Get(key, (string?)null);
    }

    public void Remove(string key)
    {
        Preferences.Remove(key);
    }

    public void Clear()
    {
        Preferences.Clear();
    }
}

