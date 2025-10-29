using System.Diagnostics;
using IPTS.Models;
using IPTS.Services;
using IPTS.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IPTS.Controllers
{
    public class HomeController(UserService userService) : Controller
    {
        private readonly UserService _userService = userService;

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult About()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Therapies(string search = "", string sort = "name", string specialty = "")
        {
            // Fetch all doctors
            var doctors = await _userService.GetAllAsync<DoctorViewModel>(u => u.Include(u=> u.Doctor).Where(u => u.Doctor != null && u.Status == Models.Enums.EnUserStatus.Active));

            // Filter by search
            if (!string.IsNullOrWhiteSpace(search))
            {
                doctors = doctors.Where(d =>
                    d.FullName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    d.Specialty.Contains(search, StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }

            // Filter by specialty
            if (!string.IsNullOrWhiteSpace(specialty))
            {
                doctors = doctors.Where(d => d.Specialty == specialty).ToList();
            }

            // - Sort -
            doctors = sort switch
            {
                "rating" => [.. doctors.OrderByDescending(d => d.Rating)],
                "experience" => [.. doctors.OrderByDescending(d => d.YearsOfExperience)],
                "availability" => [.. doctors.OrderByDescending(d => d.IsAvailable)],
                _ => [.. doctors.OrderBy(d => d.FullName)]
            };

            return View(doctors);
        }

    }
}
