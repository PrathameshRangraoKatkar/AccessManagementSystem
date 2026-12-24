using AccessManagement.API.Models;

namespace AccessManagement.API.Interfaces;

public interface IAssetRepository
{
    Task<int> GetExistingApproverCountAsync(
        int firstApproverId,
        int secondApproverId);

    Task AddAssetAsync(Asset asset);

    Task SaveChangesAsync();
}