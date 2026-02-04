// See https://aka.ms/new-console-template for more information
using Microsoft.Extensions.AI;
using OllamaSharp;

Console.WriteLine("Hello, World!");

IChatClient chatClient =
    new OllamaApiClient(new Uri("http://localhost:11434/"), "phi3:mini");

List<ChatMessage> chatHistory = new();

while (true)
{
    Console.Write("You: ");
    string userInput = Console.ReadLine() ?? string.Empty;
    chatHistory.Add(new ChatMessage(ChatRole.User, userInput));

    Console.WriteLine("AI Response:");
    var response = string.Empty;
    await foreach (ChatResponseUpdate item in chatClient.GetStreamingResponseAsync(chatHistory))
    {
        Console.Write(item.Text);
        response += item.Text;
    }
    chatHistory.Add(new ChatMessage(ChatRole.Assistant, response));
    Console.WriteLine();
}