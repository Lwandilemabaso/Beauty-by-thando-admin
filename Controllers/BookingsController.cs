using BeautyByThandoAdmin.Models;
using Microsoft.AspNetCore.Mvc;

namespace BeautyByThandoAdmin.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BookingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateBooking(Appointment appointment)
        {
            appointment.Id = 0;
            appointment.Status = "Pending";
            appointment.DepositPaid = false;
            appointment.DateCreated = DateTime.Now;
            appointment.DepositDueDate = appointment.DateCreated.AddHours(48);

            _context.Appointments.Add(appointment);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Booking received successfully.",
                appointmentId = appointment.Id
            });
        }
    }
}