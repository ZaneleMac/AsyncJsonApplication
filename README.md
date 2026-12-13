# JSONPlaceholder Todo Console Client

A C# console application that fetches todo items from the public [JSONPlaceholder API](https://jsonplaceholder.typicode.com/) using a shared `HttpClient`, `async`/`await`, and cooperative cancellation (`CancellationToken`).

## Features

- **Asynchronous HTTP Requests**: Uses a single long-lived `HttpClient` instance with `GetFromJsonAsync` (`System.Net.Http.Json`) to fetch and deserialize JSON into a strongly typed C# `record` (`TodoItem`).
- **Network Failure Handling**: Catches `HttpRequestException` (and inspects HTTP status codes such as `404` or `500`) to handle unreachable hosts, connection drops, and failed HTTP responses cleanly.
- **Cancellation & Timeout Support**: Supports graceful cancellation via `Ctrl+C` (`Console.CancelKeyPress`) as well as per-request timeouts using linked `CancellationTokenSource` instances.
- **Clean Error Separation**: Distinguishes user-initiated cancellation (`Ctrl+C`) from request timeouts (`OperationCanceledException`).

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (.NET 8.0 or later recommended)
- Internet access to reach `https://jsonplaceholder.typicode.com`

## Setup and Running the App

1. **Clone the repository**:
   ```bash
   git clone [https://github.com/ZaneleMac/JsonPlaceholderTodoCli.git](https://github.com/ZaneleMac/JsonPlaceholderTodoCli.git)
   cd JsonPlaceholderTodoCli