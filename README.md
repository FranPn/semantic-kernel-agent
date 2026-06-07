# Semantic Kernel Agent

A terminal-based conversational AI agent built with **Microsoft Semantic Kernel** and **Ollama**, running the `llama3.2` model entirely on your local machine.

## Features

| Feature | Details |
|---|---|
| **Local LLM** | Ollama + `llama3.2` via OpenAI-compatible API |
| **Multi-turn chat** | Full conversation history across turns |
| **DateTime plugin** | Current date, time, UTC, day of week |
| **Calculator plugin** | Add, subtract, multiply, divide, power, square root, modulo, percentage |
| **Auto tool dispatch** | Semantic Kernel automatically invokes the right function |
| **Error handling** | Friendly messages when Ollama is unreachable |

## Project Structure

```
semantic-kernel-agent/
├── SemanticKernelAgent/
│   ├── Plugins/
│   │   ├── DateTimePlugin.cs      # Date & time kernel functions
│   │   └── CalculatorPlugin.cs    # Arithmetic kernel functions
│   ├── Services/
│   │   └── ChatService.cs         # Multi-turn conversation manager
│   ├── Program.cs                 # Entry point & chat loop
│   └── SemanticKernelAgent.csproj
├── .gitignore
└── README.md
```

## Prerequisites

| Requirement | Version | Notes |
|---|---|---|
| [.NET SDK](https://dotnet.microsoft.com/download) | 8.0+ | `dotnet --version` to verify |
| [Ollama](https://ollama.com) | Latest | Must be running locally |
| `llama3.2` model | — | Pull once with `ollama pull llama3.2` |

## Quick Start

### 1. Install Ollama and pull the model

```bash
# Install Ollama (Linux / macOS)
curl -fsSL https://ollama.com/install.sh | sh

# Pull the model (≈ 2 GB)
ollama pull llama3.2

# Start the Ollama server (if not already running as a service)
ollama serve
```

### 2. Clone and run

```bash
git clone <repo-url>
cd semantic-kernel-agent/SemanticKernelAgent

# Restore NuGet packages and run
dotnet run
```

> **Tip:** Run `dotnet add package Microsoft.SemanticKernel` without a version to always get the latest stable release, then update the version in the `.csproj` accordingly.

## Usage

```
╔══════════════════════════════════════════════════════════╗
║          Semantic Kernel Agent  ·  Ollama + llama3.2     ║
╚══════════════════════════════════════════════════════════╝

  Commands:
    /clear   — reset conversation history
    /history — show conversation so far
    /exit    — quit
```

### Example session

```
You: What day is it today?
Agent: Today is Saturday, June 07, 2025.

You: What is 1337 divided by 7?
Agent: 1337 divided by 7 is approximately 191.

You: And what's the square root of that result?
Agent: The square root of 191 is approximately 13.82.

You: /clear
  Conversation history cleared.
```

## Configuration

Two environment variables override the defaults:

| Variable | Default | Description |
|---|---|---|
| `OLLAMA_BASE_URL` | `http://localhost:11434` | Base URL of the Ollama server |
| `OLLAMA_MODEL` | `llama3.2` | Model name recognised by Ollama |

```bash
# Example: use a different model
OLLAMA_MODEL=llama3.1:8b dotnet run

# Example: remote Ollama instance
OLLAMA_BASE_URL=http://192.168.1.10:11434 dotnet run
```

## Plugin Reference

### DateTimePlugin

| Function | Description |
|---|---|
| `get_current_date` | Today's date (`Saturday, June 07, 2025`) |
| `get_current_time` | Current local time (`14:32:07`) |
| `get_current_datetime` | Date and time combined |
| `get_day_of_week` | Name of the day (`Saturday`) |
| `get_utc_datetime` | Current UTC date and time |

### CalculatorPlugin

| Function | Description |
|---|---|
| `add` | `a + b` |
| `subtract` | `a − b` |
| `multiply` | `a × b` |
| `divide` | `a ÷ b` (guards against division by zero) |
| `power` | `base ^ exponent` |
| `square_root` | `√number` (guards against negative input) |
| `modulo` | `a % b` |
| `percentage` | `(part / total) × 100` |

## Adding a New Plugin

1. Create `Plugins/MyPlugin.cs`:

```csharp
using System.ComponentModel;
using Microsoft.SemanticKernel;

namespace SemanticKernelAgent.Plugins;

public sealed class MyPlugin
{
    [KernelFunction("my_function")]
    [Description("Describe what this function does so the LLM knows when to call it.")]
    public string MyFunction([Description("Input description")] string input)
    {
        return $"Processed: {input}";
    }
}
```

2. Register it in `Program.cs`:

```csharp
builder.Plugins.AddFromType<MyPlugin>("MyPlugin");
```

That's it — Semantic Kernel handles the rest automatically.

## How It Works

```
User input
    │
    ▼
ChatService.SendAsync()
    │  adds message to ChatHistory
    ▼
IChatCompletionService (Ollama via OpenAI endpoint)
    │  model decides to call a kernel function
    ▼
Semantic Kernel auto-invokes the plugin function
    │  result is appended to the conversation
    ▼
Model generates a final natural-language reply
    │
    ▼
Console output
```

Semantic Kernel's `ToolCallBehavior.AutoInvokeKernelFunctions` handles the tool-call loop transparently — the model can chain multiple tool calls in a single turn if needed.

## License

MIT
