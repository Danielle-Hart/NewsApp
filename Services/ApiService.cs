using Newtonsoft.Json;
using NewsApp.Models;

namespace NewsApp.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient = new HttpClient();

        public async Task<Root?> GetNews(string categoryName)
        {
            string url = $"https://gnews.io/api/v4/top-headlines?category={categoryName.ToLower()}&lang=en&apikey=c48584fd6a71199cc472994ebc89ad4f";

            var response = await _httpClient.GetStringAsync(url);
            return JsonConvert.DeserializeObject<Root>(response);
        }
    }
}