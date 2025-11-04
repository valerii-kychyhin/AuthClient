using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FluformApp.Models.Profile;
using FluformApp.Services.Profile;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using Refit;
using System.Threading.Tasks;

namespace FluformApp.ViewModels.Profile;

public partial class ProfileViewModel : ObservableObject
{
    private readonly ProfileClient _profileClient;

    [ObservableProperty] private string name;
    [ObservableProperty] private string surname;
    [ObservableProperty] private string email;
    [ObservableProperty] private bool isBusy;

    public IAsyncRelayCommand LoadProfileCommand { get; }
    public IAsyncRelayCommand UpdateProfileCommand { get; }
    public IRelayCommand LogoutCommand { get; }

    private async Task LoadProfileAsync()
    {
        if (IsBusy) return;
        IsBusy = true;

        try
        {
            var profile = await _profileClient.GetProfileAsync();
            if (profile != null)
            {
                Name = profile.name;
                Surname = profile.surname;
                Email = profile.email;
            }
        }
        catch (ApiException apiEx)
        {
            await ApiErrorHandler.HandleApiExceptionAsync(apiEx);
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert("Error", ex.Message, "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private readonly IServiceProvider _services;

    public ProfileViewModel(ProfileClient profileClient, IServiceProvider services)
    {
        _profileClient = profileClient;
        _services = services;

        LoadProfileCommand = new AsyncRelayCommand(LoadProfileAsync);
        UpdateProfileCommand = new AsyncRelayCommand(UpdateProfileAsync);
        LogoutCommand = new RelayCommand(Logout);

        _ = LoadProfileAsync();
    }

    private async Task UpdateProfileAsync()
    {
        if (IsBusy) return;
        IsBusy = true;

        try
        {
            var updated = await _profileClient.UpdateProfileAsync(new UpdateProfileRequest
            {
                name = Name,
                surname = Surname
            });

            Name = updated.name;
            Surname = updated.surname;

            await Application.Current.MainPage.DisplayAlert("Success", "Profile updated successfully!", "OK");
        }
        catch (System.Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert("Error", $"Failed to update profile: {ex.Message}", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void Logout()
    {
        Preferences.Remove("auth_token");
        Preferences.Remove("token_type");

        var authApi = _services.GetRequiredService<FluformApp.Services.Auth.IAuthApi>();
        var profileApi = _services.GetRequiredService<FluformApp.Services.Profile.IProfileApi>();
        var authClient = new FluformApp.Services.Auth.AuthClient(authApi);

        // Создаём LoginViewModel
        var loginViewModel = _services.GetRequiredService<FluformApp.ViewModels.Auth.LoginViewModel>();

        var registerPage = new Views.Auth.RegisterPage(
            new ViewModels.Auth.RegisterViewModel(authClient, profileApi, loginViewModel)
        );

        Application.Current.MainPage = new NavigationPage(registerPage);
    }

}