using System.Windows;
using System.Windows.Threading;
using SportMaster.Models;
using SportMaster.Services;

namespace SportMaster;

public partial class AuthPage : Window
{
    private readonly AuthService _authService = new();
    private readonly DispatcherTimer _lockTimer;
    private string? _captchaValue;
    private bool _captchaRequired;
    private DateTime _lockUntilUtc;

    public AuthPage()
    {
        InitializeComponent();
        _lockTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _lockTimer.Tick += LockTimer_Tick;
    }

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        if (IsLocked())
        {
            StatusText.Text = $"Подождите {GetRemainingLockSeconds()} с.";
            return;
        }

        var login = LoginBox.Text.Trim();
        var password = PasswordBox.Password;

        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
        {
            StatusText.Text = "Введите логин и пароль.";
            return;
        }

        if (_captchaRequired)
        {
            var enteredCaptcha = CaptchaBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(enteredCaptcha) ||
                !string.Equals(enteredCaptcha, _captchaValue, StringComparison.OrdinalIgnoreCase))
            {
                StatusText.Text = "Капча введена неверно.";
                _captchaValue = CaptchaService.GenerateCaptcha(CaptchaCanvas);
                CaptchaBox.Clear();
                StartLock();
                return;
            }
        }

        try
        {
            var user = _authService.Authenticate(login, password);
            if (user is null)
            {
                StatusText.Text = "Неверный логин или пароль.";
                _captchaRequired = true;
                CaptchaPanel.Visibility = Visibility.Visible;
                _captchaValue = CaptchaService.GenerateCaptcha(CaptchaCanvas);
                CaptchaBox.Clear();
                StartLock();
                return;
            }

            OpenMainWindow(user);
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Ошибка подключения к базе данных: {ex.Message}";
        }
    }

    private void GuestButton_Click(object sender, RoutedEventArgs e)
    {
        OpenMainWindow(AppUser.Guest);
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void GuestLink_Click(object sender, RoutedEventArgs e)
    {
        OpenMainWindow(AppUser.Guest);
    }

    private void OpenMainWindow(AppUser user)
    {
        var window = new MainWindow(user);
        window.Show();
        Close();
    }

    private void StartLock()
    {
        _lockUntilUtc = DateTime.UtcNow.AddSeconds(10);
        LoginButton.IsEnabled = false;
        LoginBox.IsEnabled = false;
        PasswordBox.IsEnabled = false;
        CaptchaBox.IsEnabled = false;
        _lockTimer.Start();
    }

    private bool IsLocked() => DateTime.UtcNow < _lockUntilUtc;

    private int GetRemainingLockSeconds()
    {
        var remaining = _lockUntilUtc - DateTime.UtcNow;
        return Math.Max(1, (int)Math.Ceiling(remaining.TotalSeconds));
    }

    private void LockTimer_Tick(object? sender, EventArgs e)
    {
        if (IsLocked())
        {
            StatusText.Text = $"Подождите {GetRemainingLockSeconds()} с.";
            return;
        }

        _lockTimer.Stop();
        LoginButton.IsEnabled = true;
        LoginBox.IsEnabled = true;
        PasswordBox.IsEnabled = true;
        CaptchaBox.IsEnabled = true;
        StatusText.Text = _captchaRequired ? "Введите капчу и повторите вход." : string.Empty;
    }
}
