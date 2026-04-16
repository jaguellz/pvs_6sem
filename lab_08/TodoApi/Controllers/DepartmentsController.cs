using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models;

namespace TodoApi.Controllers
{
    public class DepartmentsController : Controller
    {
        private readonly SchoolContext _context;

        public DepartmentsController(SchoolContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var departments = _context.Departments
                .Include(d => d.Administrator)
                .AsNoTracking();
            return View(await departments.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            string query = "SELECT * FROM Department WHERE DepartmentID = {0}";
            var department = await _context.Departments
                .FromSqlRaw(query, id)
                .Include(d => d.Administrator)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (department == null)
            {
                return NotFound();
            }

            return View(department);
        }

        public IActionResult Create()
        {
            PopulateInstructorsDropDownList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Name,Budget,StartDate,InstructorID")] Department department)
        {
            if (await TryUpdateModelAsync<Department>(
                department, "", d => d.Name, d => d.StartDate, d => d.Budget, d => d.InstructorID))
            {
                _context.Add(department);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            PopulateInstructorsDropDownList(department.InstructorID);
            return View(department);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var department = await _context.Departments
                .Include(d => d.Administrator)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.DepartmentID == id);

            if (department == null)
            {
                return NotFound();
            }

            ViewData["InstructorID"] = new SelectList(
                _context.Instructors, "ID", "FullName", department.InstructorID);

            return View(department);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? id, byte[] rowVersion)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departmentToUpdate = await _context.Departments
                .Include(d => d.Administrator)
                .FirstOrDefaultAsync(m => m.DepartmentID == id);

            if (departmentToUpdate == null)
            {
                Department deletedDepartment = new Department();
                await TryUpdateModelAsync(deletedDepartment, "",
                    d => d.Name, d => d.StartDate, d => d.Budget, d => d.InstructorID);
                ModelState.AddModelError(string.Empty,
                    "Unable to save changes. The department was deleted by another user.");
                ViewData["InstructorID"] = new SelectList(
                    _context.Instructors, "ID", "FullName", deletedDepartment.InstructorID);
                return View(deletedDepartment);
            }

            _context.Entry(departmentToUpdate).Property(d => d.ConcurrencyToken).OriginalValue =
                Guid.Parse(Request.Form["Department.ConcurrencyToken"]);

            departmentToUpdate.ConcurrencyToken = Guid.NewGuid();

            if (await TryUpdateModelAsync(departmentToUpdate, "",
                d => d.Name, d => d.StartDate, d => d.Budget, d => d.InstructorID))
            {
                try
                {
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    var exceptionEntry = ex.Entries.Single();
                    var clientValues = (Department)exceptionEntry.Entity;
                    var databaseEntry = exceptionEntry.GetDatabaseValues();
                    if (databaseEntry == null)
                    {
                        ModelState.AddModelError(string.Empty,
                            "Unable to save changes. The department was deleted by another user.");
                    }
                    else
                    {
                        var dbValues = (Department)databaseEntry.ToObject();

                        if (dbValues.Name != clientValues.Name)
                        {
                            ModelState.AddModelError("Name",
                                $"Current value: {dbValues.Name}");
                        }
                        if (dbValues.StartDate != clientValues.StartDate)
                        {
                            ModelState.AddModelError("StartDate",
                                $"Current value: {dbValues.StartDate:d}");
                        }
                        if (dbValues.Budget != clientValues.Budget)
                        {
                            ModelState.AddModelError("Budget",
                                $"Current value: {dbValues.Budget:c}");
                        }
                        if (dbValues.InstructorID != clientValues.InstructorID)
                        {
                            Instructor dbInstructor = await _context.Instructors
                                .FindAsync(dbValues.InstructorID);
                            ModelState.AddModelError("InstructorID",
                                $"Current value: {dbInstructor?.FullName}");
                        }

                        ModelState.AddModelError(string.Empty,
                            "The record you attempted to edit was modified by another user after you got the original value. " +
                            "The edit operation was cancelled and the current values in the database have been displayed. " +
                            "If you still want to edit this record, click the Save button again.");

                        departmentToUpdate.ConcurrencyToken = dbValues.ConcurrencyToken;
                        ModelState.Remove("Department.ConcurrencyToken");
                    }
                }
            }

            ViewData["InstructorID"] = new SelectList(
                _context.Instructors, "ID", "FullName", departmentToUpdate.InstructorID);
            return View(departmentToUpdate);
        }

        public async Task<IActionResult> Delete(int? id, bool? concurrencyError)
        {
            if (id == null)
            {
                return NotFound();
            }

            var department = await _context.Departments
                .Include(d => d.Administrator)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.DepartmentID == id);

            if (department == null)
            {
                return NotFound();
            }

            if (concurrencyError.GetValueOrDefault())
            {
                ViewData["ConcurrencyErrorMessage"] =
                    "The record you attempted to delete was modified by another user after you got the original values. " +
                    "The delete operation was cancelled and the current values in the database have been displayed. " +
                    "If you still want to delete this record, click the Delete button again.";
            }

            return View(department);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Department department)
        {
            try
            {
                if (await _context.Departments.AnyAsync(m => m.DepartmentID == department.DepartmentID))
                {
                    _context.Departments.Remove(department);
                    await _context.SaveChangesAsync();
                }
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                return RedirectToAction(nameof(Delete), new { concurrencyError = true, id = department.DepartmentID });
            }
        }

        private void PopulateInstructorsDropDownList(object selectedInstructor = null)
        {
            var instructorsQuery = from i in _context.Instructors
                                   orderby i.LastName
                                   select i;
            ViewData["InstructorID"] = new SelectList(
                instructorsQuery.AsNoTracking(), "ID", "FullName", selectedInstructor);
        }
    }
}
