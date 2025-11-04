using FluformApp.ViewModels.Auth;
using Microsoft.Maui.Controls;

namespace FluformApp.Views.Auth
{
    public partial class RegisterPage : ContentPage
    {
        public RegisterPage(RegisterViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
