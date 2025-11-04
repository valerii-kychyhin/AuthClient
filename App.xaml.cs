using FluformApp.Views.Auth;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using FluformApp.Services.Profile;
using FluformApp.ViewModels.Profile;
using FluformApp.Views.Profile;
namespace FluformApp;

public partial class App : Application
{
    public App(IServiceProvider serviceProvider)
    {
        InitializeComponent();

        var token = Preferences.Get("auth_token", string.Empty);

        if (!string.IsNullOrEmpty(token))
        {
            var profileApi = serviceProvider.GetRequiredService<IProfileApi>();
            var profileClient = new ProfileClient(profileApi, token);

            var profileViewModel = new ProfileViewModel(profileClient, serviceProvider);
            var profilePage = new ProfilePage(profileViewModel);


            MainPage = new NavigationPage(profilePage);
        }
        else
        {
            var registerPage = serviceProvider.GetRequiredService<RegisterPage>();
            MainPage = new NavigationPage(registerPage);
        }
    }
}
