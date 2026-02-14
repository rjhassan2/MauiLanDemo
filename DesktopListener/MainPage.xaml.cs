namespace DesktopListener;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using System.Net;

public partial class MainPage : ContentPage
{
    private LanServer? _server;

    public MainPage()
    {
        InitializeComponent();

        // Start Kestrel server
        _server = new LanServer(OnNumberReceived, OnConnectionChanged);
        _server.Start();
    }

    // Called by server when a new number arrives
    private void OnNumberReceived(int number)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            NumberLabel.Text = number.ToString("D6"); // show as 6-digit number
        });
    }

    // Called by server when connection state changes
    private void OnConnectionChanged(bool connected)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            StatusLight.Fill = connected ? Colors.Green : Colors.Red;
        });
    }
}

