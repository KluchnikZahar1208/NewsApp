using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using NewsApp.Application.Interfaces;
using NewsApp.Domain.Enums;

namespace NewsApp.Infrastructure.Services
{
    public class OllamaTranslationService : ITranslationService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public OllamaTranslationService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _baseUrl = config["OLLAMA_URL"] ?? "http://ollama:11434";

            if (!_baseUrl.StartsWith("http"))
                _baseUrl = "http://" + _baseUrl;

            _httpClient.BaseAddress = new Uri(_baseUrl);
        }

        public async Task<(string Title, string Subtitle, string Content)> TranslateWithOllamaAsync(
            string title, string subtitle, string text, AvailableLanguages targetLang)
        {
            var prompt = $$"""
                You are a translation engine. Translate the following fields into {{targetLang}}.
                Return ONLY a valid JSON object — without explanations or markdown.

                {
                    "title": "{{title}}",
                    "subtitle": "{{subtitle}}",
                    "content": "{{text}}"
                }
                """;

            var requestBody = new
            {
                model = "llama3.1",
                prompt = prompt,
                stream = false
            };

            var json = JsonSerializer.Serialize(requestBody);

            try
            {
                var response = await _httpClient.PostAsync("/api/generate",
                    new StringContent(json, Encoding.UTF8, "application/json"));

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    Console.WriteLine("⚠️ Ollama endpoint not found (404). Returning original text.");
                    return (title, subtitle, text);
                }

                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(result);
                var content = doc.RootElement.GetProperty("response").GetString();

                var translated = JsonSerializer.Deserialize<TranslatedNews>(content ?? "{}", new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return translated != null
                    ? (translated.Title, translated.Subtitle, translated.Content)
                    : (title, subtitle, text);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Translation failed: {ex.Message}");
                return (title, subtitle, text);
            }
        }

        private record TranslatedNews(string Title, string Subtitle, string Content);
    }
}