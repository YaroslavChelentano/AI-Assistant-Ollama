using System.Text;

namespace ConsoleAppHuggingFaceAi.Services;

public class ConsoleUI
{
    private readonly IOllamaClient _ollamaClient;

    public ConsoleUI(IOllamaClient ollamaClient)
    {
        _ollamaClient = ollamaClient ?? throw new ArgumentNullException(nameof(ollamaClient));
    }

    public async Task RunAsync()
    {
        ConfigureConsole();
        ShowWelcomeMessage();

        while (true)
        {
            var prompt = GetUserInput();

            if (IsExitCommand(prompt))
            {
                ShowGoodbyeMessage();
                break;
            }

            await ProcessPromptAsync(prompt);
            ShowSeparator();
        }
    }

    private static void ConfigureConsole()
    {
        Console.OutputEncoding = Encoding.UTF8;
    }

    private static void ShowWelcomeMessage()
    {
        Console.WriteLine("╔═══════════════════════════════════════════════╗");
        Console.WriteLine("║   Генератор тексту з Ollama (phi3)           ║");
        Console.WriteLine("╚═══════════════════════════════════════════════╝");
        Console.WriteLine();
    }

    private static string? GetUserInput()
    {
        Console.Write("💬 Введіть ваш запит (або 'exit' для виходу): ");
        return Console.ReadLine();
    }

    private static bool IsExitCommand(string? input)
    {
        return string.IsNullOrWhiteSpace(input) || 
               input.Equals("exit", StringComparison.OrdinalIgnoreCase);
    }

    private static void ShowGoodbyeMessage()
    {
        Console.WriteLine("\n👋 До побачення!");
    }

    private async Task ProcessPromptAsync(string? prompt)
    {
        if (string.IsNullOrWhiteSpace(prompt))
        {
            return;
        }

        Console.WriteLine("\n⏳ Генерую відповідь...\n");

        try
        {
            var response = await _ollamaClient.GenerateTextAsync(prompt);

            if (!string.IsNullOrWhiteSpace(response))
            {
                Console.WriteLine($"🤖 Відповідь:\n{response}");
            }
            else
            {
                ShowError("Не вдалося отримати відповідь від моделі");
            }
        }
        catch (HttpRequestException ex)
        {
            ShowError($"Помилка з'єднання: {ex.Message}");
            ShowOllamaInstructions();
        }
        catch (TimeoutException ex)
        {
            ShowError(ex.Message);
        }
        catch (Exception ex)
        {
            ShowError($"Помилка: {ex.Message}");
        }
    }

    private static void ShowError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"❌ {message}");
        Console.ResetColor();
    }

    private static void ShowOllamaInstructions()
    {
        Console.WriteLine("\n💡 Переконайтеся, що:");
        Console.WriteLine("   1. Ollama запущена: ollama serve");
        Console.WriteLine("   2. Модель phi3 завантажена: ollama pull phi3");
    }

    private static void ShowSeparator()
    {
        Console.WriteLine("\n" + new string('─', 50) + "\n");
    }
}


