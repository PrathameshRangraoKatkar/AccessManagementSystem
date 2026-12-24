
using AccessManagement.API.Constants;
using AccessManagement.API.DTOs;
using AccessManagement.API.Interfaces;
using AccessManagement.API.Models;

namespace AccessManagement.API.Services;

public class AccessRequestService : IAccessRequestService
{
    private readonly IAccessRequestRepository _repository;

    public AccessRequestService(IAccessRequestRepository repository)
    {
        _repository = repository;
    }

    // Create a new asset access request
    public async Task<(AccessRequest? Request, string? Error)> CreateAssetRequest(RequestAssetAccess input)
    {
        var userExists = await _repository.UserExistsAsync(input.UserId);

        if (!userExists)
            return (null, "User was not found.");

        var asset = await _repository.GetAssetAsync(input.AssetId);

        if (asset == null)
            return (null, "Asset was not found.");

        if (input.UserId == asset.FirstApproverId ||
    input.UserId == asset.SecondApproverId)
        {
            return (null, "An approver cannot request access to their own approval workflow.");
        }

        var alreadyHasAccess = await _repository.HasActiveAccessAsync(
            input.UserId, input.AssetId);

        if (alreadyHasAccess)
            return (null, "This user already has active access to the asset.");

        var pendingRequestExists = await _repository.HasPendingRequestAsync(
            input.UserId, input.AssetId);

        if (pendingRequestExists)
            return (null, "A pending request already exists for this user and asset.");

        var request = new AccessRequest
        {
            UserId = input.UserId,
            AssetId = input.AssetId,
            Reason = input.Reason.Trim(),
            FirstApproverId = asset.FirstApproverId,
            SecondApproverId = asset.SecondApproverId
        };

        await _repository.AddRequestAsync(request);
        await _repository.SaveChangesAsync();

        return (request, null);
    }

    // Get pending requests for an approver
    public async Task<List<object>> GetPendingAssetRequests(int userId)
    {
        return await _repository.GetPendingRequestsAsync(userId);
    }

    // Approve an access request
    public async Task<(bool Success, string Message)> ApproveAssetRequest(
        int requestId, int approverUserId)
    {
        var request = await _repository.GetRequestAsync(requestId);

        if (request == null)
            return (false, "Request was not found.");

        if (request.RequestStatus != RequestStatus.Pending)
            return (false, "This request is no longer pending.");

        if (request.UserId == approverUserId)
            return (false, "You cannot approve your own request.");

        if (request.FirstApproverId == approverUserId)
        {
            if (request.FirstApprovalStatus != RequestStatus.Pending)
                return (false, "You have already processed the first approval.");

            request.FirstApprovalStatus = RequestStatus.Approved;
            request.FirstApprovedOn = DateTime.UtcNow;
        }
        else if (request.SecondApproverId == approverUserId)
        {
            if (request.FirstApprovalStatus != RequestStatus.Approved)
                return (false, "The first approver must approve before the second approver.");

            if (request.SecondApprovalStatus != RequestStatus.Pending)
                return (false, "You have already processed the second approval.");

            request.SecondApprovalStatus = RequestStatus.Approved;
            request.SecondApprovedOn = DateTime.UtcNow;
        }
        else
        {
            return (false, "You are not an approver for this asset request.");
        }

        if (request.FirstApprovalStatus == RequestStatus.Approved &&
     request.SecondApprovalStatus == RequestStatus.Approved)
        {
            request.RequestStatus = RequestStatus.Approved;
        }

        await _repository.SaveChangesAsync();

        if (request.RequestStatus == RequestStatus.Approved)
            return (true, "Both approvals are complete. Waiting for IT to grant access.");

        return (true, "Approval recorded. Waiting for the second approver.");
    }

    // Reject an access request
    public async Task<(bool Success, string Message)> RejectAssetRequest(
        int requestId, int approverUserId)
    {
        var request = await _repository.GetRequestAsync(requestId);

        if (request == null)
            return (false, "Request was not found.");

        if (request.RequestStatus != RequestStatus.Pending)
            return (false, "This request is no longer pending.");

        if (request.UserId == approverUserId)
            return (false, "You cannot reject your own request.");

        if (request.FirstApproverId == approverUserId &&
            request.FirstApprovalStatus == RequestStatus.Pending)
        {
            request.FirstApprovalStatus = RequestStatus.Rejected;
        }
        else if (request.SecondApproverId == approverUserId &&
                 request.FirstApprovalStatus == RequestStatus.Approved &&
                 request.SecondApprovalStatus == RequestStatus.Pending)
        {
            request.SecondApprovalStatus = RequestStatus.Rejected;
        }
        else
        {
            return (false, "You are not currently allowed to reject this request.");
        }


        request.RequestStatus = RequestStatus.Rejected;

        await _repository.SaveChangesAsync();

        return (true, "Request rejected.");
    }

    // Grant access after both approvals are completed
    public async Task<(bool Success, string Message)> GrantAccessAsync(
        int requestId, int itUserId)
    {
        var isITUser = await _repository.IsITUserAsync(itUserId);

        if (!isITUser)
            return (false, "Only IT users can grant access.");

        var request = await _repository.GetRequestAsync(requestId);

        if (request == null)
            return (false, "Request was not found.");

        if (request.RequestStatus != RequestStatus.Approved)
            return (false, "Both approvers must approve the request before IT can grant access.");

        var accessExists = await _repository.HasActiveAccessAsync(
            request.UserId, request.AssetId);

        if (accessExists)
            return (false, "User already has active access to this asset.");

        var access = new UserAssetAccess
        {
            UserId = request.UserId,
            AssetId = request.AssetId,
            GrantedByUserId = itUserId
        };

        await _repository.AddUserAccessAsync(access);

        request.RequestStatus = RequestStatus.Granted;

        await _repository.SaveChangesAsync();

        return (true, "Access granted successfully by IT.");
    }
}
