using TripNowAPI.DTO;
using TripNowAPI.Models;

namespace TripNowAPI.Helpers
{
    public class Mapper : AutoMapper.Profile
    {        
        public Mapper() {
            CreateMap<ReservationResponse, ReservationModel>().ReverseMap();
            CreateMap<ReservationRequest, ReservationModel>().ReverseMap();
        }
    }
}
