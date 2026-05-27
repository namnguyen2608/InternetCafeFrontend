using CyberCafe.Client.Models;

namespace CyberCafe.Client.Services;

public interface IAccountService
{
    Task<UserDto?> GetCurrentUserAsync();
    Task<IEnumerable<UserDto>> GetAllUsersAsync();
    Task<UserDto?> GetUserByIdAsync(int id);
    Task<TopUpResponse> TopUpAsync(TopUpRequest request);
    Task FetchAndUpdateBalanceAsync();
}
