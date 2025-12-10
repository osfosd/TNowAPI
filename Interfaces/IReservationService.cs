using TripNowAPI.DTO;

namespace TripNowAPI.Interfaces
{
    public interface IReservationService
    {
        Task<bool> AddReservation(ReservationRequest reservation);
        Task<ICollection<ReservationResponse>> GetAllReservations();
        Task<ReservationResponse> GetReservation(int id);
    }
}
