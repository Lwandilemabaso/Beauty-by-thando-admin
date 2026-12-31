using BeautyByThandoAdmin.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace BeautyByThandoAdmin.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        private async Task CancelExpiredAppointments()
        {
            var expiredAppointments = await _context.Appointments
                .Where(a => a.Status == "Pending"
                            && !a.DepositPaid
                            && a.DepositDueDate <= DateTime.Now)
                .ToListAsync();

            foreach (var appointment in expiredAppointments)
            {
                appointment.Status = "Cancelled";
            }

            if (expiredAppointments.Any())
            {
                await _context.SaveChangesAsync();
            }
        }
        public async Task<IActionResult> Index()
        {
            await CancelExpiredAppointments();
           
            var appointments = await _context.Appointments.ToListAsync();
           

            ViewBag.TotalAppointments = appointments.Count;

            ViewBag.PendingAppointments = appointments.Count(a => a.Status == "Pending");

            ViewBag.ConfirmedAppointments = appointments.Count(a => a.Status == "Confirmed");

            ViewBag.CancelledAppointments = appointments.Count(a => a.Status == "Cancelled");
            var upcomingAppointments = await _context.Appointments
           .Where(a => a.AppointmentDate >= DateTime.Today
        && a.Status != "Cancelled")
          .OrderBy(a => a.AppointmentDate)
          .ThenBy(a => a.AppointmentTime)
          .Take(5)
          .ToListAsync();

            ViewBag.UpcomingAppointments = upcomingAppointments;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public async Task<IActionResult> Appointments()
        {
            await CancelExpiredAppointments();
            var appointments = await _context.Appointments
                .OrderBy(a => a.AppointmentDate)
                .ToListAsync();

            return View(appointments);
        }

        public async Task<IActionResult> AppointmentDetails(int id)
        {
            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null)
            {
                return NotFound();
            } 

            return View(appointment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkDepositAsPaid(int id)
        {
            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null)
            {
                return NotFound();
            }

            appointment.DepositPaid = true;

            await _context.SaveChangesAsync();

            return RedirectToAction("AppointmentDetails", new { id = id });
        }

        public async Task<IActionResult> EditAppointment(int id)
        {
            var appointment = await _context.Appointments
                .FindAsync(id);

            if (appointment == null)
            {
                return NotFound();
            }

            return View(appointment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditAppointment(int id, Appointment appointment)
        {
            if (id != appointment.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existingAppointment = await _context.Appointments.FindAsync(id);

                if (existingAppointment == null)
                {
                    return NotFound();
                }

                existingAppointment.ClientName = appointment.ClientName;
                existingAppointment.PhoneNumber = appointment.PhoneNumber;
                existingAppointment.Service = appointment.Service;
                existingAppointment.AppointmentDate = appointment.AppointmentDate;
                existingAppointment.AppointmentTime = appointment.AppointmentTime;
                existingAppointment.ServicePrice = appointment.ServicePrice;
                existingAppointment.DepositAmount = appointment.DepositAmount;
                existingAppointment.SpecialNotes = appointment.SpecialNotes;

                await _context.SaveChangesAsync();

                return RedirectToAction("AppointmentDetails", new { id = id });
            }

            return View(appointment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmAppointment(int id)
        {
            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null)
            {
                return NotFound();
            }

            if (!appointment.DepositPaid)
            {
                TempData["ErrorMessage"] = "The appointment cannot be confirmed until the deposit has been verified.";
                return RedirectToAction("AppointmentDetails", new { id = id });
            }

            appointment.Status = "Confirmed";

            await _context.SaveChangesAsync();

            return RedirectToAction("AppointmentDetails", new { id = id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelAppointment(int id)
        {
            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null)
            {
                return NotFound();
            }

            appointment.Status = "Cancelled";

            await _context.SaveChangesAsync();

            return RedirectToAction("AppointmentDetails", new { id = id });

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RestoreAppointment(int id)
        {
            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null)
            {
                return NotFound();
            }

            appointment.Status = "Pending";

            await _context.SaveChangesAsync();

            return RedirectToAction("AppointmentDetails", new { id = id });
        }

        public IActionResult CreateAppointment()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAppointment(Appointment appointment)
        {
            if (ModelState.IsValid)
            {
                appointment.Status = "Pending";
                appointment.DepositPaid = false;
                appointment.DateCreated = DateTime.Now;
                appointment.DepositDueDate = appointment.DateCreated.AddHours(48);

                _context.Appointments.Add(appointment);

                await _context.SaveChangesAsync();

                return RedirectToAction("Appointments");
            }

            return View(appointment);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}