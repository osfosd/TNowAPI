using AutoMapper;
using System.Net.Http.Headers;
using TripNowAPI.Data.UOW;
using TripNowAPI.DTO;
using TripNowAPI.Interfaces;
using TripNowAPI.Models;

namespace TripNowAPI.Services
{
    public class ReservationService : IReservationService
    {
        private readonly IUOW _uow;
        private readonly IMapper _mapper;
        public IConfiguration _configuration { get; }
        public ReservationService(IUOW uow, IMapper mapper, IConfiguration configuration)
        {
            _uow = uow;
            _mapper = mapper;
            _configuration = configuration;
        }

        public async Task<bool> AddReservation(ReservationRequest reservation)
        {
            try
            {
                var saved = await _uow.ReservationRepository.GetByAsync
                (
                    p =>
                        p.Email == reservation.email &&
                        p.Amount == reservation.amount &&
                        p.Country == reservation.country
                );

                if (saved != null)
                    throw new Exception("The reservation already exists in the system");

                var riskEvaluationEndpoint = _configuration["RiskEvaluationEndpoint"];
                var body = new RiskScoreRequest
                {
                    customerEmail = reservation.email,
                    tripCountry = reservation.country,
                    amount = reservation.amount
                };

                using var httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Accept.ParseAdd("application/json");

                using var response = await httpClient.PostAsJsonAsync(riskEvaluationEndpoint, body);
                var riskScore = await response.Content.ReadFromJsonAsync<RiskScoreResponse>();

                var reservationModel = _mapper.Map<ReservationModel>(reservation);
                reservationModel.CreatedAt = DateTime.UtcNow;
                reservationModel.UpdatedAt = DateTime.UtcNow;

                if (riskScore != null && riskScore.errors == null)
                {
                    reservationModel.Status = riskScore.status;
                    reservationModel.RiskScore = riskScore.riskScore;
                }

                await _uow.ReservationRepository.AddAsync(reservationModel);
                int success = await _uow.CommitAsync();

                return success == 1 ? true : false;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<ICollection<ReservationResponse>> GetAllReservations()
        {
            try
            {
                var reservations = await _uow.ReservationRepository.GetAll();
                return _mapper.Map<ICollection<ReservationResponse>>(reservations);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<ReservationResponse> GetReservation(int id)
        {
            try
            {
                var reservation = await _uow.ReservationRepository.GetByAsync(x => x.Id == id);
                return _mapper.Map<ReservationResponse>(reservation);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
