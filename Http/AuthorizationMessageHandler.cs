using CyberCafe.Client.Auth;
using Microsoft.AspNetCore.Components.Authorization;

namespace CyberCafe.Client.Http;

/// <summary>
/// DelegatingHandler tự động đính kèm "Authorization: Bearer {token}"
/// vào mọi request HTTP gửi tới backend API.
/// </summary>
public class AuthorizationMessageHandler : DelegatingHandler
{
    private readonly AuthenticationStateProvider _authStateProvider;

    public AuthorizationMessageHandler(AuthenticationStateProvider authStateProvider)
    {
        _authStateProvider = authStateProvider;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        // Chỉ inject nếu chưa có Authorization header
        if (!request.Headers.Contains("Authorization"))
        {
            var token = await GetTokenAsync();
            if (!string.IsNullOrWhiteSpace(token))
            {
                request.Headers.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
        }

        return await base.SendAsync(request, cancellationToken);
    }

    private async Task<string?> GetTokenAsync()
    {
        if (_authStateProvider is CustomAuthStateProvider provider)
            return await provider.GetTokenAsync();

        return null;
    }
}
