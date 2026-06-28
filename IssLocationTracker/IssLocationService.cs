using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace IssLocationTracker
{
    public class IssLocationService
    {
        private readonly HttpClient _httpClient;
        private const string ApiUrl = "https://api.wheretheiss.at/v1/satellites/25544";

        public IssLocationService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<IssLocation?> GetCurrentLocationAsync()
        {
            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(ApiUrl);
                response.EnsureSuccessStatusCode();

                string jsonResponse = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<IssLocation>(jsonResponse);
            }
            catch (Exception)
            {
                // Returns null safely if the internet disconnects or API fails
                return null;
            }
        }
    }
}