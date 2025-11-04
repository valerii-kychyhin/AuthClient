using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FluformApp.Models.Auth;
using FluformApp.Services.Auth;
using FluformApp.Services.Profile;
using Microsoft.Maui.Controls;
using Newtonsoft.Json;
using Refit;
using System;
using System.Threading.Tasks;

namespace FluformApp.ViewModels.Auth
{
    public partial class RegisterViewModel : ObservableObject
    {
        private readonly AuthClient _authClient;
        private readonly IProfileApi _profileApi;
        private readonly LoginViewModel _loginViewModel;

        public RegisterViewModel(AuthClient authClient, IProfileApi profileApi, LoginViewModel loginViewModel)
        {
            _authClient = authClient;
            _profileApi = profileApi;
            _loginViewModel = loginViewModel;
        }

        [ObservableProperty] private string firstName = string.Empty;
        [ObservableProperty] private string lastName = string.Empty;
        [ObservableProperty] private string email = string.Empty;
        [ObservableProperty] private string password = string.Empty;
        [ObservableProperty] private string passwordConfirmation = string.Empty;
        [ObservableProperty] private bool isBusy;

        [RelayCommand]
        private async Task RegisterAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;

                var request = new RegisterRequest
                {
                    name = FirstName,
                    surname = LastName,
                    email = Email,
                    password = Password,
                    password_confirmation = PasswordConfirmation
                };

                System.Diagnostics.Debug.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(request));

                await _authClient.RegisterAsync(request);

                await Application.Current.MainPage.DisplayAlert("Success", "Registration successful", "OK");

                // Переход на страницу логина с переданным LoginViewModel
                if (Application.Current.MainPage is NavigationPage nav)
                    await nav.PushAsync(new Views.Auth.LoginPage(_loginViewModel));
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

        [RelayCommand]
        private async Task CancelAsync()
        {
            // Возврат на LoginPage с переданным LoginViewModel
            if (Application.Current.MainPage is NavigationPage nav)
                await nav.PushAsync(new Views.Auth.LoginPage(_loginViewModel));
        }
    }
}