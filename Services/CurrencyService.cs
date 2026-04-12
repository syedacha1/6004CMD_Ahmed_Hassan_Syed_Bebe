using System.Net.Http.Json;
using FinanceApp.Models;

namespace FinanceApp.Services
{
    public class CurrencyService
    {
        private readonly HttpClient _httpClient;
        private const string ApiUrl ="https://v6.exchangerate-api.com/v6/088a9f29aec8b6032f8cab3d/latest/GBP";

        public CurrencyService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<ExchangeRateResult> GetLatestRatesAsync()
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<ExchangeRateResult>(ApiUrl);
                return response;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"API Error: {ex.Message}");
                return null;
            }
        }
    }
}