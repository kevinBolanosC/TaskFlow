using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
namespace TaskFlow_API.Controllers
{

    public abstract class BaseApiController : ControllerBase
    {
        protected string? CurrentUserId =>
           User.FindFirstValue(ClaimTypes.NameIdentifier);
    }
}
