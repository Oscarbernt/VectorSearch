# VectorSearch

A .NET 10 console application that provides an interactive chat interface powered by Ollama AI models.

## Description

This application creates a command-line chat interface that connects to a local Ollama instance and allows you to have conversations with AI models. The application uses streaming responses for real-time interaction and maintains chat history throughout the conversation.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Ollama](https://ollama.ai/) installed and running locally
- Ollama model `phi3:mini` pulled (or modify the code to use a different model)

## Setup

1. **Install Ollama**
   
   Download and install Ollama from [https://ollama.ai/](https://ollama.ai/)

2. **Pull the phi3:mini model**
   
   ```bash
   ollama pull phi3:mini
   ```

3. **Start Ollama**
   
   Ensure Ollama is running on `http://localhost:11434/`

4. **Restore dependencies**
   
   ```bash
   dotnet restore
   ```

## Running the Application

```bash
dotnet run
```

Once running, you can start chatting with the AI by typing your messages at the "You: " prompt.

## Dependencies

- **Microsoft.Extensions.AI** - Provides AI abstractions and interfaces
- **OllamaSharp** - Client library for interacting with Ollama

## Usage

1. Start the application
2. Type your message when prompted with "You: "
3. The AI will respond with streaming output
4. Continue the conversation - chat history is maintained throughout the session
5. Press `Ctrl+C` to exit

## Configuration

To use a different model, modify the model name in `Program.cs`:

```csharp
IChatClient chatClient =
    new OllamaApiClient(new Uri("http://localhost:11434/"), "your-model-name");
```

## License

This project is open source and available under the MIT License.
