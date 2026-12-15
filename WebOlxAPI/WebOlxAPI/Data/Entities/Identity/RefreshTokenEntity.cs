using System.ComponentModel.DataAnnotations;

namespace WebOlxAPI.Data.Entities.Identity;

/// <summary>A refresh token issued to a user. Only the SHA-256 hash of the token is stored.</summary>
public class RefreshTokenEntity
{
    public long Id { get; set; }

    [MaxLength(64)]
    public string TokenHash { get; set; } = string.Empty;

    public DateTime DateCreated { get; set; } = DateTime.UtcNow;

    public DateTime DateExpires { get; set; }

    /// <summary>Set when the token is used (rotated) or revoked; a revoked token can't be used again.</summary>
    public DateTime? DateRevoked { get; set; }

    public long UserId { get; set; }

    public UserEntity User { get; set; } = null!;
}
