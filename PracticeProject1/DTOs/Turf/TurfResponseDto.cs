namespace PracticeProject1.DTOs.Turf
{
    public class TurfResponseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public decimal PricePerHour { get; set; }
        public string ImageUrl { get; set; }
        public double Rating { get; set; }
    }
}
