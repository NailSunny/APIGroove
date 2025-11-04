using APIGroove.Interfaces.SMS;

namespace APIGroove.Service.SMS_service
{
    public class TextbeltSmsService : ISmsService
    {
        private readonly HttpClient _httpClient;

        public TextbeltSmsService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> SendSmsAsync(string phoneNumber, string message)
        {
            var content = new FormUrlEncodedContent(new[]
            {
            new KeyValuePair<string, string>("phone", phoneNumber),
            new KeyValuePair<string, string>("message", message),
            new KeyValuePair<string, string>("key", "textbelt") // бесплатный API-ключ
        });

            var response = await _httpClient.PostAsync("https://textbelt.com/text", content);
            var result = await response.Content.ReadAsStringAsync();
            return result.Contains("\"success\": true");
        }
    }

}
