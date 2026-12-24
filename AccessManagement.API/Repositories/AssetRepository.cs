using AccessManagement.API.Data;
using AccessManagement.API.Interfaces;
using AccessManagement.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AccessManagement.API.Repositories;

public class AssetRepository : IAssetRepository
{
    private readonly ApplicationDbContext _context;

    public AssetRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> GetExistingApproverCountAsync(
     int firstApproverId, int secondApproverId)
    {
        return await _context.Users
            .CountAsync(u =>
                (u.UserId == firstApproverId ||
                 u.UserId == secondApproverId) &&
                u.UserType == "Approver");
    }

    public async Task AddAssetAsync(Asset asset)
    {
        await _context.Assets.AddAsync(asset);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}