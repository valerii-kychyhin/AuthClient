using System.Net.Http.Headers;
using System.Threading.Tasks;
using FluformApp.Models.Profile;
using FluformApp.Services.Auth;

namespace FluformApp.Services.Profile;

public class ProfileClient
{
    private readonly IProfileApi _api;
    private readonly string _bearerToken;

    public ProfileClient(IProfileApi api, string bearerToken)
    {
        _api = api;
        _bearerToken = bearerToken;
    }

    private void AddAuthHeader(HttpClient client)
    {
        if (!string.IsNullOrEmpty(_bearerToken))
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _bearerToken);
    }

    public async Task<ClientResourceData> GetProfileAsync()
    {
        var response = await _api.ShowProfile($"Bearer {_bearerToken}");
        return response.data;
    }

    public async Task<ClientResourceData> UpdateProfileAsync(UpdateProfileRequest request)
    {
        var response = await _api.UpdateProfile($"Bearer {_bearerToken}", request);
        return response.data;
    }

    // Методы для передачи в Logout (если нужно создать новый AuthClient)
    public IProfileApi GetProfileApi() => _api;
    public AuthClient GetAuthClient() => new AuthClient(null!); // Передать IAuthApi при необходимости
}