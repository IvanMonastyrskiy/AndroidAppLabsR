using AndroidAppRomanova.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AndroidAppRomanova.ViewModels;

public partial class NotificationsViewModel : NotifyViewModelBase
{
    private const string ExpandedMessage =
        "Это пример уведомления с большим текстом. На Android пользователь может раскрыть его, " +
        "потянув уведомление вниз, и прочитать сообщение полностью. Такой формат подходит " +
        "для подробных напоминаний и описаний событий.";

    [ObservableProperty]
    private string title = "Уведомление";

    [ObservableProperty]
    private string message = "Проверьте новые сообщения.";

    private string CurrentTitle =>
        string.IsNullOrWhiteSpace(Title) ? "Уведомление" : Title.Trim();

    private string CurrentMessage =>
        string.IsNullOrWhiteSpace(Message) ? "Нет текста" : Message.Trim();

    private INotificationService? GetNotificationService()
    {
        var service = PlatformServices.Notifications;
        if (service == null)
        {
            ShowNotification("Недоступно", "Системные уведомления доступны в Android-версии.");
            return null;
        }

        if (!service.RequestPermissionIfNeeded())
        {
            ShowNotification("Требуется разрешение",
                "Разрешите приложению отправлять уведомления и повторите действие.");
            return null;
        }

        return service;
    }

    [RelayCommand]
    private void ShowBasic() => GetNotificationService()?.ShowBasic(CurrentTitle, CurrentMessage);

    [RelayCommand]
    private void ShowActions() => GetNotificationService()?.ShowActions(CurrentTitle, CurrentMessage);

    [RelayCommand]
    private void ShowExpandedText() =>
        GetNotificationService()?.ShowExpandedText(CurrentTitle, ExpandedMessage);

    [RelayCommand]
    private void ShowPicture() => GetNotificationService()?.ShowPicture(CurrentTitle, CurrentMessage);

    [RelayCommand]
    private void ShowInbox() =>
        GetNotificationService()?.ShowInbox("Входящие сообщения", new[]
        {
            "Анна: отправила файл",
            "Игорь: встречаемся после пары",
            "Преподаватель: проверьте задание",
            "Система: резервное копирование завершено"
        });

    [RelayCommand]
    private void ClearAll() => PlatformServices.Notifications?.ClearAll();
}