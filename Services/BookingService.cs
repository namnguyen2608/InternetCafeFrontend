using System.Net.Http.Json;
using CyberCafe.Client.Models;

namespace CyberCafe.Client.Services;

public class BookingService : IBookingService
{
    private readonly HttpClient _http;
    private readonly UserStateService _userState;

    public BookingService(HttpClient http, UserStateService userState)
    {
        _http      = http;
        _userState = userState;
    }

    /// <summary>
    /// Bắt đầu phiên chơi tại máy tính được chỉ định.
    /// </summary>
    public async Task<SessionResponse> StartSessionAsync(StartSessionRequest request)
    {
        var response = await _http.PostAsJsonAsync("api/booking/start", request);
        return await response.Content.ReadFromJsonAsync<SessionResponse>()
               ?? new SessionResponse { Success = false, Message = "Lỗi khi bắt đầu phiên." };
    }

    /// <summary>
    /// Kết thúc phiên chơi và cập nhật lại balance trong UI.
    /// </summary>
    public async Task<SessionResponse> EndSessionAsync(EndSessionRequest request)
    {
        var response = await _http.PostAsJsonAsync("api/booking/end", request);
        var result = await response.Content.ReadFromJsonAsync<SessionResponse>()
                     ?? new SessionResponse { Success = false, Message = "Lỗi khi kết thúc phiên." };

        // Cập nhật balance sau khi kết thúc phiên
        if (result.Success && result.CurrentBalance.HasValue)
            _userState.UpdateBalance(result.CurrentBalance.Value);

        return result;
    }
}
