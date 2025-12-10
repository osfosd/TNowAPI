namespace TripNowAPI.Models
{
    public class ReservationModel
    {
        public int Id { get; set; }
        public string? Email { get; set; }   
        public string? Country { get; set; }
        public double Amount { get; set; }
        public string? Status { get; set; }
        public double? RiskScore { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
