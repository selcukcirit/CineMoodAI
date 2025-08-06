using CineMoodAI.Application.DTO;
using CineMoodAI.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CineMoodAI.Infrastructure.Service
{
    public class OpenAIService : IAIService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _model;

        public OpenAIService(IConfiguration configuration)
        {
            _httpClient = new HttpClient();
            _apiKey = configuration["OpenAI:ApiKey"]
                ?? throw new ArgumentNullException("OpenAI:ApiKey not found");
            _model = configuration["OpenAI:Model"] ?? "gpt-4o";
        }

        public async Task<RecommendationResponse> GetRecommendationAsync(string mood)
        {
            var prompt = $"Sen sinema konusunda uzmanlaşmış yapay zeka destekli bir film öneri asistanısın. " +
               $"'{mood}' ruh hâlindeki bir kullanıcıya 1 film öner. Yanıtı Türkçe ver. " +
               $"Sadece şu şekilde bir JSON object formatında geri dönüş yap: {{\"title\": \"filmin adı\", \"genre\": \"filmin türü\", \"description\": \"istenilen duygu durumuna neden uyduğunu anlatan kısa açıklama\"}}";

            var requestBody = new
            {
                model = _model,
                messages = new[]
                {
                    new { role = "system", content = "Sen Türkçe konuşan bir film öneri asistanısın." },
                    new { role = "user", content = prompt }
                },
                temperature = 1.0
            };


            var jsonRequest = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

            _httpClient.DefaultRequestHeaders.Authorization =
              new AuthenticationHeaderValue("Bearer", _apiKey);

            var response = await _httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);
            response.EnsureSuccessStatusCode();

            var responseBody = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(responseBody);

            var messageContent = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            // JSON'ı direkt RecommendationResponse objesine çevir
            var recommendation = JsonSerializer.Deserialize<RecommendationResponse>(messageContent!, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return recommendation ?? new RecommendationResponse
            {
                Title = "Film bulunamadı",
                Genre = "",
                Description = ""
            };
        }
    }
}
