using HealthCare.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Controllers
{
    
    public class HomeController : Controller
    {
        private readonly HealthCareContext _context;
      
        public HomeController(HealthCareContext context)
        {
            _context = context;
        }
        [Authorize]
        public async Task<IActionResult> Index()
        {
            var role = HttpContext.Session.GetString("UserRole");
            var userName = HttpContext.Session.GetString("UserName");

            ViewBag.UserName = userName;
            ViewBag.Role = role;

          
            if (role == "admin")
            {
                ViewBag.TotalPatients = await _context.Patients.CountAsync(p => p.Active);
                ViewBag.TotalDoctors = await _context.Doctors.CountAsync(d => d.Active);
                ViewBag.TotalAppointments = await _context.Appointments.CountAsync(a => a.Active);
            }
            else if (role == "doctor")
            {
                // Mostrar solo sus citas
                var userId = HttpContext.Session.GetInt32("UserId");
                var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.Id == userId);
                if (doctor != null)
                {
                    ViewBag.MyAppointments = await _context.Appointments
                        .Include(a => a.Patient)
                        .Where(a => a.DoctorId == doctor.Id && a.Active)
                        .ToListAsync();
                }
            }
            else if (role == "receptionist")
            {
                ViewBag.TotalAppointments = await _context.Appointments.CountAsync(a => a.Active);
            }

            return View();
        }
    }
}

