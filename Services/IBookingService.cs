using CyberCafe.Client.Models;

namespace CyberCafe.Client.Services;

public interface IBookingService
{
    Task<SessionResponse> StartSessionAsync(StartSessionRequest request);
    Task<SessionResponse> EndSessionAsync(EndSessionRequest request);
}
