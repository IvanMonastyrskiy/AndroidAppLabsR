using System.Collections.Generic;

namespace AndroidAppRomanova.Services;

public interface INotificationService
{
    bool RequestPermissionIfNeeded();
    void ShowBasic(string title, string message);
    void ShowActions(string title, string message);
    void ShowExpandedText(string title, string message);
    void ShowPicture(string title, string message);
    void ShowInbox(string title, IReadOnlyList<string> messages);
    void ClearAll();
}

public static class PlatformServices
{
    public static INotificationService? Notifications { get; set; }
    public static IMapPlatform? Maps { get; set; }
}