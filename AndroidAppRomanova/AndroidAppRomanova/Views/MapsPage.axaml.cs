using AndroidAppRomanova.ViewModels;
using Avalonia.Controls;

namespace AndroidAppRomanova.Views;

public partial class MapsPage : UserControl
{
    public MapsPage()
    {
        InitializeComponent();
        DataContext = new MapsViewModel();
    }
}