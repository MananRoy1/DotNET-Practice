namespace PracticeProject1.DTOs.Review
{
    public class CreateReviewDto
    {
            public Guid TurfId { get; set; }
            public int Rating { get; set; }
            public string Comment { get; set; }
    }
}
