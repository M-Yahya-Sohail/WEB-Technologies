namespace Project.Services;

public class NotificationMessage
{
    public string Title { get; set; } = "";

    public string Message { get; set; } = "";

    public string ActionUrl { get; set; } = "";

    public DateTime CreatedAtUtc { get; set; }
}