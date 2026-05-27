using System.Net.Http.Json;
using CyberCafe.Client.Models;

namespace CyberCafe.Client.Services;

public class AccountService : IAccountService
{
    private readonly HttpClient _http;
    private readonly UserStateService _userState;

    public AccountService(HttpClient http, UserStateService userState)
    {
        _http      = http;
        _userState = userState;
    }

    /// <summary>
    /// Lấy thông tin user hiện tại từ API (dùng UserId từ UserStateService).
    /// </summary>
    public async Task<UserDto?> GetCurrentUserAsync()
    {
        if (_userState.CurrentUser is null) return null;
        return await GetUserByIdAsync(_userState.CurrentUser.UserId);
    }

    /// <summary>
    /// Lấy danh sách tất cả user (Admin only).
    /// </summary>
    public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
    {
        try
        {
            return await _http.GetFromJsonAsync<IEnumerable<UserDto>>("api/account/users")
                   ?? Enumerable.Empty<UserDto>();
        }
        catch
        {
            return Enumerable.Empty<UserDto>();
        }
    }

    /// <summary>
    /// Lấy thông tin user theo ID.
    /// </summary>
    public async Task<UserDto?> GetUserByIdAsync(int id)
    {
        try
        {
            return await _http.GetFromJsonAsync<UserDto>($"api/account/users/{id}");
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Nạp tiền vào tài khoản user (Admin/Staff only).
    /// </summary>
    public async Task<TopUpResponse> TopUpAsync(TopUpRequest request)
    {
        var response = await _http.PostAsJsonAsync("api/account/topup", request);
        return await response.Content.ReadFromJsonAsync<TopUpResponse>()
               ?? new TopUpResponse { Success = false, Message = "Lỗi khi nạp tiền." };
    }

    /// <summary>
    /// Fetch balance từ API và cập nhật UserStateService (eager sau login).
    /// </summary>
    public async Task FetchAndUpdateBalanceAsync()
    {
        if (_userState.CurrentUser is null) return;

        var user = await GetUserByIdAsync(_userState.CurrentUser.UserId);
        if (user is not null)
            _userState.UpdateBalance(user.Balance);
    }
}
