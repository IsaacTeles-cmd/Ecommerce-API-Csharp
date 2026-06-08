namespace EcommerceApi.Application.DTOs;

public record RegisterRequest(string Name, string Email, string Password);

public record LoginRequest(string Email, string Password);

public record AuthResponse(string AccessToken, string RefreshToken, string Name, string Role);

public record RefreshTokenRequest(string RefreshToken);