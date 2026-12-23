using System.Text;
using System.Text.Json;

namespace Emergency_R_S.Services
{
    public class GeminiAiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public GeminiAiService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _apiKey = config["Gemini:ApiKey"] ?? "";
        }

        public async Task<string?> GetFirstAidAdviceAsync(string description, string type, string level)
        {
            if (string.IsNullOrWhiteSpace(_apiKey))
                return "Error: API Key is empty";

            var prompt = $@"
You are an emergency first-aid and safety assistant.
A citizen just reported an emergency:
- Type: {type}
- Severity: {level}
- Description: ""{description}""

Provide 2 to 3 concise, clear, life-saving first-aid or safety steps the citizen should follow right now while waiting for the response team.
Write the response in the same language as the description (Arabic if the description is in Arabic, English if in English).
Keep it direct, bulleted or numbered, with no intro or outro.";

            var requestBody = new
            {
                contents = new[]
                {
                    new { parts = new[] { new { text = prompt } } }
                }
            };

            var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-3.5-flash-lite:generateContent?key={_apiKey}";
            var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.PostAsync(url, content);
                var jsonString = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Gemini API Error ({response.StatusCode}): {jsonString}");
                    return null;
                }

                using var doc = JsonDocument.Parse(jsonString);

                var advice = doc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString();

                return advice?.Trim();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Gemini Exception: {ex.Message}");
                return null;
            }
        }
        public async Task<string?> TranslateToArabicAsync(string text)
        {
            if (string.IsNullOrWhiteSpace(_apiKey) || string.IsNullOrWhiteSpace(text))
                return null;

            var prompt = $@"Translate the following emergency first-aid instructions into clear, natural Arabic. Keep the same numbering/formatting and return ONLY the Arabic translation without any intro or notes:

{text}";

            var requestBody = new
            {
                contents = new[]
                {
                    new { parts = new[] { new { text = prompt } } }
                }
            };

            var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-3.5-flash-lite:generateContent?key={_apiKey}";
            var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.PostAsync(url, content);
                if (!response.IsSuccessStatusCode) return null;

                var jsonString = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(jsonString);

                return doc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString()?
                    .Trim();
            }
            catch
            {
                return null;
            }
        }
    }
}