using WebOlxAPI.Data.Entities.Identity;
using WebOlxAPI.Models.Auth;

namespace WebOlxAPI.Services;

public interface IJwtTokenService
{
    /// <summary>Issues a new access token and refresh token pair, e.g. after login.</summary>
    Task<AuthTokensModel> CreateTokensAsync(UserEntity user);

    /// <summary>
    /// Exchanges a valid refresh token for a new pair and revokes the old one (rotation).
    /// Returns null if the token is unknown, expired, revoked or the user is locked out.
    /// </summary>
    Task<AuthTokensModel?> RefreshTokensAsync(string refreshToken);

    /// <summary>Revokes a refresh token, e.g. on logout. Unknown tokens are ignored.</summary>
    Task RevokeRefreshTokenAsync(string refreshToken);
}
