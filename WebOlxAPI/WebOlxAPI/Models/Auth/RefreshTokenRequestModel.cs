using System.ComponentModel.DataAnnotations;

namespace WebOlxAPI.Models.Auth;

public record RefreshTokenRequestModel([Required(ErrorMessage = "Refresh-токен обов'язковий")] string RefreshToken);
