
using AccessManagement.API.Models;

namespace AccessManagement.API.Interfaces;

public interface IAccessRequestRepository
{
    Task<bool> UserExistsAsync(int userId);
    Task<bool> IsITUserAsync(int userId);

    Task<Asset?> GetAssetAsync(int assetId);

    Task<bool> HasActiveAccessAsync(int userId, int assetId);

    Task<bool> HasPendingRequestAsync(int userId, int assetId);

    Task AddRequestAsync(AccessRequest request);

    Task<List<object>> GetPendingRequestsAsync(int userId);

    Task<AccessRequest?> GetRequestAsync(int requestId);

    Task AddUserAccessAsync(UserAssetAccess access);

    Task SaveChangesAsync();
}
