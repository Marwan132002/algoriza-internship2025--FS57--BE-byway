using System.Linq;
using System.Threading.Tasks;
using Bachend.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bachend.Controllers.Users
{
    [ApiController]
    [Route("api/user")]
    public class LandingController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public LandingController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet("categories/top")]
        public async Task<IActionResult> TopCategories()
        {
            var items = await _db.Categories
                .AsNoTracking()
                .OrderByDescending(c => c.Courses.Count)
                .Select(c => new { c.Id, c.Name, c.Image, courses = c.Courses.Count })
                .Take(4)
                .ToListAsync();
            return Ok(items);
        }

        [HttpGet("courses/top")]
        public async Task<IActionResult> TopCourses()
        {
            var items = await _db.Courses
                .AsNoTracking()
                .OrderByDescending(c => c.Rating)
                .ThenByDescending(c => c.CreatedAt)
                .Select(c => new { c.Id, c.Title, c.Image, c.Price, c.Rating })
                .Take(6)
                .ToListAsync();
            return Ok(items);
        }

        [HttpGet("instructors/top")]
        public async Task<IActionResult> TopInstructors()
        {
            var items = await _db.Instructors
                .AsNoTracking()
                .OrderByDescending(i => i.Courses.Count)
                .Select(i => new { i.Id, i.Name, i.JobTitle, i.ProfileImage, courses = i.Courses.Count })
                .Take(6)
                .ToListAsync();
            return Ok(items);
        }
    }
}


