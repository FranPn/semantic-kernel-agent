using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace SemanticKernelAgent.Services;

/// <summary>
/// Manages the multi-turn conversation with the AI agent.
/// Maintains a persistent ChatHistory so context is preserved across turns.
/// </summary>
public sealed class ChatService
{
    private readonly Kernel _kernel;
    private readonly IChatCompletionService _chat;
    private readonly ChatHistory _history;

    private static readonly OpenAIPromptExecutionSettings ExecutionSettings = new()
    {
        ToolCallBehavior = ToolCallBehavior.AutoInvokeKernelFunctions,
        Temperature = 0.7,
        MaxTokens = 1024,
    };

    public ChatService(Kernel kernel, string systemPrompt)
    {
        _kernel = kernel;
        _chat = kernel.GetRequiredService<IChatCompletionService>();
        _history = new ChatHistory(systemPrompt);
    }

    public int TurnCount => _history.Count(m => m.Role == AuthorRole.User);

    /// <summary>Sends a user message and returns the assistant reply.</summary>
    public async Task<string> SendAsync(string userMessage, CancellationToken ct = default)
    {
        _history.AddUserMessage(userMessage);

        ChatMessageContent response = await _chat.GetChatMessageContentAsync(
            _history,
            ExecutionSettings,
            _kernel,
            ct
        );

        string reply = response.Content ?? string.Empty;
        _history.AddAssistantMessage(reply);
        return reply;
    }

    /// <summary>Resets conversation while keeping the system prompt.</summary>
    public void Reset()
    {
        AuthorRole systemRole = AuthorRole.System;
        ChatMessageContent? systemMessage = _history.FirstOrDefault(m => m.Role == systemRole);

        _history.Clear();

        if (systemMessage is not null)
            _history.Add(systemMessage);
    }

    /// <summary>Returns a compact summary of the current conversation for display purposes.</summary>
    public IEnumerable<(string Role, string Content)> GetHistory() =>
        _history
            .Where(m => m.Role != AuthorRole.System)
            .Select(m => (m.Role.Label, m.Content ?? string.Empty));
}
