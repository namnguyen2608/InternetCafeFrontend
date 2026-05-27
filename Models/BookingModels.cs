namespace CyberCafe.Client.Models;

public class StartSessionRequest
{
    public int UserId { get; set; }
    public int ComputerId { get; set; }
}

public class EndSessionRequest
{
    public int UserId { get; set; }
    public int ComputerId { get; set; }
}

public class SessionResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = "";
    public int? SessionId { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public double? TotalMinutes { get; set; }
    public decimal? TotalCost { get; set; }
    public decimal? CurrentBalance { get; set; }
}
