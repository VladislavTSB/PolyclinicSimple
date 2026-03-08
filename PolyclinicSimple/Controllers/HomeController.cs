using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PolyclinicSimple.Data;
using Microsoft.Extensions.Caching.Memory;

namespace PolyclinicSimple.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;

        public HomeController(ApplicationDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        public async Task<IActionResult> Index()
        {
            // Кэшируем счетчики на 5 минут
            if (!_cache.TryGetValue("DoctorsCount", out int doctorsCount))
            {
                doctorsCount = await _context.Doctors.CountAsync();
                _cache.Set("DoctorsCount", doctorsCount, TimeSpan.FromMinutes(5));
            }

            if (!_cache.TryGetValue("PatientsCount", out int patientsCount))
            {
                patientsCount = await _context.Patients.CountAsync();
                _cache.Set("PatientsCount", patientsCount, TimeSpan.FromMinutes(5));
            }

            if (!_cache.TryGetValue("AppointmentsCount", out int appointmentsCount))
            {
                appointmentsCount = await _context.Appointments.CountAsync();
                _cache.Set("AppointmentsCount", appointmentsCount, TimeSpan.FromMinutes(5));
            }

            ViewBag.DoctorsCount = doctorsCount;
            ViewBag.PatientsCount = patientsCount;
            ViewBag.AppointmentsCount = appointmentsCount;

            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}