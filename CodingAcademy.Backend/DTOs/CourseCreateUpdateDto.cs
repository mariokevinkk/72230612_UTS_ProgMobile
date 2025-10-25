namespace CodingAcademy.Backend.DTOs
{
    public class CourseCreateUpdateDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int DurationHours { get; set; }
        public decimal Price { get; set; }

        // Kunci Asing untuk Trainer
        public int TrainerId { get; set; }
    }
}