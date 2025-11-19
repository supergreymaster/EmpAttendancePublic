using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Identity;

namespace EmpAttendance.Auth.Domain;

public class AppUser : Identity User<int>
{
    public string? DisplayName { get; set; }
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}

public class RefreshToken
{
    public int Id { get; set; }
    public string Token { get; set; } = default!;
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }
    public string? ReplacedByToken { get; set; }

    public int AppUserId { get; set; }
    public AppUser AppUser { get; set; } = default!;
    public bool IsActive => RevokedAt == null && DateTime.UtcNow < ExpiresAt;
}
