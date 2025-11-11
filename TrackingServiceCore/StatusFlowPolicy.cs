using TrackingServiceCore.Enums;

namespace TrackingServiceCore;

public static class StatusFlowPolicy
{
    // Define allowed order of statuses
    private static readonly ShipmentStatus[] Order =
    {
        ShipmentStatus.Created,
        ShipmentStatus.Accepted,
        ShipmentStatus.InTransit,
        ShipmentStatus.OutForDelivery,
        ShipmentStatus.Delivered
    };

    /// <summary>
    /// Validates if a transition from one status to another is logical.
    /// </summary>
    public static bool IsValidProgress(ShipmentStatus current, ShipmentStatus next)
    {
        var i = Array.IndexOf(Order, current);
        var j = Array.IndexOf(Order, next);

        // If either value is missing from the enum array, it's invalid
        if (i < 0 || j < 0) return false;

        // Allow same or one-step forward transitions
        return j >= i && j <= i + 1;
    }
}