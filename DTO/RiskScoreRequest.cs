namespace TripNowAPI.DTO
{
    public class RiskScoreRequest
    {
        public string customerEmail { get; set; }
        public string tripCountry { get; set; }
        public double amount { get; set; }
    }
}
