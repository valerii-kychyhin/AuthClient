using FluformApp.ViewModels.Profile;
using Microsoft.Maui.Controls;

namespace FluformApp.Views.Profile;

public partial class ProfilePage : ContentPage
{
    public ProfilePage(ProfileViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
