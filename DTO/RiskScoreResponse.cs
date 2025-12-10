using Microsoft.OpenApi.Any;

namespace TripNowAPI.DTO
{
    public class RiskScoreResponse
    {
        public double riskScore { get; set; }
        public string status { get; set; }
        public Object errors { get; set; }
    }
}
