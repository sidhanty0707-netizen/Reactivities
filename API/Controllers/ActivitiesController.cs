using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Domain; // make sure Activity is in Domain namespace

namespace API.Controllers
{
    public class ActivitiesController(AppDbContextp context) : BaseApiController
    {


        [HttpGet]
        public async Task<ActionResult<List<Activity>>> GetActivities()
        {
            return await context.Activities.ToListAsync();
        }
        

         [HttpGet("{id}")]
        public async Task<ActionResult<Activity>> GetActivityDetails(string id)
        {

            var activity = await context.Activities.FindAsync(id);
            if (activity == null) return NotFound();

            return activity;
        }
    }
}
