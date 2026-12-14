using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MLG_TEST.ViewModels
{
    public class VmEmployeeCreate
    {
        [Required, MaxLength(50)]
        public string Name { get; set; } = "";

        [Required, MaxLength(50), EmailAddress]
        public string Email { get; set; } = "";

        [Required, DataType(DataType.Date), DisplayName("Hire Date")]
        public DateTime HireDate { get; set; } = DateTime.Now;

        [Required, DisplayName("Department")]
        public int? DepartmentId { get; set; }

        public IEnumerable<SelectListItem> Departments { get; set; } = Enumerable.Empty<SelectListItem>();
    }
}