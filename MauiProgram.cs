using FluformApp;
using FluformApp.Services.Auth;
using FluformApp.Services.Profile;
using FluformApp.ViewModels.Auth;
using FluformApp.ViewModels.Profile;
using FluformApp.Views;
using Refit;
using FluformApp.Views.Auth;
using FluformApp.Views.Profile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        
        builder.Services.AddRefitClient<IAuthApi>()
            .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://fluform-api-dev.matavi.dev/api"));

        builder.Services.AddRefitClient<IProfileApi>()
            .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://fluform-api-dev.matavi.dev/api"));

       
        builder.Services.AddSingleton<AuthClient>();
        builder.Services.AddTransient<ProfileClient>();

        //ViewModel
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<ProfileViewModel>();
        builder.Services.AddTransient<RegisterViewModel>();

        builder.Services.AddTransient<RegisterPage>();
        builder.Services.AddTransient<ProfilePage>();
        builder.Services.AddRefitClient<IAuthApi>()
    .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://fluform-api-dev.matavi.dev/api"));
        

        return builder.Build();
    }
}
