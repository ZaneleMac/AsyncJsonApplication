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
   git clone https://github.com/ZaneleMac/AsyncJsonApplication.git
   cd AsyncJsonApplication
<<<<<<< HEAD
=======

## Explaination of When Async is Useful and When It Is Not Useful

Asynchronous programming  is most useful when a program spends time waiting on external I/O-bound work—such as calling a web API, reading or writing files, or querying a database—because it releases the current thread while waiting instead of blocking it, allowing applications to stay responsive, cancel or time out in-flight work cleanly with a CancellationToken, and run independent operations concurrently (such as with Task.WhenAll). By contrast, it is usually unnecessary for purely in-memory or CPU-bound work (like simple calculations, string formatting, or sorting small local collections), trivial pass-through methods that simply return an existing Task without needing extra try/catch or using logic, or small single-user scripts where brief blocking has no real impact on responsiveness, throughput, or cancellation.
>>>>>>> a1ab1668d1c0dd111be2888beef487b18bc0a27f
