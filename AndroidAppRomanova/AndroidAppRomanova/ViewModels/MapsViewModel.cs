using AndroidAppRomanova.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Globalization;
using System.Threading.Tasks;

namespace AndroidAppRomanova.ViewModels;

public partial class MapsViewModel : ViewModelBase
{
    [ObservableProperty] private bool coordinatesMode;
    [ObservableProperty] private string address = "";
    [ObservableProperty] private string latitude = "";
    [ObservableProperty] private string longitude = "";
    [ObservableProperty] private string status = "Укажите адрес или координаты.";

    [RelayCommand]
    private void Search()
    {
        var maps = PlatformServices.Maps;
        if (maps == null)
        {
            Status = "Открытие карт доступно в Android-версии.";
            return;
        }

        if (CoordinatesMode)
        {
            if (!ReadCoordinates(out double lat, out double lon)) return;
            maps.SearchCoordinates(lat, lon);
            Status = $"Переданы координаты: {lat}, {lon}";
            return;
        }

        var query = Address.Trim();
        if (query.Length == 0)
        {
            Status = "Сначала введите адрес.";
            return;
        }

        maps.SearchAddress(query);
        Status = $"Открывается поиск: {query}";
    }

    [RelayCommand]
    private async Task StreetView()
    {
        var maps = PlatformServices.Maps;
        if (maps == null)
        {
            Status = "Просмотр улиц доступен в Android-версии.";
            return;
        }

        double lat;
        double lon;
        if (CoordinatesMode)
        {
            if (!ReadCoordinates(out lat, out lon)) return;
        }
        else
        {
            var query = Address.Trim();
            if (query.Length == 0)
            {
                Status = "Введите адрес для просмотра улиц.";
                return;
            }

            Status = "Ищу координаты адреса...";
            var point = await maps.FindCoordinatesAsync(query);
            if (point == null)
            {
                Status = "Не удалось определить координаты. Попробуйте указать адрес точнее.";
                return;
            }

            (lat, lon) = point.Value;
        }

        Status = $"Открывается панорама: {lat}, {lon}";
        maps.ShowStreetView(lat, lon);
    }

    private bool ReadCoordinates(out double lat, out double lon)
    {
        lat = lon = 0;
        var latValue = Latitude.Trim().Replace(',', '.');
        var lonValue = Longitude.Trim().Replace(',', '.');

        if (!double.TryParse(latValue, NumberStyles.Float, CultureInfo.InvariantCulture, out lat) ||
            !double.TryParse(lonValue, NumberStyles.Float, CultureInfo.InvariantCulture, out lon))
        {
            Status = "Проверьте формат широты и долготы.";
            return false;
        }

        if (lat is < -90 or > 90 || lon is < -180 or > 180)
        {
            Status = "Широта должна быть от -90 до 90, долгота — от -180 до 180.";
            return false;
        }

        return true;
    }
}