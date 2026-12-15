namespace WebOlxAPI.Models.Auth;

public record AuthTokensModel(
    string AccessToken,
    DateTime AccessTokenExpiresAt,
    string RefreshToken,
    DateTime RefreshTokenExpiresAt);
