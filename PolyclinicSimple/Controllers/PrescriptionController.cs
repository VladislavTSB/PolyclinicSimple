using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PolyclinicSimple.Data;
using PolyclinicSimple.Models;

namespace PolyclinicSimple.Controllers
{
    public class PrescriptionController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PrescriptionController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "admin,doctor")]
        public async Task<IActionResult> Index()
        {
            var prescriptions = await _context.Prescriptions
                .OrderByDescending(p => p.Id)
                .ToListAsync();

            var viewModel = new List<PrescriptionViewModel>();

            foreach (var p in prescriptions)
            {
                var patient = await _context.Patients.FindAsync(p.PatientId);
                var doctor = await _context.Doctors.FindAsync(p.DoctorId);

                viewModel.Add(new PrescriptionViewModel
                {
                    Id = p.Id,
                    PatientName = patient?.Name ?? "Неизвестно",
                    DoctorName = doctor?.Name ?? "Неизвестно",
                    Diagnosis = p.Diagnosis,
                    Medication = p.Medication,
                    Dosage = p.Dosage,
                    Instructions = p.Instructions
                });
            }

            return View(viewModel);
        }

        [Authorize(Roles = "patient")]
        public async Task<IActionResult> MyPrescriptions()
        {
            var userName = User.Identity?.Name;
            var patients = await _context.Patients.ToListAsync();
            var patient = patients.FirstOrDefault(p =>
                p.Name != null && p.Name.Contains(userName ?? "", StringComparison.OrdinalIgnoreCase));

            int patientId = patient?.Id ?? 1;

            var prescriptions = await _context.Prescriptions
                .Where(p => p.PatientId == patientId)
                .OrderByDescending(p => p.Id)
                .ToListAsync();

            var viewModel = new List<PrescriptionViewModel>();

            foreach (var p in prescriptions)
            {
                var doctor = await _context.Doctors.FindAsync(p.DoctorId);

                viewModel.Add(new PrescriptionViewModel
                {
                    Id = p.Id,
                    DoctorName = doctor?.Name ?? "Неизвестно",
                    Diagnosis = p.Diagnosis,
                    Medication = p.Medication,
                    Dosage = p.Dosage,
                    Instructions = p.Instructions
                });
            }

            return View(viewModel);
        }

        [Authorize(Roles = "doctor")]
        public async Task<IActionResult> Create()
        {
            ViewBag.Patients = await _context.Patients.ToListAsync();
            ViewBag.Diagnoses = await _context.Diagnoses.ToListAsync();
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "doctor")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Prescription model)
        {
            if (ModelState.IsValid)
            {
                var doctor = await _context.Doctors.FirstOrDefaultAsync();
                if (doctor != null)
                {
                    model.DoctorId = doctor.Id;
                }

                _context.Add(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Рецепт выписан!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Patients = await _context.Patients.ToListAsync();
            ViewBag.Diagnoses = await _context.Diagnoses.ToListAsync();
            return View(model);
        }

        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var prescription = await _context.Prescriptions.FindAsync(id);
            if (prescription == null) return NotFound();

            ViewBag.Patients = await _context.Patients.ToListAsync();
            ViewBag.Diagnoses = await _context.Diagnoses.ToListAsync();
            return View(prescription);
        }

        [HttpPost]
        [Authorize(Roles = "admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Prescription model)
        {
            if (id != model.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Рецепт обновлен!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Patients = await _context.Patients.ToListAsync();
            ViewBag.Diagnoses = await _context.Diagnoses.ToListAsync();
            return View(model);
        }

        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var prescription = await _context.Prescriptions.FindAsync(id);
            if (prescription == null) return NotFound();

            var patient = await _context.Patients.FindAsync(prescription.PatientId);
            var doctor = await _context.Doctors.FindAsync(prescription.DoctorId);

            ViewBag.PatientName = patient?.Name ?? "Неизвестно";
            ViewBag.DoctorName = doctor?.Name ?? "Неизвестно";

            return View(prescription);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var prescription = await _context.Prescriptions.FindAsync(id);
            if (prescription != null)
            {
                _context.Prescriptions.Remove(prescription);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Рецепт удален!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}