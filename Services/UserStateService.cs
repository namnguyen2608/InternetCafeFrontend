using CyberCafe.Client.Auth;

namespace CyberCafe.Client.Services;

/// <summary>
/// Singleton service lưu thông tin AppUser đang đăng nhập trong bộ nhớ.
/// Cho phép NavBar và các component khác subscribe vào sự kiện thay đổi.
/// </summary>
public class UserStateService
{
    private AppUser? _currentUser;

    public AppUser? CurrentUser => _currentUser;
    public bool IsAuthenticated => _currentUser is not null;

    /// <summary>
    /// Sự kiện kích hoạt khi user đăng nhập, đăng xuất, hoặc balance thay đổi.
    /// </summary>
    public event Action? OnChange;

    public void SetUser(AppUser? user)
    {
        _currentUser = user;
        NotifyStateChanged();
    }

    /// <summary>
    /// Cập nhật balance sau khi fetch từ API (eager sau login).
    /// </summary>
    public void UpdateBalance(decimal balance)
    {
        if (_currentUser is null) return;
        _currentUser.Balance = balance;
        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}
