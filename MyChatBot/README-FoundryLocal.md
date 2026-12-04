# Foundry Local — run a model inside your own app

[Foundry Local](https://learn.microsoft.com/azure/foundry-local/) is Microsoft's runtime for running models on your own machine.
Its **C# SDK** brings the native runtime along as a NuGet package, downloads the model and runs it **inside MyChatBot itself**.
No CLI, no Homebrew, no background service.

## 1. Add the packages

```bash
dotnet add MyChatBot package Microsoft.AI.Foundry.Local
```

```bash
dotnet add MyChatBot package Microsoft.Extensions.AI.OpenAI
```

The first runs the model; the second gives you `IChatClient` on top of the OpenAI SDK.
Foundry Local supports Windows (x64/ARM64), macOS (Apple Silicon) and Linux.

## 2. Download, load and serve a model

```csharp
using Microsoft.AI.Foundry.Local;
using Microsoft.Extensions.Logging.Abstractions;

await FoundryLocalManager.CreateAsync(
    new Configuration { AppName = "my-chatbot", Web = new Configuration.WebService { Urls = "http://127.0.0.1:5273" } },
    NullLogger.Instance);

var catalog = await FoundryLocalManager.Instance.GetCatalogAsync();
var model = await catalog.GetModelAsync("qwen2.5-0.5b") ?? throw new InvalidOperationException("Model not found.");

await model.DownloadAsync(percent => Console.Write($"\r{percent:0}%"));   // only the first time
await model.LoadAsync();
await FoundryLocalManager.Instance.StartWebServiceAsync();                // OpenAI-compatible API, inside your process
```

## 3. Connect with IChatClient

The web service speaks the OpenAI API, so it's the same code as for Azure AI Foundry:

```csharp
using System.ClientModel;
using Microsoft.Extensions.AI;
using OpenAI;

IChatClient client = new OpenAIClient(new ApiKeyCredential("local"), new OpenAIClientOptions { Endpoint = new Uri("http://127.0.0.1:5273/v1") })
    .GetChatClient(model.Id)
    .AsIChatClient();

var response = await client.GetResponseAsync("Hello! Who are you?");
Console.WriteLine(response.Text);
```

No real API key is needed locally, but the SDK requires one, hence `"local"`.
(The SDK also has its own `model.GetChatClientAsync()`, but that uses its own OpenAI types, not `IChatClient`.)

When you're done, `FoundryLocalManager.Instance.Dispose()` stops the web service and frees the memory.

## Models

`await catalog.ListModelsAsync()` lists them all (`model.Alias`, `model.Id`, `model.Info.FileSizeMb`, `model.Info.Task`). A few chat models:

| Alias | Size | Notes |
|---|---|---|
| `qwen3-0.6b` | 0.5 GB | smallest |
| `qwen2.5-0.5b` | 0.7 GB | quick to download, simple answers |
| `qwen2.5-1.5b` | 1.5 GB | noticeably better answers |
| `phi-4-mini` | 3.8 GB | Microsoft's own model |
| `qwen3-8b` | 6.1 GB | good, needs a decent machine |

Downloads are cached in `~/.<AppName>/cache` (here: `~/.my-chatbot`), so keep the same `AppName` to avoid downloading again.

## Troubleshooting

- **The first run takes a while:** the model is downloaded, then loaded into memory. The next runs are much faster.
- **`SelectedVariant` doesn't compile:** the SDK's own README sample is out of date. Use `model.Id` and `model.Info`.
- **Port 5273 is taken:** change `Urls` and the endpoint together.
- **`brew install foundrylocal` fails with a 404:** the standalone CLI can't be downloaded at the moment. You don't need it: the SDK above works without it.
