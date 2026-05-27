using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace CyberCafe.Client.Auth;

/// <summary>
/// Giải mã JWT token phía client (chỉ đọc claims — không validate chữ ký).
/// </summary>
public static class JwtParser
{
    /// <summary>
    /// Trả về danh sách Claims từ JWT payload.
    /// </summary>
    public static IEnumerable<Claim> ParseClaimsFromJwt(string jwt)
    {
        var claims = new List<Claim>();
        var payload = jwt.Split('.')[1];

        // Thêm padding Base64 nếu thiếu
        payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');

        var jsonBytes = Convert.FromBase64String(
            payload.Replace('-', '+').Replace('_', '/'));

        var keyValuePairs = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(jsonBytes);
        if (keyValuePairs is null)
            return claims;

        // Xử lý trường "role" — có thể là string hoặc array
        if (keyValuePairs.TryGetValue("role", out var roleElement))
        {
            if (roleElement.ValueKind == JsonValueKind.Array)
            {
                foreach (var role in roleElement.EnumerateArray())
                    claims.Add(new Claim(ClaimTypes.Role, role.GetString() ?? ""));
            }
            else
            {
                claims.Add(new Claim(ClaimTypes.Role, roleElement.GetString() ?? ""));
            }

            keyValuePairs.Remove("role");
        }

        // Map các claims còn lại
        foreach (var kvp in keyValuePairs)
        {
            var value = kvp.Value.ValueKind == JsonValueKind.String
                ? kvp.Value.GetString() ?? ""
                : kvp.Value.GetRawText();

            claims.Add(new Claim(kvp.Key, value));
        }

        return claims;
    }

    /// <summary>
    /// Lấy UserId (claim "sub") từ token.
    /// </summary>
    public static int GetUserId(string jwt)
    {
        var claims = ParseClaimsFromJwt(jwt);
        var sub = claims.FirstOrDefault(c =>
            c.Type == "sub" || c.Type == "nameid" ||
            c.Type == ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(sub, out var id) ? id : 0;
    }

    /// <summary>
    /// Lấy Username (claim "unique_name") từ token.
    /// </summary>
    public static string GetUsername(string jwt)
    {
        var claims = ParseClaimsFromJwt(jwt);
        return claims.FirstOrDefault(c =>
            c.Type == "unique_name" || c.Type == ClaimTypes.Name)?.Value ?? "";
    }

    /// <summary>
    /// Lấy Role từ token.
    /// </summary>
    public static string GetRole(string jwt)
    {
        var claims = ParseClaimsFromJwt(jwt);
        return claims.FirstOrDefault(c =>
            c.Type == ClaimTypes.Role || c.Type == "role")?.Value ?? "";
    }

    /// <summary>
    /// Kiểm tra token có còn hợp lệ (chưa hết hạn) không.
    /// </summary>
    public static bool IsTokenExpired(string jwt)
    {
        var claims = ParseClaimsFromJwt(jwt);
        var expClaim = claims.FirstOrDefault(c => c.Type == "exp")?.Value;
        if (expClaim is null || !long.TryParse(expClaim, out var exp))
            return true;

        var expTime = DateTimeOffset.FromUnixTimeSeconds(exp);
        return expTime <= DateTimeOffset.UtcNow;
    }
}
