
using AccessManagement.API.DTOs;
using AccessManagement.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AccessManagement.API.Controllers;

[ApiController]
[Route("api/Access-Requests")]
public class AccessRequestsController : ControllerBase
{
    private readonly IAccessRequestService _service; 

    public AccessRequestsController(IAccessRequestService service )
    {
        _service = service; 
    }

    [HttpPost("CreateAssetRequest")]
    public async Task<IActionResult> CreateAssetRequest(RequestAssetAccess request)
    {
        var result = await _service.CreateAssetRequest(request);

        if (result.Error != null)
            return BadRequest(new { message = result.Error });

        return Ok(result.Request);
    }

    [HttpGet("GetPendingAssetRequests/{userId:int}")]
    public async Task<IActionResult> GetPendingRequests(int userId)
    {
        var requests = await _service.GetPendingAssetRequests(userId);

        return Ok(requests);
    }

    [HttpPut("{requestId:int}/ApproveAssetRequest")]
    public async Task<IActionResult> ApproveAssetRequest(
        int requestId, ApprovalRequest input)
    {
        var result = await _service.ApproveAssetRequest(
            requestId, input.ApproverUserId);

        if (!result.Success)
            return BadRequest(new { message = result.Message });

        return Ok(new { message = result.Message });
    }

    [HttpPut("{requestId:int}/RejectAssetRequest")]
    public async Task<IActionResult> RejectAssetRequest(
        int requestId, ApprovalRequest input)
    {
        var result = await _service.RejectAssetRequest(
            requestId, input.ApproverUserId);

        if (!result.Success)
            return BadRequest(new { message = result.Message });

        return Ok(new { message = result.Message });
    }

    [HttpPut("{requestId:int}/GrantAccess")]
    public async Task<IActionResult> GrantAccess(
    int requestId, ApprovalRequest input)
    {
        var result = await _service.GrantAccessAsync(
            requestId, input.ApproverUserId);

        if (!result.Success)
            return BadRequest(new { message = result.Message });

        return Ok(new { message = result.Message });
    }
}
