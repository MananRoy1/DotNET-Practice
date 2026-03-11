namespace PracticeProject1.DTOs.Owner
{
    public class OwnerTurfDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public decimal PricePerHour { get; set; }
        public int TotalSlots { get; set; }
        public int TotalBookings { get; set; }
    }
}
