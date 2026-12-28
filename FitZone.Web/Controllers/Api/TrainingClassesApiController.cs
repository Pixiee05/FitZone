using FitZone.Web.Data;
using FitZone.Web.Models.Api;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitZone.Web.Controllers.Api;

// Read-only JSON API so the mobile app can show the class schedule.
// Classes are created and edited on the website (TrainingClassesController).
//   GET api/trainingclasses?search=&upcomingOnly=true   list (sorted by date and time)
//   GET api/trainingclasses/5                           one class
[ApiController]
[Route("api/trainingclasses")]
public class TrainingClassesApiController : ControllerBase
{
    private readonly FitZoneDbContext _context;
    public TrainingClassesApiController(FitZoneDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TrainingClassDto>>> GetClasses(string? search, bool upcomingOnly = false)
    {
        var query = _context.TrainingClasses.AsNoTracking();
        search = search?.Trim();
        if (!string.IsNullOrEmpty(search))
            query = query.Where(c => c.ClassName.Contains(search) ||
                                     (c.Location != null && c.Location.Contains(search)) ||
                                     (c.Trainer != null && c.Trainer.FullName.Contains(search)));
        if (upcomingOnly)
        {
            var now = DateTime.Now;
            query = query.Where(c => c.ScheduleDateTime >= now);
        }
        return await query.OrderBy(c => c.ScheduleDateTime).Select(TrainingClassDto.Projection).ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TrainingClassDto>> GetClass(int id)
    {
        var trainingClass = await _context.TrainingClasses.AsNoTracking()
            .Where(c => c.TrainingClassId == id)
            .Select(TrainingClassDto.Projection)
            .FirstOrDefaultAsync();
        return trainingClass is null ? NotFound() : trainingClass;
    }
}