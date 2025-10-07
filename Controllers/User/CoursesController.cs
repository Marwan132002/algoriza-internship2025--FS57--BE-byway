using System;
using System.Linq;
using System.Threading.Tasks;
using Bachend.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bachend.Controllers.Users
{
    [ApiController]
    [Route("api/user/courses")]
    public class CoursesController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public CoursesController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] string? sort, [FromQuery] int page = 1, [FromQuery] int pageSize = 12)
        {
            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 12;

            var query = _db.Courses.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(c => c.Title.ToLower().Contains(s) || c.Description.ToLower().Contains(s));
            }

            query = sort switch
            {
                "price_asc" => query.OrderBy(c => c.Price),
                "price_desc" => query.OrderByDescending(c => c.Price),
                "rating_desc" => query.OrderByDescending(c => c.Rating),
                _ => query.OrderByDescending(c => c.CreatedAt)
            };

            var total = await query.CountAsync();
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return Ok(new { total, page, pageSize, items });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var course = await _db.Courses.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
            if (course == null) return NotFound();
            return Ok(course);
        }

        [HttpGet("{id}/related")]
        public async Task<IActionResult> Related(Guid id)
        {
            var current = await _db.Courses.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
            if (current == null) return NotFound();
            var items = await _db.Courses.AsNoTracking()
                .Where(c => c.Id != id && c.InstructorId == current.InstructorId)
                .OrderByDescending(c => c.Rating)
                .Take(4)
                .ToListAsync();
            return Ok(items);
        }

        [HttpGet("{id}/same-category")]
        public async Task<IActionResult> SameCategory(Guid id)
        {
            var current = await _db.Courses.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
            if (current == null) return NotFound();
            var items = await _db.Courses.AsNoTracking()
                .Where(c => c.Id != id && c.CategoryId == current.CategoryId)
                .OrderByDescending(c => c.Rating)
                .Take(4)
                .ToListAsync();
            return Ok(items);
        }
    }
}


