using Microsoft.Win32;
using NewsAPI.Domain.Interfaces;

namespace NewsAPI.Infra.Settings;

public class RegeditManager : IRegeditManager
{
    private string _apiKey = String.Empty;
    private string _apiAddress = String.Empty;
    private const string RegistryBasePath = @"Software\NewsAPI";
    

    public string GetAPIKey()
    {
        CheckUpdateRegistry();
        return _apiKey;
    }

    public string GetAPIAddress()
    {
        CheckUpdateRegistry();
        return _apiAddress;
    }

    private void CheckUpdateRegistry()
    {
        try
        {
            using RegistryKey key = Registry.CurrentUser.OpenSubKey(RegistryBasePath, false);

            if (key != null)
            {
                var apiKeyValue = key.GetValue("APIKey")?.ToString();
                var apiAddressValue =  key.GetValue("APIAddress")?.ToString();

                if ((apiKeyValue != null) && (apiKeyValue != _apiKey))
                    _apiKey = apiKeyValue;
                
                if ((apiAddressValue != null) && (apiAddressValue != _apiAddress))
                    _apiAddress = apiAddressValue;
            }
        }
        catch (Exception e)
        {
            throw new Exception($"Error occured: {e.Message}", e); 
        }
    }
}