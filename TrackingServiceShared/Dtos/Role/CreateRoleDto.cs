namespace TrackingServiceShared.Dtos.Role;

public class CreateRoleDto
{
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
}