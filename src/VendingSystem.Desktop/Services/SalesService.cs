using VendingSystem.Desktop.Models;

namespace VendingSystem.Desktop.Services;

public class SalesService : ApiServiceBase
{
    public async Task<List<Sale>> GetSalesAsync(DateTime? startDate = null, DateTime? endDate = null)
    {
        try
        {
            if (_httpClient == null)
            {
                System.Diagnostics.Debug.WriteLine("ERROR: HttpClient is null in GetSalesAsync");
                return new List<Sale>();
            }

            var query = "api/sales";
            var parameters = new List<string>();
            
            if (startDate.HasValue)
                parameters.Add($"startDate={startDate.Value:yyyy-MM-dd}");
            if (endDate.HasValue)
                parameters.Add($"endDate={endDate.Value:yyyy-MM-dd}");
            
            if (parameters.Any())
                query += "?" + string.Join("&", parameters);
            
            System.Diagnostics.Debug.WriteLine($"GetSalesAsync: Calling {query}");
            var result = await GetListAsync<Sale>(query);
            System.Diagnostics.Debug.WriteLine($"GetSalesAsync: Got {result?.Count ?? 0} sales");
            return result ?? new List<Sale>();
        }
        catch (NullReferenceException nullEx)
        {
            System.Diagnostics.Debug.WriteLine($"NULL REFERENCE in GetSalesAsync: {nullEx.Message}\n{nullEx.StackTrace}");
            return new List<Sale>();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"ERROR in GetSalesAsync: {ex.Message}\n{ex.StackTrace}");
            return new List<Sale>();
        }
    }

    public async Task<List<SalesStatistics>> GetStatisticsAsync(int days = 10)
    {
        return await GetListAsync<SalesStatistics>($"api/sales/statistics?days={days}");
    }
}

