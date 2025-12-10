using Microsoft.AspNetCore.Mvc;
using System.Collections;
using TripNowAPI.DTO;
using TripNowAPI.Interfaces;

namespace TripNowAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReservationController : ControllerBase
    {
        private readonly ILogger<ReservationController> _logger;
        private readonly IReservationService _reservationService;
        public ReservationController(ILogger<ReservationController> logger, IReservationService reservationService)
        {
            _logger = logger;
            _reservationService = reservationService;
        }

        [HttpPost("add")]
        public async Task<IActionResult> addReservation(ReservationRequest reservation)
        {
            try
            {
                _logger.LogInformation($"Add a new reservation");
                var response = await _reservationService.AddReservation(reservation);
                return Ok(response);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error in ReservationController (addReservation)");
                return StatusCode(500, ex.Message);
            }

        }

        [HttpGet("list")]
        public async Task<IActionResult> getAllReservations()
        {
            try
            {
                _logger.LogInformation($"Receive a list of reservations");
                var response = await _reservationService.GetAllReservations();
                return Ok(response);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error in ReservationController (getAllReservations)");
                return StatusCode(500, ex.Message);
            }

        }

        [HttpGet("{id}")]
        public async Task<IActionResult> getReservation(int id)
        {
            try
            {
                _logger.LogInformation($"Receive a reservation by ID");
                var response = await _reservationService.GetReservation(id);
                return Ok(response);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error in ReservationController (getReservation)");
                return StatusCode(500, ex.Message);
            }

        }
    }
}
