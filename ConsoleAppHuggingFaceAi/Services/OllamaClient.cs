using System.Text;
using ConsoleAppHuggingFaceAi.Models;
using Newtonsoft.Json;

namespace ConsoleAppHuggingFaceAi.Services;

public class OllamaClient : IOllamaClient
{
    private readonly HttpClient _httpClient;
    private readonly string _apiUrl;
    private readonly string _modelName;

    public OllamaClient(string apiUrl = "http://localhost:11434/api/generate", string modelName = "phi3")
    {
        _apiUrl = apiUrl;
        _modelName = modelName;
        _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromMinutes(5)
        };
    }

    public async Task<string?> GenerateTextAsync(string prompt, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(prompt))
        {
            throw new ArgumentException("Prompt не може бути порожнім", nameof(prompt));
        }

        try
        {
            var request = new OllamaRequest(_modelName, prompt, stream: false);
            var jsonRequest = JsonConvert.SerializeObject(request);
            var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(_apiUrl, content, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                throw new HttpRequestException(
                    $"Помилка HTTP {response.StatusCode}. Деталі: {errorContent}");
            }

            var jsonResponse = await response.Content.ReadAsStringAsync(cancellationToken);
            var result = JsonConvert.DeserializeObject<OllamaResponse>(jsonResponse);

            return result?.Response;
        }
        catch (HttpRequestException)
        {
            throw;
        }
        catch (TaskCanceledException)
        {
            throw new TimeoutException("Перевищено час очікування відповіді від Ollama");
        }
        catch (Exception ex)
        {
            throw new Exception($"Помилка при генерації тексту: {ex.Message}", ex);
        }
    }

    public void Dispose()
    {
        _httpClient?.Dispose();
    }
}

