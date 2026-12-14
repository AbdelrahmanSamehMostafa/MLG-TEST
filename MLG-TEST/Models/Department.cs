using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace MLG_TEST.Models
{
    [Table("DEPARTMENT")]
    public class Department
    {
        [Column("ID")]
        public int Id { get; set; }

        [Column("NAME"), MaxLength(50)]
        public string? Name { get; set; }

        public List<Employee> Employees { get; set; } = new();
    }


}