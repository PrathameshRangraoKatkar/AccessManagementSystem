
using AccessManagement.API.Constants;
using AccessManagement.API.Data;
using AccessManagement.API.Interfaces;
using AccessManagement.API.Models;
using Microsoft.EntityFrameworkCore; 

namespace AccessManagement.API.Repositories;

public class AccessRequestRepository : IAccessRequestRepository
{
    private readonly ApplicationDbContext _context;

    public AccessRequestRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> UserExistsAsync(int userId)
    {
        return await _context.Users
            .AnyAsync(u => u.UserId == userId);
    }
    public async Task<bool> IsITUserAsync(int userId)
    {
        return await _context.Users
            .AnyAsync(u => u.UserId == userId &&
                           u.UserType == "IT");
    }

    public async Task<Asset?> GetAssetAsync(int assetId)
    {
        return await _context.Assets
            .FirstOrDefaultAsync(a => a.AssetId == assetId);
    }

    public async Task<bool> HasActiveAccessAsync(int userId, int assetId)
    {
        return await _context.UserAssetAccesses
            .AnyAsync(a => a.UserId == userId &&
                           a.AssetId == assetId &&
                           a.IsActive);
    }

    public async Task<bool> HasPendingRequestAsync(int userId, int assetId)
    {
        return await _context.AccessRequests
            .AnyAsync(r => r.UserId == userId &&
                           r.AssetId == assetId &&
                           r.RequestStatus == RequestStatus.Pending);
    }

    public async Task AddRequestAsync(AccessRequest request)
    {
        await _context.AccessRequests.AddAsync(request);
    }

    public async Task<List<object>> GetPendingRequestsAsync(int userId)
    {
        var requests = await _context.AccessRequests
            .Where(r => r.RequestStatus == RequestStatus.Pending)
            .Where(r =>
                (r.FirstApproverId == userId &&
                 r.FirstApprovalStatus == RequestStatus.Pending)
                ||
                (r.SecondApproverId == userId &&
                 r.FirstApprovalStatus == RequestStatus.Approved &&
                 r.SecondApprovalStatus == RequestStatus.Pending))
            .Select(r => new
            {
                r.RequestId,
                r.UserId,
                RequesterName = r.Requester!.FullName,
                r.AssetId,
                AssetName = r.Asset!.AssetName,
                r.Reason,
                r.CreatedOn,
                ApprovalLevel = r.FirstApprovalStatus == RequestStatus.Pending ? 1 : 2
            })
            .ToListAsync();

        return requests.Cast<object>().ToList();
    }

    public async Task<AccessRequest?> GetRequestAsync(int requestId)
    {
        return await _context.AccessRequests
            .FirstOrDefaultAsync(r => r.RequestId == requestId);
    }

    public async Task AddUserAccessAsync(UserAssetAccess access)
    {
        await _context.UserAssetAccesses.AddAsync(access);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
