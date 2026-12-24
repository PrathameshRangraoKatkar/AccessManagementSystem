using AccessManagement.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AccessManagement.API.Controllers;

[ApiController]
[Route("api/users")]
public class UserAccessController : ControllerBase
{
    private readonly IUserAccessService _service;

    public UserAccessController(IUserAccessService service)
    {
        _service = service;
    }

    [HttpGet("{userId:int}/assets")]
    public async Task<IActionResult> GetAssetsForUser(int userId)
    {
        var assets = await _service.GetAssetsForUserAsync(userId); 

        return Ok(assets);
    }
}