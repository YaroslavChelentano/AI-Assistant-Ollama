using Newtonsoft.Json;

namespace ConsoleAppHuggingFaceAi.Models;

public class OllamaRequest
{
    [JsonProperty("model")]
    public string Model { get; set; } = string.Empty;

    [JsonProperty("prompt")]
    public string Prompt { get; set; } = string.Empty;

    [JsonProperty("stream")]
    public bool Stream { get; set; }

    public OllamaRequest(string model, string prompt, bool stream = false)
    {
        Model = model;
        Prompt = prompt;
        Stream = stream;
    }
}


