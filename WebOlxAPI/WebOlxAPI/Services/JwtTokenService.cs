using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using WebOlxAPI.Data;
using WebOlxAPI.Data.Entities.Identity;
using WebOlxAPI.Models.Auth;
using WebOlxAPI.Options;

namespace WebOlxAPI.Services;

public class JwtTokenService(
    AppDbContext context,
    UserManager<UserEntity> userManager,
    IOptions<JwtOptions> options,
    ILogger<JwtTokenService> logger) : IJwtTokenService
{
    public const string RoleClaimType = "role";

    private readonly JwtOptions _options = options.Value;

    public async Task<AuthTokensModel> CreateTokensAsync(UserEntity user)
    {
        var (accessToken, accessExpires) = await CreateAccessTokenAsync(user);
        var (refreshToken, refreshExpires) = AddRefreshToken(user.Id);

        await context.SaveChangesAsync();

        return new AuthTokensModel(accessToken, accessExpires, refreshToken, refreshExpires);
    }

    public async Task<AuthTokensModel?> RefreshTokensAsync(string refreshToken)
    {
        var stored = await context.RefreshTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.TokenHash == Hash(refreshToken));

        if (stored is null)
            return null;

        if (stored.DateRevoked is not null)
        {
            // A rotated token was used again: it may be stolen, so log the user out everywhere.
            logger.LogWarning("Reuse of revoked refresh token for user {UserId}", stored.UserId);
            await RevokeAllForUserAsync(stored.UserId);
            return null;
        }

        if (stored.DateExpires <= DateTime.UtcNow || await userManager.IsLockedOutAsync(stored.User))
            return null;

        stored.DateRevoked = DateTime.UtcNow;

        var (accessToken, accessExpires) = await CreateAccessTokenAsync(stored.User);
        var (newRefreshToken, refreshExpires) = AddRefreshToken(stored.UserId);

        await context.SaveChangesAsync();

        return new AuthTokensModel(accessToken, accessExpires, newRefreshToken, refreshExpires);
    }

    public async Task RevokeRefreshTokenAsync(string refreshToken)
    {
        await context.RefreshTokens
            .Where(t => t.TokenHash == Hash(refreshToken) && t.DateRevoked == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.DateRevoked, DateTime.UtcNow));
    }

    private async Task<(string Token, DateTime ExpiresAt)> CreateAccessTokenAsync(UserEntity user)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new(JwtRegisteredClaimNames.Name, $"{user.FirstName} {user.LastName}".Trim()),
        };
        if (user.Image is not null)
            claims.Add(new Claim("image", user.Image));

        foreach (var role in await userManager.GetRolesAsync(user))
            claims.Add(new Claim(RoleClaimType, role));

        var expires = DateTime.UtcNow.AddMinutes(_options.AccessTokenMinutes);

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = _options.Issuer,
            Audience = _options.Audience,
            Expires = expires,
            SigningCredentials = new SigningCredentials(CreateSigningKey(_options.Key), SecurityAlgorithms.HmacSha256),
        });

        return (token, expires);
    }

    private (string Token, DateTime ExpiresAt) AddRefreshToken(long userId)
    {
        var token = Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(64));
        var expires = DateTime.UtcNow.AddDays(_options.RefreshTokenDays);

        context.RefreshTokens.Add(new RefreshTokenEntity
        {
            TokenHash = Hash(token),
            DateExpires = expires,
            UserId = userId,
        });

        return (token, expires);
    }

    private Task RevokeAllForUserAsync(long userId) =>
        context.RefreshTokens
            .Where(t => t.UserId == userId && t.DateRevoked == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.DateRevoked, DateTime.UtcNow));

    public static SymmetricSecurityKey CreateSigningKey(string key) => new(Encoding.UTF8.GetBytes(key));

    private static string Hash(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
