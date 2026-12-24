using AccessManagement.API.DTOs;
using AccessManagement.API.Models;

namespace AccessManagement.API.Interfaces;

public interface IAccessRequestService
{
    Task<(AccessRequest? Request, string? Error)> CreateAssetRequest(
        RequestAssetAccess input);

    Task<List<object>> GetPendingAssetRequests(int userId);

    Task<(bool Success, string Message)> ApproveAssetRequest(
        int requestId, int approverUserId);

    Task<(bool Success, string Message)> RejectAssetRequest(
        int requestId, int approverUserId);
    Task<(bool Success, string Message)> GrantAccessAsync(
    int requestId, int itUserId);
}