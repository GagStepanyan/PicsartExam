namespace Users.Application.DTOs;

public record AuthResponse(string AccessToken, string TokenType = "Bearer");
