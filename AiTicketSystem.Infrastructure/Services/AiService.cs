using AiTicketSystem.Application.DTOs;
using AiTicketSystem.Application.Interfaces;

using Newtonsoft.Json;

using System.Text;

namespace AiTicketSystem.Infrastructure.Services;

public class AiService : IAiService
{
    private readonly IConfiguration _configuration;

    private readonly HttpClient _httpClient;

    public AiService(
        IConfiguration configuration,
        HttpClient httpClient)
    {
        _configuration = configuration;

        _httpClient = httpClient;
    }

    public async Task<AiTicketAnalysisResponse>
        AnalyzeTicketAsync(
            string title,
            string description)
    {
        var apiKey =
            _configuration["Groq:ApiKey"];

        var prompt =
$@"
Analyze this support ticket.

Title:
{title}

Description:
{description}

Return response ONLY in this JSON format:

{{
  ""summary"": ""short summary"",
  ""priority"": ""Low/Medium/High"",
  ""category"": ""category name""
}}
";

        var requestBody = new
        {
            model = "llama-3.3-70b-versatile",

            messages = new[]
            {
                new
                {
                    role = "user",

                    content = prompt
                }
            }
        };

        var json =
            JsonConvert.SerializeObject(
                requestBody);

        var request =
            new HttpRequestMessage(
                HttpMethod.Post,
                "https://api.groq.com/openai/v1/chat/completions");

        request.Headers.Add(
            "Authorization",
            $"Bearer {apiKey}");

        request.Content =
            new StringContent(
                json,
                Encoding.UTF8,
                "application/json");

        var response =
            await _httpClient.SendAsync(
                request);

        var responseContent =
            await response.Content
                .ReadAsStringAsync();

        dynamic result =
            JsonConvert.DeserializeObject(
                responseContent);

        string aiText =
            result.choices[0]
                .message.content
                .ToString();

        aiText = aiText
            .Replace("```json", "")
            .Replace("```", "")
            .Trim();

        try
        {
            var parsed =
                JsonConvert.DeserializeObject
                    <AiTicketAnalysisResponse>(
                        aiText);

            return parsed;
        }
        catch
        {
            return new AiTicketAnalysisResponse
            {
                Summary =
                    "AI could not summarize.",

                Priority = "Medium",

                Category = "General"
            };
        }
    }
}