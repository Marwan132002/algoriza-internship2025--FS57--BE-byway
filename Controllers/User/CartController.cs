using System;
using System.Linq;
using System.Threading.Tasks;
using Bachend.Data;
using Bachend.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bachend.Controllers.Users
{
    [ApiController]
    [Route("api/user/cart")]
    public class CartController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public CartController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] ShoppingCartItem item)
        {
            if (item.UserId == Guid.Empty || item.CourseId == Guid.Empty) return BadRequest("UserId and CourseId are required.");
            var courseExists = await _db.Courses.AnyAsync(c => c.Id == item.CourseId);
            var userExists = await _db.Users.AnyAsync(u => u.Id == item.UserId);
            if (!courseExists || !userExists) return BadRequest("Invalid UserId or CourseId.");

            var exists = await _db.ShoppingCartItems.AnyAsync(c => c.UserId == item.UserId && c.CourseId == item.CourseId);
            if (exists) return Conflict("Item already in cart.");

            item.Id = Guid.NewGuid();
            item.CreatedAt = DateTime.UtcNow;
            _db.ShoppingCartItems.Add(item);
            await _db.SaveChangesAsync();
            return Ok(item);
        }

        [HttpGet]
        public async Task<IActionResult> List([FromQuery] Guid userId)
        {
            if (userId == Guid.Empty) return BadRequest("userId is required.");
            var items = await _db.ShoppingCartItems.AsNoTracking()
                .Where(i => i.UserId == userId)
                .Select(i => new { i.Id, i.CourseId, i.CreatedAt, course = _db.Courses.Where(c => c.Id == i.CourseId).Select(c => new { c.Title, c.Price, c.Image }).FirstOrDefault() })
                .ToListAsync();
            return Ok(items);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Remove(Guid id)
        {
            var item = await _db.ShoppingCartItems.FindAsync(id);
            if (item == null) return NotFound();
            _db.ShoppingCartItems.Remove(item);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("total")]
        public async Task<IActionResult> Total([FromQuery] Guid userId)
        {
            if (userId == Guid.Empty) return BadRequest("userId is required.");
            var total = await _db.ShoppingCartItems.Where(i => i.UserId == userId)
                .Join(_db.Courses, i => i.CourseId, c => c.Id, (i, c) => c.Price)
                .SumAsync(p => (decimal?)p) ?? 0m;
            var tax = Math.Round(total * 0.15m, 2);
            var grandTotal = total + tax;
            return Ok(new { total, tax, grandTotal });
        }
    }
}


