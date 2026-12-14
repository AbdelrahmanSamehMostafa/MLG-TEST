using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MLG_TEST.Data;
using MLG_TEST.Models;
using MLG_TEST.ViewModels;

namespace MLG_TEST.Controllers;

public class EmployeesController : Controller
{
    private readonly AppDbContext _context;

    public EmployeesController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> HiredIn(int year)
    {
        var listEmployees = await _context.Set<Employee>().AsNoTracking()
            .Include(e => e.Department)
            .Where(e => e.HireDate.Year == year)
            .Select(e => new EmployeeListItem
            (
                e.Id,
                e.Name,
                e.Email,
                e.HireDate,
                e.Department != null ? e.Department.Name : null
            ))
            .ToListAsync();

        return View("Index", listEmployees);
    }

    public async Task<IActionResult> Index()
    {
        var employees = await _context.Set<Employee>().AsNoTracking()
        .Select(e => new EmployeeListItem
        (
            e.Id,
            e.Name,
            e.Email,
            e.HireDate,
            e.Department != null ? e.Department.Name : null
        ))
        .ToListAsync();
        return View(employees);
    }

    public async Task<IActionResult> Create()
    {
        var vm = new VmEmployeeCreate
        {
            Departments = await GetDepartmentsAsync()
        };
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VmEmployeeCreate vm)
    {
        if (!ModelState.IsValid)
        {
            vm.Departments = await GetDepartmentsAsync();
            return View(vm);
        }

        var employee = new Employee
        {
            Name = vm.Name,
            Email = vm.Email,
            HireDate = vm.HireDate,
            DepartmentId = vm.DepartmentId!.Value
        };

        _context.Set<Employee>().Add(employee);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private async Task<IEnumerable<SelectListItem>> GetDepartmentsAsync()
    {
        var depList = await _context.Set<Department>().AsNoTracking().Select(d => new SelectListItem(
            d.Name, d.Id.ToString()
        )).ToListAsync();
        return depList;
    }
}
