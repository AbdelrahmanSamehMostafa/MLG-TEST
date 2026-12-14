using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection.Metadata;
using System.Threading.Tasks;

namespace MLG_TEST.Models
{
    [Table("EMPLOYEE")]
    public class Employee
    {
        [Column("ID")]
        public int Id { get; set; }

        [Column("NAME"), MaxLength(50), Required]
        public string? Name { get; set; } = "";

        [Column("EMAIL"), MaxLength(50), Required]
        public string Email { get; set; } = "";

        [Column("HIRE_DATE", TypeName = "datetime")]
        public DateTime HireDate { get; set; }

        public int DepartmentId { get; set; }

        [ForeignKey("DepartmentId")]
        public Department? Department { get; set; }
    }
}