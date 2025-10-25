using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CodingAcademy.Backend.Data;
using CodingAcademy.Backend.Models;
using CodingAcademy.Backend.DTOs; // Pastikan ini ada

[Route("api/[controller]")]
[ApiController]
public class TrainerController : ControllerBase
{
    private readonly AppDbContext _context; // Variabel konteks

    // Constructor untuk Dependency Injection (Mengatasi Warning CS8618)
    public TrainerController(AppDbContext context)
    {
        _context = context;
    }

    // ------------------------------------
    // READ ALL (R)
    // ------------------------------------
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TrainerDto>>> GetTrainers()
    {
        var trainers = await _context.Trainers
            .Include(t => t.Courses)
            .ToListAsync();

        var trainerDtos = trainers.Select(t => new TrainerDto
        {
            Id = t.Id,
            Name = t.Name,
            Email = t.Email,
            Phone = t.Phone,
            Address = t.Address,
            Expertise = t.Expertise,
            Courses = t.Courses.Select(c => new CourseSimpleDto
            {
                Id = c.Id,
                Title = c.Title,
                DurationHours = c.DurationHours
            }).ToList()
        }).ToList();

        return Ok(trainerDtos);
    }

    // ------------------------------------
    // READ BY ID (R) - YANG DIRUJUK OLEH POST
    // ------------------------------------
    [HttpGet("{id}")] // <-- Route yang unik dengan ID
    public async Task<ActionResult<TrainerDto>> GetTrainer(int id) // <-- NAMA METODE HARUS 'GetTrainer'
    {
        var trainer = await _context.Trainers
            .Include(t => t.Courses)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (trainer == null)
        {
            return NotFound();
        }

        // Mapping Model ke DTO
        var trainerDto = new TrainerDto
        {
            Id = trainer.Id,
            Name = trainer.Name,
            Email = trainer.Email,
            Phone = trainer.Phone,
            Address = trainer.Address,
            Expertise = trainer.Expertise,
            Courses = trainer.Courses.Select(c => new CourseSimpleDto
            {
                Id = c.Id,
                Title = c.Title,
                DurationHours = c.DurationHours
            }).ToList()
        };

        return trainerDto;
    }

    // ------------------------------------
    // CREATE (C)
    // ------------------------------------
    [HttpPost]
    public async Task<ActionResult<TrainerDto>> PostTrainer(TrainerCreateUpdateDto trainerDto)
    {
        var trainer = new Trainer
        {
            Name = trainerDto.Name,
            Email = trainerDto.Email,
            Phone = trainerDto.Phone,
            Address = trainerDto.Address,
            Expertise = trainerDto.Expertise
        };

        _context.Trainers.Add(trainer);
        await _context.SaveChangesAsync();

        // Mapping Model yang sudah tersimpan kembali ke DTO Output
        var resultDto = new TrainerDto
        {
            Id = trainer.Id,
            Name = trainer.Name,
            Email = trainer.Email,
            Phone = trainer.Phone,
            Address = trainer.Address,
            Expertise = trainer.Expertise,
            Courses = new List<CourseSimpleDto>()
        };

        // BARIS PERBAIKAN: Merujuk ke fungsi GetTrainer(int id)
        return CreatedAtAction(nameof(GetTrainer), new { id = resultDto.Id }, resultDto);
    }

    // ------------------------------------
    // UPDATE (U) dan DELETE (D)
    // ------------------------------------
    // ... (Tambahkan metode PutTrainer dan DeleteTrainer yang sudah Anda buat sebelumnya)
}