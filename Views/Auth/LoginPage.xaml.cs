using FluformApp.ViewModels.Auth;
using Microsoft.Maui.Controls;

namespace FluformApp.Views.Auth;

public partial class LoginPage : ContentPage
{
    public LoginPage(LoginViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}