
using AccessManagement.API.DTOs;
using AccessManagement.API.Interfaces;
using AccessManagement.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace AccessManagement.API.Controllers;

[ApiController]
[Route("api/assets")]
public class AssetsController : ControllerBase
{
    private readonly IAssetService _assetService;
    private readonly IUserAccessService _userAccessService;

    public AssetsController(
        IAssetService assetService,
        IUserAccessService userAccessService)
    {
        _assetService = assetService;
        _userAccessService = userAccessService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsset(CreateAssetRequest request)
    {
        var result = await _assetService.CreateAssetAsync(request);

        if (result.Error != null)
            return BadRequest(new { message = result.Error });

        return CreatedAtAction(
            nameof(GetUsersWithAccess),
            new { assetId = result.Asset!.AssetId },
            result.Asset);
    }

    [HttpGet("{assetId:int}/users")]
    public async Task<IActionResult> GetUsersWithAccess(int assetId)
    {
        var users = await _userAccessService.GetUsersForAssetAsync(assetId);

        return Ok(users);
    }
}
