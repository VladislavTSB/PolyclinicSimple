using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PolyclinicSimple.Data;
using PolyclinicSimple.Models;
using System.Security.Claims;
using Microsoft.Extensions.Caching.Memory;

namespace PolyclinicSimple.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;

        public AppointmentController(ApplicationDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        [Authorize(Roles = "admin,doctor")]
        public async Task<IActionResult> Index()
        {
            var appointments = await _context.Appointments
                .OrderByDescending(a => a.AppointmentDate)
                .AsNoTracking()
                .ToListAsync();

            var viewModel = new List<AppointmentViewModel>();

            foreach (var a in appointments)
            {
                var patient = await _context.Patients.AsNoTracking().FirstOrDefaultAsync(p => p.Id == a.PatientId);
                var doctor = await _context.Doctors.AsNoTracking().FirstOrDefaultAsync(d => d.Id == a.DoctorId);

                viewModel.Add(new AppointmentViewModel
                {
                    Id = a.Id,
                    PatientName = patient?.Name ?? "Неизвестно",
                    DoctorName = doctor?.Name ?? "Неизвестно",
                    DoctorSpecialization = doctor?.Specialization ?? "-",
                    AppointmentDate = a.AppointmentDate,
                    AppointmentTime = a.AppointmentTime,
                    Status = a.Status,
                    Reason = a.Reason
                });
            }

            return View(viewModel);
        }

        [Authorize(Roles = "patient")]
        public async Task<IActionResult> MyAppointments()
        {
            var userName = User.Identity?.Name;
            if (string.IsNullOrEmpty(userName))
            {
                return RedirectToAction("Login", "Account");
            }

            var patients = await _context.Patients.AsNoTracking().ToListAsync();
            var patient = patients.FirstOrDefault(p =>
                p.Name != null && p.Name.Contains(userName, StringComparison.OrdinalIgnoreCase));

            int patientId = patient?.Id ?? 1;

            var appointments = await _context.Appointments
                .Where(a => a.PatientId == patientId)
                .OrderByDescending(a => a.AppointmentDate)
                .AsNoTracking()
                .ToListAsync();

            var viewModel = new List<AppointmentViewModel>();

            foreach (var a in appointments)
            {
                var doctor = await _context.Doctors.AsNoTracking().FirstOrDefaultAsync(d => d.Id == a.DoctorId);

                viewModel.Add(new AppointmentViewModel
                {
                    Id = a.Id,
                    DoctorName = doctor?.Name ?? "Неизвестно",
                    DoctorSpecialization = doctor?.Specialization ?? "-",
                    AppointmentDate = a.AppointmentDate,
                    AppointmentTime = a.AppointmentTime,
                    Status = a.Status,
                    Reason = a.Reason
                });
            }

            return View(viewModel);
        }

        [Authorize(Roles = "doctor,registrar,patient")]
        public async Task<IActionResult> Create()
        {
            ViewBag.Doctors = await _context.Doctors.AsNoTracking().ToListAsync();

            if (User.IsInRole("patient"))
            {
                var userName = User.Identity?.Name;
                if (!string.IsNullOrEmpty(userName))
                {
                    var patients = await _context.Patients.AsNoTracking().ToListAsync();
                    var patient = patients.FirstOrDefault(p =>
                        p.Name != null && p.Name.Contains(userName, StringComparison.OrdinalIgnoreCase));

                    ViewBag.PatientId = patient?.Id ?? 0;
                }
                ViewBag.IsPatient = true;
            }
            else
            {
                ViewBag.Patients = await _context.Patients.AsNoTracking().ToListAsync();
                ViewBag.IsPatient = false;
            }

            return View();
        }

        [HttpPost]
        [Authorize(Roles = "doctor,registrar,patient")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Appointment model, string time)
        {
            if (TimeSpan.TryParse(time, out TimeSpan appointmentTime))
            {
                model.AppointmentTime = appointmentTime;
            }

            model.Status = "Запланирован";
            _context.Add(model);
            await _context.SaveChangesAsync();

            // Очищаем кэш
            _cache.Remove("AppointmentsCount");

            TempData["Success"] = "Запись успешно создана!";

            if (User.IsInRole("patient"))
            {
                return RedirectToAction("MyAppointments");
            }
            if (User.IsInRole("registrar"))
            {
                return RedirectToAction("Create");
            }
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null) return NotFound();

            ViewBag.Doctors = await _context.Doctors.AsNoTracking().ToListAsync();
            ViewBag.Patients = await _context.Patients.AsNoTracking().ToListAsync();
            return View(appointment);
        }

        [HttpPost]
        [Authorize(Roles = "admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Appointment model, string time)
        {
            if (id != model.Id) return NotFound();

            if (TimeSpan.TryParse(time, out TimeSpan appointmentTime))
            {
                model.AppointmentTime = appointmentTime;
            }

            if (ModelState.IsValid)
            {
                _context.Update(model);
                await _context.SaveChangesAsync();
                _cache.Remove("AppointmentsCount");
                TempData["Success"] = "Запись обновлена!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Doctors = await _context.Doctors.AsNoTracking().ToListAsync();
            ViewBag.Patients = await _context.Patients.AsNoTracking().ToListAsync();
            return View(model);
        }

        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null) return NotFound();

            var patient = await _context.Patients.FindAsync(appointment.PatientId);
            var doctor = await _context.Doctors.FindAsync(appointment.DoctorId);

            ViewBag.PatientName = patient?.Name ?? "Неизвестно";
            ViewBag.DoctorName = doctor?.Name ?? "Неизвестно";

            return View(appointment);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment != null)
            {
                _context.Appointments.Remove(appointment);
                await _context.SaveChangesAsync();
                _cache.Remove("AppointmentsCount");
                TempData["Success"] = "Запись удалена!";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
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