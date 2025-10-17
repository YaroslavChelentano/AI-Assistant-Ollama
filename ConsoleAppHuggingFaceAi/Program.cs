using ConsoleAppHuggingFaceAi.Services;

namespace ConsoleAppHuggingFaceAi;

class Program
{
    static async Task Main(string[] args)
    {
        const string apiUrl = "http://localhost:11434/api/generate";
        const string modelName = "phi3";

        var ollamaClient = new OllamaClient(apiUrl, modelName);
        var consoleUI = new ConsoleUI(ollamaClient);

        await consoleUI.RunAsync();
    }
}
