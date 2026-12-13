using AsyncJsonApplication;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Threading;

internal static class Program
{
    private static readonly HttpClient SharedClient = new()
    {
        BaseAddress = new Uri("https://jsonplaceholder.typicode.com/"),
        Timeout = TimeSpan.FromSeconds(15)
    };

    private static async Task Main(string[] args)
    {
        using var userCts = new CancellationTokenSource();

        Console.CancelKeyPress += (_, eventArgs) =>
        {
            // Prevent immediate process kill so async cleanup/cancellation can run.
            eventArgs.Cancel = true;
            Console.WriteLine("\nCancellation requested (Ctrl+C). Stopping request...");
            userCts.Cancel();
        };

        // Combine user cancellation (Ctrl+C) with a request timeout.
        using var requestCts = CancellationTokenSource.CreateLinkedTokenSource(userCts.Token);
        requestCts.CancelAfter(TimeSpan.FromSeconds(5));

        try
        {
            TodoItem? todo = await GetTodoByIdAsync(SharedClient, todoId: 3, requestCts.Token);

            if (todo is not null)
            {
                Console.WriteLine($"[{todo.Id}] {todo.Title} (Completed: {todo.Completed}, User: {todo.UserId})");
            }
            else
            {
                Console.WriteLine("No todo item returned.");
            }
        }
        catch (OperationCanceledException) when (userCts.IsCancellationRequested)
        {
            Console.WriteLine("Operation canceled by user.");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Request timed out before completing.");
        }
        catch (HttpRequestException e)
        {
            Console.WriteLine($"Request failed: {e.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }

    }

    private static async Task<TodoItem?> GetTodoByIdAsync(
        HttpClient client,
        int todoId,
        CancellationToken cancellationToken = default)
    {
        return await client.GetFromJsonAsync<TodoItem>($"todos/{todoId}", cancellationToken);
    }
}
