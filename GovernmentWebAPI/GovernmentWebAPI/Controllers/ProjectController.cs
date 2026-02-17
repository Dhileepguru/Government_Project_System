using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using GovernmentWebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace GovernmentWebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectController : ControllerBase
    {
        private readonly ApplicationDbContext  dbContext;
        public ProjectController(ApplicationDbContext dbContext)=>
            this.dbContext = dbContext;


        // ADMIN matum thaan namma project create panna mudiyum
        [Authorize(Roles = "Admin")]
        [HttpPost("create")]
        public IActionResult CreateProject(Project obj)
        {
            obj.StartDate= DateOnly.FromDateTime(DateTime.Now);
            dbContext.Projects.Add(obj);
            dbContext.SaveChanges();
            return Ok("Admin logic: Project Created Successfully!");
        }


        // OFFICE & ADMIN rendu perum project details-ah paarkalam
        [Authorize(Roles = "Admin,Officer")]
        [HttpGet("view")]
        public async Task <IActionResult>ViewProjects()
        {
            var datas= await dbContext.Projects.ToListAsync();

            return Ok(datas);
        }

        [Authorize(Roles = "Officer,Admin")]
        [HttpPatch("update-funds/{id}")]
        public async Task<IActionResult> UpdateFundSpent(string id, decimal spentAmount)
        {
            var project = await dbContext.Projects.FindAsync(id);

            if (project == null)
                return NotFound("Project find panna mudiyala!");

            // Fund spent-ah update pandrom
            project.FundSpent = spentAmount;

            // Optional: Auto-calculate progress based on budget
            if (project.TotalAllocatedFund > 0)
            {
                project.ProgressPercentage = (int)((project.FundSpent / project.TotalAllocatedFund) * 100);
            }

            // Status logic: 100% aana automatic-ah Completed-nu maathalaam
            if (project.ProgressPercentage >= 100)
            {
                project.ProjectStatus = "Completed";
            }
            if (project.ProgressPercentage < 100)
            {
                project.ProjectStatus = "Ongoing";
            }

            await dbContext.SaveChangesAsync();
            return Ok(new
            {
                message = "Officer updated the funds!",
                projectId = id,
                totalSpent = project.FundSpent,
                calculatedProgress = project.ProgressPercentage + "%"
            });
        }
    }
}
