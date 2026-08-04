namespace NelerOluyor.Shared.Constants;

/// <summary>
/// Outbox event tiplerini sabit olarak tanımlar.
/// SignalREventDispatcher ve diğer dispatcher'larda magic string kullanımını önler.
/// </summary>
public static class EventTypes
{
    public const string NewComment = "NewComment";
    public const string ReactionUpdated = "ReactionUpdated";
    public const string NewNotification = "NewNotification";
}
