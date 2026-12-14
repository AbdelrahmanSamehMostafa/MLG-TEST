using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MLG_TEST.Data;
using MLG_TEST.DTOs;
using MLG_TEST.Models;

namespace MLG_TEST.Controllers.API
{
    [ApiController]
    [Route("api/employees")]
    public class EmployeesApiController : ControllerBase
    {
        private readonly AppDbContext _context;
        public EmployeesApiController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<EmployeeDto>>> GetEmployees() =>

            await _context.Set<Employee>()
                .Select(e => new EmployeeDto
                {
                    Id = e.Id,
                    Name = e.Name!,
                    Email = e.Email,
                    HireDate = e.HireDate,
                    DepartmentId = e.DepartmentId
                })
                .ToListAsync();

        [HttpGet("developer")]
        public async Task<ActionResult<List<EmployeeDto>>> GetDevelopers() =>

            await _context.Employees
                .Where(e => e.Name == "developer")
                .Select(e => new EmployeeDto
                {
                    Id = e.Id,
                    Name = e.Name!,
                    Email = e.Email,
                    HireDate = e.HireDate,
                    DepartmentId = e.DepartmentId
                })
                .ToListAsync();

        [HttpPost]
        public async Task<ActionResult<EmployeeDto>> CreateEmployee(CreateEmployeeDto dto)
        {
            if (!await _context.Departments.AnyAsync(d => d.Id == dto.DepartmentId))
            {
                ModelState.AddModelError(nameof(dto.DepartmentId), "Department does not exist.");
                return ValidationProblem(ModelState);
            }

            var employee = new Employee
            {
                Name = dto.Name,
                Email = dto.Email,
                HireDate = dto.HireDate ?? DateTime.Today,
                DepartmentId = dto.DepartmentId
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            var result = new EmployeeDto
            {
                Id = employee.Id,
                Name = employee.Name,
                Email = employee.Email,
                HireDate = employee.HireDate,
                DepartmentId = employee.DepartmentId
            };

            return CreatedAtAction(nameof(GetEmployees), new { id = employee.Id }, result);
        }


    }
}