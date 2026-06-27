using System.Windows;
using SportMaster.Models;

namespace SportMaster;

public partial class MainWindow : Window
{
    private readonly AppUser _user;

    public MainWindow(AppUser user)
    {
        _user = user;
        InitializeComponent();
        Loaded += MainWindow_Loaded;
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        UserText.Text = _user.UserId == 0
            ? "Гость"
            : $"{_user.FullName} | {_user.RoleName}";

        if (_user.RoleId == 0)
        {
            ContentFrame.Navigate(new GuestPage(_user));
            return;
        }

        if (_user.RoleId == 3)
        {
            ContentFrame.Navigate(new ClientPage(_user));
            return;
        }

        if (_user.RoleId == 2)
        {
            ContentFrame.Navigate(new ManagerPage(_user));
            return;
        }

        ContentFrame.Navigate(new AdminPage(_user));
    }

    public void ReturnToAuth()
    {
        var auth = new AuthPage();
        auth.Show();
        Close();
    }

    private void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        ReturnToAuth();
    }
}
