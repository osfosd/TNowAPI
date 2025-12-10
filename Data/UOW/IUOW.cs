using TripNowAPI.Data.Repository;
using TripNowAPI.Models;

namespace TripNowAPI.Data.UOW
{
    public interface IUOW
    {
        IRepository<ReservationModel> ReservationRepository { get; set; }
        Task<int> CommitAsync();    
    }
}
