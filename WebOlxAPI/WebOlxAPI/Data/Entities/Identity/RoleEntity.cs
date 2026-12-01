using Microsoft.AspNetCore.Identity;

namespace WebOlxAPI.Data.Entities.Identity;

public class RoleEntity : IdentityRole<long>
{
    public RoleEntity() { }

    public RoleEntity(string name) : base(name) { }

    public ICollection<UserRoleEntity> UserRoles { get; set; } = [];
}
