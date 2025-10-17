namespace ConsoleAppHuggingFaceAi.Services;

public interface IOllamaClient
{
    Task<string?> GenerateTextAsync(string prompt, CancellationToken cancellationToken = default);
}


