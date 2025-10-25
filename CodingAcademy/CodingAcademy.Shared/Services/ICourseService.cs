using CodingAcademy.Backend.DTOs;
using CodingAcademy.Shared.DTOs;

namespace CodingAcademy.Shared.Services
{
    public interface ICourseService
    {
        // Read All
        Task<List<CourseDto>?> GetCoursesAsync();
        // Read By ID
        Task<CourseDto?> GetCourseByIdAsync(int id);
        // Create
        Task<CourseDto?> CreateCourseAsync(CourseCreateUpdateDto course);
        // Update
        Task UpdateCourseAsync(int id, CourseCreateUpdateDto course);
        // Delete
        Task DeleteCourseAsync(int id);
    }
}