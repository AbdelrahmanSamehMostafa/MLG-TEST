using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MLG_TEST.DTOs
{
    public class CreateEmployeeDto
    {
        [Required, MaxLength(50)]
        public string Name { get; set; } = "";

        [Required, MaxLength(50), EmailAddress]
        public string Email { get; set; } = "";

        public DateTime? HireDate { get; set; }

        public int DepartmentId { get; set; }
    }
}