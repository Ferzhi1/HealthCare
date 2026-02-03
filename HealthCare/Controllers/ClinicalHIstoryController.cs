using HealthCare.Data;
using HealthCare.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Controllers
{
    public class ClinicalHistoriesController : Controller
    {
        private readonly HealthCareContext _context;

        public ClinicalHistoriesController(HealthCareContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> Details(int patientId)
        {
            var history = await _context.ClinicalHistories
                .Include(h => h.Patient)
                .FirstOrDefaultAsync(h =>
                    h.PatientId == patientId &&
                    h.Active &&
                    h.Patient.Active);

            if (history == null)
                return NotFound();

            return View(history);
        }


        public async Task<IActionResult> Edit(int patientId)
        {
            var history = await _context.ClinicalHistories
                .FirstOrDefaultAsync(h => h.PatientId == patientId && h.Active);

            if (history == null)
                return NotFound();

            return View(history);
        }
        [HttpPost]
      
        public async Task<IActionResult> Edit(ClinicalHistory history)
        {
            if (ModelState.IsValid)
                return View(history);

            var dbHistory = await _context.ClinicalHistories
                .FirstOrDefaultAsync(h => h.Id == history.Id && h.Active);

            if (dbHistory == null)
                return NotFound();

            dbHistory.BloodType = history.BloodType;
            dbHistory.Allergies = history.Allergies;
            dbHistory.MedicalConditions = history.MedicalConditions;
            dbHistory.FamilyMedicalHistory = history.FamilyMedicalHistory;
            dbHistory.Observations = history.Observations;

            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Patients");
        }



    }
}
