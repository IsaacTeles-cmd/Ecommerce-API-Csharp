using EcommerceApi.Domain.Entities;

namespace EcommerceApi.Application.Interfaces;

public interface ITokenService
{
    (string AccessToken, string RefreshToken) GenerateTokens(User user);
}