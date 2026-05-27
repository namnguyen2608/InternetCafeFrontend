using System.Security.Claims;
using Blazored.LocalStorage;
using CyberCafe.Client.Services;
using Microsoft.AspNetCore.Components.Authorization;

namespace CyberCafe.Client.Auth;

/// <summary>
/// Custom AuthenticationStateProvider đọc JWT từ LocalStorage,
/// giải mã claims và thông báo trạng thái đăng nhập cho toàn ứng dụng.
/// </summary>
public class CustomAuthStateProvider : AuthenticationStateProvider
{
    private const string TokenKey = "authToken";

    private readonly ILocalStorageService _localStorage;
    private readonly UserStateService _userState;

    // Trạng thái anonymous dùng chung (tránh tạo mới nhiều lần)
    private static readonly AuthenticationState Anonymous =
        new(new ClaimsPrincipal(new ClaimsIdentity()));

    public CustomAuthStateProvider(
        ILocalStorageService localStorage,
        UserStateService userState)
    {
        _localStorage = localStorage;
        _userState = userState;
    }

    /// <summary>
    /// Được Blazor gọi để lấy trạng thái auth hiện tại.
    /// </summary>
    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        string? token;
        try
        {
            token = await _localStorage.GetItemAsync<string>(TokenKey);
        }
        catch
        {
            return Anonymous;
        }

        if (string.IsNullOrWhiteSpace(token))
            return Anonymous;

        // Kiểm tra token hết hạn
        if (JwtParser.IsTokenExpired(token))
        {
            await _localStorage.RemoveItemAsync(TokenKey);
            _userState.SetUser(null);
            return Anonymous;
        }

        var identity = BuildIdentity(token);
        return new AuthenticationState(new ClaimsPrincipal(identity));
    }

    /// <summary>
    /// Lưu token vào LocalStorage và thông báo đăng nhập thành công.
    /// </summary>
    public async Task MarkUserAsAuthenticated(string token)
    {
        await _localStorage.SetItemAsync(TokenKey, token);

        var identity = BuildIdentity(token);
        var user = new ClaimsPrincipal(identity);

        // Cập nhật UserStateService (để NavBar hiển thị tên & balance)
        _userState.SetUser(new AppUser
        {
            UserId   = JwtParser.GetUserId(token),
            Username = JwtParser.GetUsername(token),
            Role     = JwtParser.GetRole(token)
        });

        NotifyAuthenticationStateChanged(
            Task.FromResult(new AuthenticationState(user)));
    }

    /// <summary>
    /// Xóa token và thông báo đăng xuất.
    /// </summary>
    public async Task MarkUserAsLoggedOut()
    {
        await _localStorage.RemoveItemAsync(TokenKey);
        _userState.SetUser(null);
        NotifyAuthenticationStateChanged(Task.FromResult(Anonymous));
    }

    /// <summary>
    /// Lấy token hiện tại từ LocalStorage (dùng bởi HttpMessageHandler).
    /// </summary>
    public async Task<string?> GetTokenAsync()
        => await _localStorage.GetItemAsync<string>(TokenKey);

    // ── Helpers ──────────────────────────────────────────────────────────────

    private static ClaimsIdentity BuildIdentity(string token)
    {
        var claims = JwtParser.ParseClaimsFromJwt(token);
        return new ClaimsIdentity(claims, "jwt");
    }
}
