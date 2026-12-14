using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MLG_TEST.DTOs
{
    public record EmployeeDto
    {
        public int Id { get; init; }
        public string Name { get; init; }
        public string Email { get; init; }
        public DateTime? HireDate { get; init; }
        public int DepartmentId { get; init; }
    }
}