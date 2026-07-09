using System;

namespace NelerOluyor.Models.Entities;

public class BannedIp
{
    public Guid Id { get; set; }
    public string IpAddress { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
