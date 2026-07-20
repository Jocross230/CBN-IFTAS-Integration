/*using IFTASIntegration.Application.Command;
using IFTASIntegration.Interface;

namespace IFTASIntegration.Infrastructure.Service
{
    public class DemoBankApiClient : IBankApiClient
    {
        private readonly HttpClient _http;

        public DemoBankApiClient(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<ExternalBankTransactionDto>> FetchAsync(
            DateTime start, DateTime end)
        {
            var url =
                $"https://testbank.demo/api/transactions?start={start:yyyy-MM-dd}&end={end:yyyy-MM-dd}";

            return await _http.GetFromJsonAsync<List<ExternalBankTransactionDto>>(url)
                   ?? new();
        }

    }

}
*/