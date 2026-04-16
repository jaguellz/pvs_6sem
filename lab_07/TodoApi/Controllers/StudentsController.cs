using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models;

namespace TodoApi.Controllers;

public class StudentsController : Controller
{
    private readonly SchoolContext _context;
    private readonly ILogger<StudentsController> _logger;

    public StudentsController(SchoolContext context, ILogger<StudentsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int? pageIndex)
    {
        ViewData["NameSort"] = string.IsNullOrEmpty(sortOrder) ? "name_desc" : string.Empty;
        ViewData["DateSort"] = sortOrder == "Date" ? "date_desc" : "Date";
        ViewData["CurrentSort"] = sortOrder;

        if (searchString != null)
        {
            pageIndex = 1;
        }
        else
        {
            searchString = currentFilter;
        }

        ViewData["CurrentFilter"] = searchString;

        var students = from s in _context.Students
                       select s;

        if (!string.IsNullOrEmpty(searchString))
        {
            students = students.Where(s => s.LastName.Contains(searchString) || s.FirstMidName.Contains(searchString));
        }

        students = sortOrder switch
        {
            "name_desc" => students.OrderByDescending(s => s.LastName),
            "Date" => students.OrderBy(s => s.EnrollmentDate),
            "date_desc" => students.OrderByDescending(s => s.EnrollmentDate),
            _ => students.OrderBy(s => s.LastName)
        };

        return View(await PaginatedList<Student>.CreateAsync(students.AsNoTracking(), pageIndex ?? 1, 3));
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var student = await _context.Students
            .Include(s => s.Enrollments)
                .ThenInclude(e => e.Course)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.ID == id);

        if (student == null)
        {
            return NotFound();
        }

        return View(student);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("LastName,FirstMidName,EnrollmentDate")] Student student)
    {
        if (await TryUpdateModelAsync(student, string.Empty, s => s.FirstMidName, s => s.LastName, s => s.EnrollmentDate))
        {
            _context.Add(student);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(student);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var student = await _context.Students.FindAsync(id);
        if (student == null)
        {
            return NotFound();
        }

        return View(student);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("ID,LastName,FirstMidName,EnrollmentDate")] Student student)
    {
        if (id != student.ID)
        {
            return NotFound();
        }

        var studentToUpdate = await _context.Students.FindAsync(id);
        if (studentToUpdate == null)
        {
            return NotFound();
        }

        if (await TryUpdateModelAsync(studentToUpdate, string.Empty, s => s.FirstMidName, s => s.LastName, s => s.EnrollmentDate))
        {
            try
            {
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Edit failed for student {ID}", id);
                ModelState.AddModelError(string.Empty, "Unable to save changes. Try again, and if the problem persists, see your system administrator.");
            }
        }

        return View(studentToUpdate);
    }

    public async Task<IActionResult> Delete(int? id, bool? saveChangesError = false)
    {
        if (id == null)
        {
            return NotFound();
        }

        var student = await _context.Students.AsNoTracking().FirstOrDefaultAsync(m => m.ID == id);
        if (student == null)
        {
            return NotFound();
        }

        if (saveChangesError.GetValueOrDefault())
        {
            ViewData["ErrorMessage"] = "Delete failed. Try again, and if the problem persists see your system administrator.";
        }

        return View(student);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student == null)
        {
            return RedirectToAction(nameof(Index));
        }

        try
        {
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Delete failed for student {ID}", id);
            return RedirectToAction(nameof(Delete), new { id, saveChangesError = true });
        }
    }
}
