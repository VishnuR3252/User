using CommonService.Constants;

using Microsoft.AspNetCore.Mvc;

using UserService.Application.Interfaces.IServices;

namespace UserService.API.V1.Controllers;

[ApiController]
[Route(ApiConstants.APIPrefix + "/modules")]
[ApiVersion("1.0")]

public class ModuleController(IModuleService moduleService) : ControllerBase
{
    private readonly IModuleService _moduleService = moduleService ?? throw new ArgumentNullException(nameof(moduleService));

    [HttpGet("list")]
    public async Task<IActionResult> GetAllModulesAsync()
    {
        var users = await _moduleService.GetAllModulesAsync();
        return Ok(users);
    }
}
