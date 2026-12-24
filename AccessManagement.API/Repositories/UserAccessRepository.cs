using AccessManagement.API.Data;
using AccessManagement.API.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AccessManagement.API.Repositories;

public class UserAccessRepository : IUserAccessRepository
{
    private readonly ApplicationDbContext _context;

    public UserAccessRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<object>> GetUsersForAssetAsync(int assetId)
    {
        return await _context.UserAssetAccesses
            .Where(a => a.AssetId == assetId && a.IsActive)
            .Select(a => new
            {
                a.User!.UserId,
                a.User.FullName,
                a.User.Email,
                a.GrantedOn
            })
            .Cast<object>()
            .ToListAsync();
    }

    public async Task<List<object>> GetAssetsForUserAsync(int userId)
    {
        return await _context.UserAssetAccesses
            .Where(a => a.UserId == userId && a.IsActive)
            .Select(a => new
            {
                a.Asset!.AssetId,
                a.Asset.AssetName,
                a.Asset.AssetType,
                a.GrantedOn
            })
            .Cast<object>()
            .ToListAsync();
    }
}