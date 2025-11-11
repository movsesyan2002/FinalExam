using System.Text.Json;
using TrackingServiceCore.Enums;

namespace TrackingService.Middleware;

public class StatusFlowMiddleware : IMiddleware
{
    // Define allowed order
    private static readonly ShipmentStatus[] Order =
    {
        ShipmentStatus.Created,
        ShipmentStatus.Accepted,
        ShipmentStatus.InTransit,
        ShipmentStatus.OutForDelivery,
        ShipmentStatus.Delivered
    };

    
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        if (context.Request.Path.StartsWithSegments("/api/statusupdate")
            && context.Request.Method == HttpMethods.Post)
        {
            context.Request.EnableBuffering();

            using var reader = new StreamReader(context.Request.Body, leaveOpen: true);
            var json = await reader.ReadToEndAsync();
            context.Request.Body.Position = 0;

            if (!string.IsNullOrWhiteSpace(json))
            {
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("status", out var statusProp))
                    context.Items["RequestedStatus"] = statusProp.GetString();
            }
        }

        await next(context);
    }
    

    // Helper for service layer:
    public static bool IsValidProgress(ShipmentStatus current, ShipmentStatus next)
    {
        var i = Array.IndexOf(Order, current);
        var j = Array.IndexOf(Order, next);
        return j >= i && j <= i + 1; // allow same or next step; forbid skipping backwards
    }
}