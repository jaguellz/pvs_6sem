using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models;
using TodoApi.Models.SchoolViewModels;

namespace TodoApi.Controllers;

public class InstructorsController : Controller
{
    private readonly SchoolContext _context;
    private readonly ILogger<InstructorsController> _logger;

    public InstructorsController(SchoolContext context, ILogger<InstructorsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IActionResult> Index(int? id, int? courseID)
    {
        var viewModel = new InstructorIndexData
        {
            Instructors = await _context.Instructors
                .Include(i => i.OfficeAssignment)
                .Include(i => i.Courses)
                    .ThenInclude(c => c.Department)
                .OrderBy(i => i.LastName)
                .ToListAsync()
        };

        if (id != null)
        {
            ViewData["InstructorID"] = id.Value;
            var instructor = viewModel.Instructors.Single(i => i.ID == id.Value);
            viewModel.Courses = instructor.Courses;
        }

        if (courseID != null)
        {
            ViewData["CourseID"] = courseID.Value;
            viewModel.Enrollments = await _context.Enrollments
                .Where(e => e.CourseID == courseID.Value)
                .Include(e => e.Student)
                .ToListAsync();
        }

        return View(viewModel);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var instructor = await _context.Instructors
            .Include(i => i.OfficeAssignment)
            .Include(i => i.Courses)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.ID == id);

        if (instructor == null)
        {
            return NotFound();
        }

        return View(instructor);
    }

    public IActionResult Create()
    {
        var instructor = new Instructor();
        PopulateAssignedCourseData(instructor);
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("LastName,FirstMidName,HireDate")] Instructor instructor, string[] selectedCourses)
    {
        if (selectedCourses.Length > 0)
        {
            instructor.Courses = new List<Course>();
            foreach (var course in selectedCourses)
            {
                var courseToAdd = await _context.Courses.FindAsync(int.Parse(course));
                if (courseToAdd != null)
                {
                    instructor.Courses.Add(courseToAdd);
                }
            }
        }

        if (ModelState.IsValid)
        {
            _context.Add(instructor);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        PopulateAssignedCourseData(instructor);
        return View(instructor);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var instructor = await _context.Instructors
            .Include(i => i.OfficeAssignment)
            .Include(i => i.Courses)
            .FirstOrDefaultAsync(m => m.ID == id);

        if (instructor == null)
        {
            return NotFound();
        }

        PopulateAssignedCourseData(instructor);
        return View(instructor);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, string[] selectedCourses)
    {
        if (id == null)
        {
            return NotFound();
        }

        var instructorToUpdate = await _context.Instructors
            .Include(i => i.OfficeAssignment)
            .Include(i => i.Courses)
            .FirstOrDefaultAsync(m => m.ID == id);

        if (instructorToUpdate == null)
        {
            return NotFound();
        }

        if (await TryUpdateModelAsync(instructorToUpdate, string.Empty, i => i.FirstMidName, i => i.LastName, i => i.HireDate, i => i.OfficeAssignment))
        {
            if (string.IsNullOrWhiteSpace(instructorToUpdate.OfficeAssignment?.Location))
            {
                instructorToUpdate.OfficeAssignment = null;
            }

            UpdateInstructorCourses(selectedCourses, instructorToUpdate);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty, "Unable to save changes.");
                _logger.LogWarning("Unable to save instructor {InstructorId}", id);
                PopulateAssignedCourseData(instructorToUpdate);
                return View(instructorToUpdate);
            }

            return RedirectToAction(nameof(Index));
        }

        UpdateInstructorCourses(selectedCourses, instructorToUpdate);
        PopulateAssignedCourseData(instructorToUpdate);
        return View(instructorToUpdate);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var instructor = await _context.Instructors
            .Include(i => i.OfficeAssignment)
            .Include(i => i.Courses)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.ID == id);

        if (instructor == null)
        {
            return NotFound();
        }

        return View(instructor);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var instructor = await _context.Instructors.Include(i => i.Courses).FirstOrDefaultAsync(m => m.ID == id);
        if (instructor == null)
        {
            return RedirectToAction(nameof(Index));
        }

        _context.Instructors.Remove(instructor);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private void PopulateAssignedCourseData(Instructor instructor)
    {
        var instructorCourses = new HashSet<int>(instructor.Courses.Select(c => c.CourseID));
        var viewModel = new List<AssignedCourseData>();

        foreach (var course in _context.Courses)
        {
            viewModel.Add(new AssignedCourseData
            {
                CourseID = course.CourseID,
                Title = course.Title,
                Assigned = instructorCourses.Contains(course.CourseID)
            });
        }

        ViewData["Courses"] = viewModel;
    }

    private void UpdateInstructorCourses(string[] selectedCourses, Instructor instructorToUpdate)
    {
        if (selectedCourses.Length == 0)
        {
            instructorToUpdate.Courses = new List<Course>();
            return;
        }

        var selectedCoursesHs = new HashSet<string>(selectedCourses);
        var instructorCourses = new HashSet<int>(instructorToUpdate.Courses.Select(c => c.CourseID));

        foreach (var course in _context.Courses)
        {
            if (selectedCoursesHs.Contains(course.CourseID.ToString()))
            {
                if (!instructorCourses.Contains(course.CourseID))
                {
                    instructorToUpdate.Courses.Add(course);
                }
            }
            else if (instructorCourses.Contains(course.CourseID))
            {
                var courseToRemove = instructorToUpdate.Courses.FirstOrDefault(c => c.CourseID == course.CourseID);
                if (courseToRemove != null)
                {
                    instructorToUpdate.Courses.Remove(courseToRemove);
                }
            }
        }
    }
}
