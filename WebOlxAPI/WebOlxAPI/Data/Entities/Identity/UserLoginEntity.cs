using Microsoft.AspNetCore.Identity;

namespace WebOlxAPI.Data.Entities.Identity;

public class UserLoginEntity : IdentityUserLogin<long>
{
    public UserEntity User { get; set; } = null!;
}
