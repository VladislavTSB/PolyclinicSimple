using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PolyclinicSimple.Data;
using PolyclinicSimple.Models;

namespace PolyclinicSimple.Controllers
{
    public class DoctorController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DoctorController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "admin,registrar,patient")]
        public async Task<IActionResult> Index()
        {
            // AsNoTracking для ускорения чтения
            return View(await _context.Doctors.AsNoTracking().ToListAsync());
        }

        [Authorize(Roles = "admin,doctor")]
        public async Task<IActionResult> AjaxDemo()
        {
            ViewBag.Doctors = await _context.Doctors.AsNoTracking().ToListAsync();
            return View();
        }

        [Authorize(Roles = "admin")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Doctor doctor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(doctor);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Врач успешно добавлен!";
                return RedirectToAction(nameof(Index));
            }
            return View(doctor);
        }

        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null) return NotFound();
            return View(doctor);
        }

        [HttpPost]
        [Authorize(Roles = "admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Doctor doctor)
        {
            if (id != doctor.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(doctor);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Данные врача обновлены!";
                return RedirectToAction(nameof(Index));
            }
            return View(doctor);
        }

        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null) return NotFound();
            return View(doctor);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor != null)
            {
                _context.Doctors.Remove(doctor);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Врач удален!";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAvailableSlots(int doctorId, DateTime date)
        {
            var booked = await _context.Appointments
                .Where(a => a.DoctorId == doctorId && a.AppointmentDate == date)
                .Select(a => a.AppointmentTime.ToString(@"hh\:mm"))
                .AsNoTracking()
                .ToListAsync();

            var allSlots = new List<string>();

            if (date.DayOfWeek == DayOfWeek.Sunday)
                return Json(new List<string>());

            int startHour = 8;
            int endHour = 17;

            if (date.DayOfWeek == DayOfWeek.Saturday)
                endHour = 11;

            for (int hour = startHour; hour <= endHour; hour++)
            {
                allSlots.Add($"{hour:D2}:00");
                allSlots.Add($"{hour:D2}:30");
            }

            var available = allSlots.Except(booked).ToList();
            return Json(available);
        }
    }
}