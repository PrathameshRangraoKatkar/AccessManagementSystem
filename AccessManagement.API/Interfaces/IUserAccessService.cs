
namespace AccessManagement.API.Interfaces;

public interface IUserAccessService
{
    Task<List<object>> GetUsersForAssetAsync(int assetId);

    Task<List<object>> GetAssetsForUserAsync(int userId);
}
