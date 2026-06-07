using Microsoft.SemanticKernel;
using SemanticKernelAgent.Plugins;
using SemanticKernelAgent.Services;

// ─── Configuration ────────────────────────────────────────────────────────────

string ollamaBaseUrl = Environment.GetEnvironmentVariable("OLLAMA_BASE_URL")
    ?? "http://localhost:11434";
string modelId = Environment.GetEnvironmentVariable("OLLAMA_MODEL") ?? "llama3.2";

// ─── Kernel setup ─────────────────────────────────────────────────────────────

IKernelBuilder builder = Kernel.CreateBuilder();

// Ollama exposes an OpenAI-compatible endpoint at /v1
builder.AddOpenAIChatCompletion(
    modelId: modelId,
    apiKey: "ollama",                              // Ollama ignores this value
    endpoint: new Uri($"{ollamaBaseUrl}/v1")
);

builder.Plugins.AddFromType<DateTimePlugin>("DateTime");
builder.Plugins.AddFromType<CalculatorPlugin>("Calculator");

Kernel kernel = builder.Build();

const string SystemPrompt =
    "You are a helpful AI assistant running locally via Ollama. " +
    "You have access to two tools: a DateTime plugin (for date and time queries) " +
    "and a Calculator plugin (for arithmetic operations). " +
    "Use these tools whenever the user asks about the current date/time or needs a calculation. " +
    "Be concise and accurate. If you are unsure, say so.";

var chatService = new ChatService(kernel, SystemPrompt);

// ─── UI helpers ───────────────────────────────────────────────────────────────

static void WriteColored(string text, ConsoleColor color, bool newline = true)
{
    Console.ForegroundColor = color;
    if (newline) Console.WriteLine(text); else Console.Write(text);
    Console.ResetColor();
}

static void PrintBanner(string model, string url)
{
    WriteColored("╔══════════════════════════════════════════════════════════╗", ConsoleColor.Cyan);
    WriteColored("║          Semantic Kernel Agent  ·  Ollama + llama3.2     ║", ConsoleColor.Cyan);
    WriteColored("╚══════════════════════════════════════════════════════════╝", ConsoleColor.Cyan);
    Console.WriteLine();
    WriteColored($"  Model : {model}", ConsoleColor.DarkGray);
    WriteColored($"  URL   : {url}", ConsoleColor.DarkGray);
    Console.WriteLine();
    Console.WriteLine("  Commands:");
    WriteColored("    /clear   — reset conversation history", ConsoleColor.DarkGray);
    WriteColored("    /history — show conversation so far", ConsoleColor.DarkGray);
    WriteColored("    /exit    — quit", ConsoleColor.DarkGray);
    Console.WriteLine();
    WriteColored("──────────────────────────────────────────────────────────────", ConsoleColor.DarkGray);
    Console.WriteLine();
}

static void PrintHistory(ChatService service)
{
    var turns = service.GetHistory().ToList();
    if (turns.Count == 0)
    {
        WriteColored("  (no conversation history yet)", ConsoleColor.DarkGray);
    }
    else
    {
        foreach ((string role, string content) in turns)
        {
            ConsoleColor color = role == "user" ? ConsoleColor.Green : ConsoleColor.Yellow;
            WriteColored($"  [{role.ToUpperInvariant()}] {content}", color);
        }
    }
    Console.WriteLine();
}

// ─── Main loop ────────────────────────────────────────────────────────────────

PrintBanner(modelId, ollamaBaseUrl);

while (true)
{
    WriteColored("You: ", ConsoleColor.Green, newline: false);

    string? input = Console.ReadLine()?.Trim();

    if (input is null) break;           // EOF (piped stdin or Ctrl+D)
    if (input.Length == 0) continue;

    switch (input.ToLowerInvariant())
    {
        case "/exit":
        case "exit":
        case "quit":
            Console.WriteLine();
            WriteColored("Goodbye!", ConsoleColor.Cyan);
            return;

        case "/clear":
            chatService.Reset();
            Console.WriteLine();
            WriteColored("  Conversation history cleared.", ConsoleColor.Yellow);
            Console.WriteLine();
            continue;

        case "/history":
            Console.WriteLine();
            PrintHistory(chatService);
            continue;
    }

    Console.WriteLine();
    WriteColored("Agent: ", ConsoleColor.Yellow, newline: false);

    try
    {
        string reply = await chatService.SendAsync(input);
        Console.WriteLine(reply);
    }
    catch (HttpRequestException ex)
    {
        WriteColored($"[Connection error] Could not reach Ollama at {ollamaBaseUrl}.", ConsoleColor.Red);
        WriteColored($"  Make sure Ollama is running: ollama serve", ConsoleColor.DarkRed);
        WriteColored($"  Details: {ex.Message}", ConsoleColor.DarkRed);
    }
    catch (Exception ex)
    {
        WriteColored($"[Error] {ex.Message}", ConsoleColor.Red);
    }

    Console.WriteLine();
}
