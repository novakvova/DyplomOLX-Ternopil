using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace WebOlxAPI.Data.Entities.Identity;

public class UserEntity : IdentityUser<long>
{
    [MaxLength(100)]
    public string? FirstName { get; set; }

    [MaxLength(100)]
    public string? LastName { get; set; }

    [MaxLength(255)]
    public string? Image { get; set; }

    public DateTime DateCreated { get; set; } = DateTime.UtcNow;

    public ICollection<UserRoleEntity> UserRoles { get; set; } = [];

    public ICollection<UserLoginEntity> UserLogins { get; set; } = [];

    public ICollection<RefreshTokenEntity> RefreshTokens { get; set; } = [];
}
