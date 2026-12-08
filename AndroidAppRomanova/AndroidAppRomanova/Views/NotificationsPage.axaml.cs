using AndroidAppRomanova.ViewModels;
using Avalonia.Controls;

namespace AndroidAppRomanova.Views;

public partial class NotificationsPage : UserControl
{
    public NotificationsPage()
    {
        InitializeComponent();
        DataContext = new NotificationsViewModel();
    }
}