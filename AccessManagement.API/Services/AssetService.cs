using AccessManagement.API.DTOs;
using AccessManagement.API.Interfaces;
using AccessManagement.API.Models;

namespace AccessManagement.API.Services;

public class AssetService : IAssetService
{
    private readonly IAssetRepository _repository;

    public AssetService(IAssetRepository repository)
    {
        _repository = repository;
    }

    public async Task<(Asset? Asset, string? Error)> CreateAssetAsync(
        CreateAssetRequest request)
    {
        if (request.FirstApproverId == request.SecondApproverId)
            return (null, "The two approvers must be different users.");

        var existingUsers = await _repository.GetExistingApproverCountAsync(
            request.FirstApproverId,
            request.SecondApproverId);

        if (existingUsers != 2)
            return (null, "Both users must exist and have the Approver role.");

        var asset = new Asset
        {
            AssetName = request.AssetName.Trim(),
            AssetType = request.AssetType.Trim(),
            FirstApproverId = request.FirstApproverId,
            SecondApproverId = request.SecondApproverId
        };

        await _repository.AddAssetAsync(asset);
        await _repository.SaveChangesAsync();

        return (asset, null);
    }
}