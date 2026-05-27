namespace CyberCafe.Client.Auth;

/// <summary>
/// Model lưu thông tin user đã đăng nhập trong bộ nhớ (không persistent).
/// </summary>
public class AppUser
{
    public int UserId { get; init; }
    public string Username { get; init; } = "";
    public string Role { get; init; } = "";
    public decimal Balance { get; set; }

    public bool IsAdmin => Role == "Admin";
    public bool IsStaff => Role == "Staff";
    public bool IsCustomer => Role == "Customer";
}
