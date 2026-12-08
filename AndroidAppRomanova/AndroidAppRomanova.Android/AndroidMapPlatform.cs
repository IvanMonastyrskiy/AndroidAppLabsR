using AndroidAppRomanova.Services;
using System;
using System.Globalization;
using System.Threading.Tasks;

namespace AndroidAppRomanova.Android;

public sealed class AndroidMapPlatform : IMapPlatform
{
    private readonly global::Android.App.Activity _activity;

    public AndroidMapPlatform(global::Android.App.Activity activity)
    {
        _activity = activity;
    }

    public void SearchAddress(string address)
    {
        var encoded = Uri.EscapeDataString(address);
        var uri = global::Android.Net.Uri.Parse("geo:0,0?q=" + encoded);
        _activity.StartActivity(new global::Android.Content.Intent(
            global::Android.Content.Intent.ActionView, uri));
    }

    public void SearchCoordinates(double latitude, double longitude)
    {
        string query = string.Format(CultureInfo.InvariantCulture,
            "geo:{0},{1}?z=15", latitude, longitude);
        var uri = global::Android.Net.Uri.Parse(query);
        _activity.StartActivity(new global::Android.Content.Intent(
            global::Android.Content.Intent.ActionView, uri));
    }

    public void ShowStreetView(double latitude, double longitude)
    {
        string point = string.Format(CultureInfo.InvariantCulture,
            "{0},{1}", latitude, longitude);
        var streetUri = global::Android.Net.Uri.Parse("google.streetview:cbll=" + point);
        var intent = new global::Android.Content.Intent(
            global::Android.Content.Intent.ActionView, streetUri);
        intent.SetPackage("com.google.android.apps.maps");

        try
        {
            _activity.StartActivity(intent);
        }
        catch (global::Android.Content.ActivityNotFoundException)
        {
            var browserUri = global::Android.Net.Uri.Parse(
                "https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=" + point);
            _activity.StartActivity(new global::Android.Content.Intent(
                global::Android.Content.Intent.ActionView, browserUri));
        }
    }

#pragma warning disable CA1422
    public Task<(double Latitude, double Longitude)?> FindCoordinatesAsync(string address)
    {
        return Task.Run<(double Latitude, double Longitude)?>(() =>
        {
            try
            {
                if (!global::Android.Locations.Geocoder.IsPresent)
                    return null;

                var geocoder = new global::Android.Locations.Geocoder(
                    _activity, Java.Util.Locale.Default!);
                var found = geocoder.GetFromLocationName(address, 1);

                if (found == null || found.Count == 0)
                    return null;

                return (found[0].Latitude, found[0].Longitude);
            }
            catch
            {
                return null;
            }
        });
    }
#pragma warning restore CA1422
}