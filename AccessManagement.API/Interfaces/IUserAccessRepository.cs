using AccessManagement.API.Models;

namespace AccessManagement.API.Interfaces;

public interface IUserAccessRepository
{
    Task<List<object>> GetUsersForAssetAsync(int assetId);

    Task<List<object>> GetAssetsForUserAsync(int userId);
}