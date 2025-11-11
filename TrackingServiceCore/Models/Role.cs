namespace TrackingServiceCore.Models;

public class Role
{
    public int Id { get; set; }
    public string? Name { get; set; } 
    public string? Description { get; set; }

    // Navigation
    public virtual ICollection<UserRole>? UserRoles { get; set; }
    
}