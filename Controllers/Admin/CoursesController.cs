using System;
using System.Linq;
using System.Threading.Tasks;
using Bachend.Data;
using Bachend.Models.Entities;
using Bachend.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Bachend.Services;

namespace Bachend.Controllers.Admin
{
    [ApiController]
    [Route("api/admin/courses")]
    [Authorize(Roles = "Admin")]
    public class CoursesController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;
        private readonly IImageService _imageService;

        public CoursesController(ApplicationDbContext db, IMapper mapper, IImageService imageService)
        {
            _db = db;
            _mapper = mapper;
            _imageService = imageService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;

            var query = _db.Courses.AsNoTracking().OrderByDescending(c => c.CreatedAt);
            var total = await query.CountAsync();
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return Ok(new { total, page, pageSize, items });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var course = await _db.Courses.FindAsync(id);
            if (course == null) return NotFound();
            return Ok(course);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CourseCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var categoryExists = await _db.Categories.AnyAsync(c => c.Id == dto.CategoryId);
            var instructorExists = await _db.Instructors.AnyAsync(i => i.Id == dto.InstructorId);
            if (!categoryExists || !instructorExists) return BadRequest("Invalid CategoryId or InstructorId");

            var model = _mapper.Map<Course>(dto);
            if (!string.IsNullOrWhiteSpace(dto.Image) && dto.Image!.StartsWith("data:"))
            {
                model.Image = await _imageService.SaveBase64ImageAsync(dto.Image, "uploads/courses");
            }
            model.Id = Guid.NewGuid();
            model.CreatedAt = DateTime.UtcNow;
            _db.Courses.Add(model);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = model.Id }, model);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] CourseCreateDto dto)
        {
            var existing = await _db.Courses.FindAsync(id);
            if (existing == null) return NotFound();

            var categoryExists = await _db.Categories.AnyAsync(c => c.Id == dto.CategoryId);
            var instructorExists = await _db.Instructors.AnyAsync(i => i.Id == dto.InstructorId);
            if (!categoryExists || !instructorExists) return BadRequest("Invalid CategoryId or InstructorId");

            existing.Title = dto.Title;
            existing.Description = dto.Description;
            existing.Price = dto.Price;
            existing.Rating = dto.Rating;
            existing.Level = dto.Level;
            existing.CategoryId = dto.CategoryId;
            existing.InstructorId = dto.InstructorId;
            if (!string.IsNullOrWhiteSpace(dto.Image) && dto.Image!.StartsWith("data:"))
            {
                existing.Image = await _imageService.SaveBase64ImageAsync(dto.Image, "uploads/courses");
            }

            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var existing = await _db.Courses.FindAsync(id);
            if (existing == null) return NotFound();

            _db.Courses.Remove(existing);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}


