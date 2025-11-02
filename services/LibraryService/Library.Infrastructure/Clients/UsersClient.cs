using System.Net.Http.Headers;
using System.Net.Http.Json;
using Library.Application.DTOs;
using Library.Application.Interfaces;

namespace Library.Infrastructure.Clients;

public class UsersClient : IUsersClient
{
    private readonly HttpClient _http;

    public UsersClient(IHttpClientFactory factory)
    {
        _http = factory.CreateClient("UsersService");
    }

    public async Task<UserInfoResponse?> GetCurrentUserAsync(string jwt, CancellationToken cancellationToken = default)
    {
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwt);

        return await _http.GetFromJsonAsync<UserInfoResponse>("me", cancellationToken);
    }
}
