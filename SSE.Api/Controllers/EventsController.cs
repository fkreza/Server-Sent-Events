using Microsoft.AspNetCore.Mvc;

namespace SSE.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly ILogger<EventsController> _logger;

    public EventsController(ILogger<EventsController> logger)
    {
        _logger = logger;
    }

    [HttpGet("stream")]
    public async Task StreamEvents(CancellationToken cancellationToken)
    {
        Response.Headers["Content-Type"] = "text/event-stream";
        Response.Headers["Cache-Control"] = "no-cache";
        Response.Headers["Connection"] = "keep-alive";
        Response.Headers["X-Accel-Buffering"] = "no";

        try
        {
            var counter = 0;
            while (!cancellationToken.IsCancellationRequested)
            {
                var data = new
                {
                    Id = counter++,
                    Message = $"Event number {counter}",
                    Timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    Data = new { Value = Random.Shared.Next(1, 100) }
                };

                var jsonData = System.Text.Json.JsonSerializer.Serialize(data);
                var eventData = $"id: {counter}\ndata: {jsonData}\n\n";

                await Response.WriteAsync(eventData, cancellationToken);
                await Response.Body.FlushAsync(cancellationToken);

                _logger.LogInformation("Sent event {EventId}", counter);

                // Wait 2 seconds before sending next event
                await Task.Delay(2000, cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Client disconnected");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in SSE stream");
        }
    }

    [HttpGet("stream/custom")]
    public async Task StreamCustomEvents([FromQuery] int interval = 1000, CancellationToken cancellationToken = default)
    {
        Response.Headers["Content-Type"] = "text/event-stream";
        Response.Headers["Cache-Control"] = "no-cache";
        Response.Headers["Connection"] = "keep-alive";
        Response.Headers["X-Accel-Buffering"] = "no";

        try
        {
            var counter = 0;
            while (!cancellationToken.IsCancellationRequested)
            {
                var eventType = counter % 3 == 0 ? "notification" : counter % 3 == 1 ? "update" : "message";

                var data = new
                {
                    Type = eventType,
                    Id = counter++,
                    Content = $"This is a {eventType} event",
                    Timestamp = DateTime.Now,
                    Priority = counter % 5 == 0 ? "high" : "normal"
                };

                var jsonData = System.Text.Json.JsonSerializer.Serialize(data);
                var eventData = $"event: {eventType}\nid: {counter}\ndata: {jsonData}\n\n";

                await Response.WriteAsync(eventData, cancellationToken);
                await Response.Body.FlushAsync(cancellationToken);

                await Task.Delay(interval, cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Client disconnected from custom stream");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in custom SSE stream");
        }
    }
}

