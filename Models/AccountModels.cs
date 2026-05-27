namespace CyberCafe.Client.Models;

public class UserDto
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string Role { get; set; } = "";
    public decimal Balance { get; set; }
}

public class TopUpRequest
{
    public int UserId { get; set; }
    public decimal Amount { get; set; }
    public string? Note { get; set; }
}

public class TopUpResponse
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public decimal? NewBalance { get; set; }
}

public class ChangePasswordRequest
{
    public string CurrentPassword { get; set; } = "";
    public string NewPassword { get; set; } = "";
}

public class TransactionDto
{
    public int Id { get; set; }
    public string Type { get; set; } = "";
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
}
