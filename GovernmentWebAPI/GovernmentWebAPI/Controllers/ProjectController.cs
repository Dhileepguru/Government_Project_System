using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GovernmentWebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectController : ControllerBase
    {

        // ADMIN matum thaan namma project create panna mudiyum
        [Authorize(Roles = "Admin")]
        [HttpPost("create")]
        public IActionResult CreateProject()
        {
            return Ok("Admin logic: Project Created Successfully!");
        }

        // OFFICE & ADMIN rendu perum project details-ah paarkalam
        [Authorize(Roles = "Admin,Officer")]
        [HttpGet("view")]
        public IActionResult ViewProjects()
        {
            return Ok("Project List: Access granted to Admin/Officer.");
        }
    }
}
