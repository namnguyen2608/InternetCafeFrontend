using System.Net.Http.Json;
using CyberCafe.Client.Auth;
using CyberCafe.Client.Models;
using Microsoft.AspNetCore.Components.Authorization;

namespace CyberCafe.Client.Services;

public class AuthService : IAuthService
{
    private readonly HttpClient _http;
    private readonly AuthenticationStateProvider _authStateProvider;
    private readonly IAccountService _accountService;

    public AuthService(
        HttpClient http,
        AuthenticationStateProvider authStateProvider,
        IAccountService accountService)
    {
        _http              = http;
        _authStateProvider = authStateProvider;
        _accountService    = accountService;
    }

    /// <summary>
    /// Đăng nhập: gọi API, lưu token, fetch balance ngay lập tức.
    /// </summary>
    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        // Gửi request không có Authorization header (anonymous)
        var response = await _http.PostAsJsonAsync("api/auth/login", new
        {
            request.Username,
            request.Password
        });

        var result = await response.Content.ReadFromJsonAsync<AuthResponse>()
                     ?? new AuthResponse { Success = false, Message = "Phản hồi không hợp lệ từ server." };

        if (result.Success && !string.IsNullOrWhiteSpace(result.Token))
        {
            // Lưu token và cập nhật AuthState
            if (_authStateProvider is CustomAuthStateProvider provider)
                await provider.MarkUserAsAuthenticated(result.Token);

            // Eager-fetch balance
            await _accountService.FetchAndUpdateBalanceAsync();
        }

        return result;
    }

    /// <summary>
    /// Đăng ký tài khoản mới.
    /// </summary>
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        var response = await _http.PostAsJsonAsync("api/auth/register", new
        {
            request.Username,
            request.Password,
            request.Role
        });

        return await response.Content.ReadFromJsonAsync<AuthResponse>()
               ?? new AuthResponse { Success = false, Message = "Phản hồi không hợp lệ từ server." };
    }

    /// <summary>
    /// Đăng xuất: xóa token và xóa auth state.
    /// </summary>
    public async Task LogoutAsync()
    {
        if (_authStateProvider is CustomAuthStateProvider provider)
            await provider.MarkUserAsLoggedOut();
    }
}
