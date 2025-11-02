using Library.Application.DTOs;

namespace Library.Application.Interfaces;

public interface IUsersClient
{
    Task<UserInfoResponse?> GetCurrentUserAsync(string jwt, CancellationToken cancellationToken = default);
}
