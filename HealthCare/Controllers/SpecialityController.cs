using HealthCare.Data;
using HealthCare.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Controllers
{
  
    public class SpecialityController : Controller
    {
        private readonly HealthCareContext _context;
        public SpecialityController(HealthCareContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var specialities = await _context.Specialities
                .Where(s => s.Active) 
                .ToListAsync();

            return View(specialities);
        }
        public IActionResult create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Speciality speciality)
        {
            if (ModelState.IsValid)
                return View(speciality);

            speciality.Active = true;
            speciality.CreatedAt = DateTime.Now;

            _context.Specialities.Add(speciality);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var speciality = await _context.Specialities.FindAsync(id);
            if (speciality == null) return NotFound();

            return View(speciality);
        }
        [HttpPost]
      
        public async Task<IActionResult> Edit(int id, Speciality speciality)
        {
            if (id != speciality.Id) return NotFound();

            if (ModelState.IsValid)
                return View(speciality);

            var dbSpeciality = await _context.Specialities.FindAsync(id);
            if (dbSpeciality == null) return NotFound();

            dbSpeciality.Name = speciality.Name;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
     
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var speciality = await _context.Specialities.FindAsync(id);
            if (speciality == null) return NotFound();

            return View(speciality);
        }

      
        [HttpPost, ActionName("Delete")]

        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var speciality = await _context.Specialities.FindAsync(id);
            if (speciality != null)
            {
                speciality.Active = false;
                _context.Update(speciality);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}

    
