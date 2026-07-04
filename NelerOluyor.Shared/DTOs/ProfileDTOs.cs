namespace NelerOluyor.Shared.DTOs;

public class UserProfileDto
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public bool ReceiveNewsletter { get; set; }
    public bool ReceiveNotifications { get; set; }
}

public class UpdateUsernameRequest
{
    public string NewUsername { get; set; } = string.Empty;
}

public class UpdatePasswordRequest
{
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}

public class UpdateAvatarRequest
{
    public string AvatarUrl { get; set; } = string.Empty;
}
