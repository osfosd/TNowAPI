using TripNowAPI.Data.Repository;
using TripNowAPI.Models;

namespace TripNowAPI.Data.UOW
{
    public class UOW : IUOW
    {
        private readonly AppDbContext _context;
        public IRepository<ReservationModel> ReservationRepository { get; set; }

        public UOW(AppDbContext context) { 
            _context = context ?? throw new ArgumentNullException(nameof(context)); ;
            ReservationRepository = ReservationRepository ?? new Repository<ReservationModel>(_context);
        }

        public async Task<int> CommitAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
