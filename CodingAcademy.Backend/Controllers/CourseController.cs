using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CodingAcademy.Backend.Data;
using CodingAcademy.Backend.Models;
using CodingAcademy.Backend.DTOs; // Import DTOs Anda

[Route("api/[controller]")]
[ApiController]
public class CourseController : ControllerBase
{
    private readonly AppDbContext _context;

    public CourseController(AppDbContext context)
    {
        _context = context;
    }

    // --- R (Read) - Get All (Sudah ada) ---
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CourseDto>>> GetCourse()
    {
        var courses = await _context.Courses
            .Include(c => c.Trainer)
            .ToListAsync();

        var courseDtos = courses.Select(c => new CourseDto
        {
            Id = c.Id,
            Title = c.Title,
            Description = c.Description,
            DurationHours = c.DurationHours,
            Price = c.Price,
            Trainer = new TrainerSimpleDto
            {
                Id = c.Trainer.Id,
                Name = c.Trainer.Name,
                Email = c.Trainer.Email,
                Expertise = c.Trainer.Expertise
            }
        }).ToList();

        return Ok(courseDtos);
    }

    // --- R (Read) - Get By ID ---
    [HttpGet("{id}")]
    public async Task<ActionResult<CourseDto>> GetCourse(int id)
    {
        var course = await _context.Courses
            .Include(c => c.Trainer)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course == null)
        {
            return NotFound();
        }

        // Mapping Model ke DTO Output
        var courseDto = new CourseDto
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description,
            DurationHours = course.DurationHours,
            Price = course.Price,
            Trainer = new TrainerSimpleDto
            {
                Id = course.Trainer.Id,
                Name = course.Trainer.Name,
                Email = course.Trainer.Email,
                Expertise = course.Trainer.Expertise
            }
        };

        return courseDto;
    }

    // --- C (Create) ---
    [HttpPost]
    public async Task<ActionResult<CourseDto>> PostCourse(CourseCreateUpdateDto courseDto)
    {
        // 1. Verifikasi TrainerId ada
        if (!_context.Trainers.Any(t => t.Id == courseDto.TrainerId))
        {
            return BadRequest($"Trainer with ID {courseDto.TrainerId} not found.");
        }

        // 2. Mapping DTO Input ke Model EF Core
        var course = new Course
        {
            Title = courseDto.Title,
            Description = courseDto.Description,
            DurationHours = courseDto.DurationHours,
            Price = courseDto.Price,
            TrainerId = courseDto.TrainerId
        };

        _context.Courses.Add(course);
        await _context.SaveChangesAsync();

        // 3. Ambil ulang data Trainer untuk response DTO
        await _context.Entry(course).Reference(c => c.Trainer).LoadAsync();

        // 4. Mapping Model ke DTO Output
        var resultDto = new CourseDto
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description,
            DurationHours = course.DurationHours,
            Price = course.Price,
            Trainer = new TrainerSimpleDto
            {
                Id = course.Trainer.Id,
                Name = course.Trainer.Name,
                Email = course.Trainer.Email,
                Expertise = course.Trainer.Expertise
            }
        };

        return CreatedAtAction(nameof(GetCourse), new { id = resultDto.Id }, resultDto);
    }

    // --- U (Update) ---
    [HttpPut("{id}")]
    public async Task<IActionResult> PutCourse(int id, CourseCreateUpdateDto courseDto)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course == null)
        {
            return NotFound();
        }

        // Verifikasi TrainerId (jika diubah)
        if (course.TrainerId != courseDto.TrainerId && !_context.Trainers.Any(t => t.Id == courseDto.TrainerId))
        {
            return BadRequest($"Trainer with ID {courseDto.TrainerId} not found.");
        }

        // Update properti Model dari DTO
        course.Title = courseDto.Title;
        course.Description = courseDto.Description;
        course.DurationHours = courseDto.DurationHours;
        course.Price = courseDto.Price;
        course.TrainerId = courseDto.TrainerId;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Courses.Any(e => e.Id == id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent(); // Status 204
    }

    // --- D (Delete) ---
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCourse(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course == null)
        {
            return NotFound();
        }

        _context.Courses.Remove(course);
        await _context.SaveChangesAsync();

        return NoContent(); // Status 204
    }
}