using Microsoft.AspNetCore.Mvc;
using PokeRomWiki.BusinessLogic.ViewModels;
using PokeRomWiki.BusinessLogic.Interfaces;
using PokeRomWiki.BusinessLogic.Helpers.Constants;

namespace PokeRomWiki.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<ActionResult<ResponseVM<UserVM>>> Get(CancellationToken cancellationToken)
        {
            var result = await _userService.GetUsersAsync(cancellationToken);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ResponseVM<UserVM>>> GetById(int id,CancellationToken cancellationToken)
        {
            var result = await _userService.GetUserAsync(id, cancellationToken);

            return result.ResponseCode switch
            {
                ResponseCode.NotFound => NotFound(result),
                ResponseCode.InternalServerError => StatusCode(500, result),
                _ => Ok(result)
            };
        }
    }
}
