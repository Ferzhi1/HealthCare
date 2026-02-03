using HealthCare.Data;
using HealthCare.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Controllers
{
    public class AppointmentsController : Controller
    {
        private readonly HealthCareContext _context;

        public AppointmentsController(HealthCareContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> Index()
        {
            var appointments = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Where(a => a.Active)
                .ToListAsync();

            return View(appointments);
        }


        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var appointment = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null) return NotFound();

            return View(appointment);
        }


        public IActionResult Create()
        {
            ViewBag.Patients = new SelectList(_context.Patients.Where(p => p.Active), "Id", "Name");
            ViewBag.Doctors = new SelectList(_context.Doctors.Where(d => d.Active), "Id", "Name");
            return View();
        }

     
        [HttpPost]
   
        public async Task<IActionResult> Create(Appointment appointment)
        {
            if (ModelState.IsValid)
            {
                ViewBag.Patients = new SelectList(_context.Patients.Where(p => p.Active), "Id", "Name", appointment.PatientId);
                ViewBag.Doctors = new SelectList(_context.Doctors.Where(d => d.Active), "Id", "Name", appointment.DoctorId);
                return View(appointment);
            }

            appointment.Active = true;
            appointment.CreatedAt = DateTime.Now;

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

 
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null) return NotFound();

            ViewBag.Patients = new SelectList(_context.Patients.Where(p => p.Active), "Id", "Name", appointment.PatientId);
            ViewBag.Doctors = new SelectList(_context.Doctors.Where(d => d.Active), "Id", "Name", appointment.DoctorId);

            return View(appointment);
        }

        
        [HttpPost]
     
        public async Task<IActionResult> Edit(int id, Appointment appointment)
        {
            if (id != appointment.Id) return NotFound();

            if (ModelState.IsValid)
            {
                ViewBag.Patients = new SelectList(_context.Patients.Where(p => p.Active), "Id", "Name", appointment.PatientId);
                ViewBag.Doctors = new SelectList(_context.Doctors.Where(d => d.Active), "Id", "Name", appointment.DoctorId);
                return View(appointment);
            }

            var dbAppointment = await _context.Appointments.FindAsync(id);
            if (dbAppointment == null) return NotFound();

            dbAppointment.Date = appointment.Date;
            dbAppointment.Status = appointment.Status;
            dbAppointment.PatientId = appointment.PatientId;
            dbAppointment.DoctorId = appointment.DoctorId;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var appointment = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null) return NotFound();

            return View(appointment);
        }

     
        [HttpPost, ActionName("Delete")]
      
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment != null)
            {
                appointment.Active = false; 
                _context.Update(appointment);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
