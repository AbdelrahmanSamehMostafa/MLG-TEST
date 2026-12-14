using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MLG_TEST.ViewModels
{
    public record EmployeeListItem
    (
        int ID, string Name, string Email, DateTime HireDate, string? Department
    );

}