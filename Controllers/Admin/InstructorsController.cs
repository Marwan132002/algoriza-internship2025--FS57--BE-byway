using System;
using System.Linq;
using System.Threading.Tasks;
using Bachend.Data;
using Bachend.Models.Entities;
using Bachend.Models.DTOs;
using AutoMapper;
using Bachend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace Bachend.Controllers.Admin
{
    [ApiController]
    [Route("api/admin/instructors")]
    [Authorize(Roles = "Admin")]
    public class InstructorsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;
        private readonly IImageService _imageService;

        public InstructorsController(ApplicationDbContext db, IMapper mapper, IImageService imageService)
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

            var query = _db.Instructors.AsNoTracking().OrderBy(i => i.Name);
            var total = await query.CountAsync();
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return Ok(new { total, page, pageSize, items });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var instructor = await _db.Instructors.FindAsync(id);
            if (instructor == null) return NotFound();
            return Ok(instructor);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] InstructorCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var model = _mapper.Map<Instructor>(dto);
            if (!string.IsNullOrWhiteSpace(dto.ProfileImage) && dto.ProfileImage!.StartsWith("data:"))
            {
                model.ProfileImage = await _imageService.SaveBase64ImageAsync(dto.ProfileImage, "uploads/instructors");
            }
            model.Id = Guid.NewGuid();
            model.CreatedAt = DateTime.UtcNow;
            _db.Instructors.Add(model);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = model.Id }, model);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] InstructorCreateDto dto)
        {
            var existing = await _db.Instructors.FindAsync(id);
            if (existing == null) return NotFound();

            existing.Name = dto.Name;
            existing.JobTitle = dto.JobTitle;
            existing.Bio = dto.Bio;
            if (!string.IsNullOrWhiteSpace(dto.ProfileImage) && dto.ProfileImage!.StartsWith("data:"))
            {
                existing.ProfileImage = await _imageService.SaveBase64ImageAsync(dto.ProfileImage, "uploads/instructors");
            }

            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var existing = await _db.Instructors.FindAsync(id);
            if (existing == null) return NotFound();

            _db.Instructors.Remove(existing);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}


