using System.Net.Http;

namespace AndroidSender;
public partial class MainPage : ContentPage
{
    private CancellationTokenSource? _cts;

    public MainPage()
    {
        InitializeComponent();
        SetDisconnected();
    }

    private void OnStartClicked(object sender, EventArgs e)
    {
        if (_cts != null) return;

        _cts = new CancellationTokenSource();
        StartSending(_cts.Token);
    }

    private void OnQuitClicked(object sender, EventArgs e)
    {
        _cts?.Cancel();
        _cts = null;

#if ANDROID
        Android.OS.Process.KillProcess(Android.OS.Process.MyPid());
#endif
    }

    private async void StartSending(CancellationToken token)
    {
        var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback =
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        };

        using var client = new HttpClient(handler);

        string serverUrl = "https://192.168.0.163:5001/number"; // change to your desktop IP
        var rng = new Random();

        while (!token.IsCancellationRequested)
        {
            bool success = false;
            int number = rng.Next(0, 999999);

            try
            {
                var content = new StringContent(number.ToString("D6"));
                var response = await client.PostAsync(serverUrl, content, token);
                success = response.IsSuccessStatusCode;
            }
            catch
            {
                success = false;
            }

            UpdateConnectionStatus(success);
            UpdateLastNumber(number);

            try
            {
                await Task.Delay(1000, token);
            }
            catch (TaskCanceledException)
            {
                break;
            }
        }

        SetDisconnected();
    }

    private void UpdateConnectionStatus(bool connected)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            StatusLight.Fill = connected ? Colors.Green : Colors.Red;
            StatusLabel.Text = connected ? "Connected" : "Disconnected";
        });
    }

    private void UpdateLastNumber(int number)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            NumberLabel.Text = number.ToString("D6");
        });
    }

    private void SetDisconnected()
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            StatusLight.Fill = Colors.Red;
            StatusLabel.Text = "Disconnected";
        });
    }
}
