using HealthCare.Data;
using HealthCare.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Controllers
{
    public class DoctorsController : Controller
    {
        private readonly HealthCareContext _context;
        public DoctorsController(HealthCareContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var doctor = await _context.Doctors.ToListAsync();
            return View(doctor);
        }
        public async Task<IActionResult> Details(int id)
        {
            var doctor = await _context.Doctors
                .Include(d => d.Appointments)
                .ThenInclude(a => a.Patient)
                .FirstOrDefaultAsync(d => d.Id == id);
            if (doctor == null)
                return NotFound();
            return View(doctor);
        }

        public IActionResult Create()
        {
            ViewBag.Specialities = new SelectList(
                _context.Specialities.Where(s => s.Active),
                "Name"
            );

            return View();
        }


        [HttpPost]

        public async Task<IActionResult> Create(Models.Doctor doctor)
        {
            if (!ModelState.IsValid)
            {

                ViewBag.Specialities = new SelectList(
                    _context.Specialities.Where(s => s.Active),
                    "Id",
                    "Name"
                );
                return View(doctor);
            }


            doctor.Active = true;
            doctor.CreatedAt = DateTime.Now;


            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync();


            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(d => d.Id == id && d.Active);

            if (doctor == null) return NotFound();

            ViewBag.Specialities = new SelectList(
                _context.Specialities.Where(s => s.Active), "Id", "Name", doctor.SpecialityId);

            return View(doctor);
        }

        [HttpPost]
      
        public async Task<IActionResult> Edit(int id, Doctor doctor)
        {
            if (id != doctor.Id) return NotFound();

            if (ModelState.IsValid)
            {
                ViewBag.Specialities = new SelectList(
                    _context.Specialities.Where(s => s.Active), "Id", "Name", doctor.SpecialityId);
                return View(doctor);
            }

            var dbDoctor = await _context.Doctors.FirstOrDefaultAsync(d => d.Id == id && d.Active);
            if (dbDoctor == null) return NotFound();

            dbDoctor.Name = doctor.Name;
            dbDoctor.LicenseNumber = doctor.LicenseNumber;
            dbDoctor.SpecialityId = doctor.SpecialityId;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

      
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var doctor = await _context.Doctors.FindAsync(id); 

            if (doctor == null) return NotFound();

            return View(doctor);
        }

        [HttpPost, ActionName("Delete")]
      
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id); 

            if (doctor != null)
            {
                doctor.Active = false; 

                _context.Update(doctor);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }



    }
}
