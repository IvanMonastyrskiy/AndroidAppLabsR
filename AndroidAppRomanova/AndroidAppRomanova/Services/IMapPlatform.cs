using System.Threading.Tasks;

namespace AndroidAppRomanova.Services;

public interface IMapPlatform
{
    void SearchAddress(string address);
    void SearchCoordinates(double latitude, double longitude);
    void ShowStreetView(double latitude, double longitude);
    Task<(double Latitude, double Longitude)?> FindCoordinatesAsync(string address);
}