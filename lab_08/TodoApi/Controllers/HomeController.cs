using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models.SchoolViewModels;

namespace TodoApi.Controllers;

public class HomeController : Controller
{
    private readonly SchoolContext _context;
    private readonly ILogger<HomeController> _logger;

    public HomeController(SchoolContext context, ILogger<HomeController> logger)
    {
        _context = context;
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public async Task<ActionResult> About()
    {
        IQueryable<EnrollmentDateGroup> data =
            from student in _context.Students
            group student by student.EnrollmentDate into dateGroup
            select new EnrollmentDateGroup
            {
                EnrollmentDate = dateGroup.Key,
                StudentCount = dateGroup.Count()
            };

        return View(await data.AsNoTracking().ToListAsync());
    }
}
