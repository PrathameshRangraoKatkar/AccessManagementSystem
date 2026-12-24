using AccessManagement.API.Interfaces;

namespace AccessManagement.API.Services;

public class UserAccessService : IUserAccessService
{
    private readonly IUserAccessRepository _repository;

    public UserAccessService(IUserAccessRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<object>> GetUsersForAssetAsync(int assetId)
    {
        return await _repository.GetUsersForAssetAsync(assetId);
    }

    public async Task<List<object>> GetAssetsForUserAsync(int userId)
    {
        return await _repository.GetAssetsForUserAsync(userId);
    }
}