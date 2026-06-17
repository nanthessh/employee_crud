using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<IEnumerable<EmployeeDto>>GetAllEmployeesAsync();
        Task<EmployeeDto> GetByIdEmployeeAsync(int id);
        Task<int> CreateEmployeeAsync(EmployeeDto employeeDto);
        Task<int> UpdateEmployeeAsync(EmployeeDto employeeDto);
        Task<int>DeleteEmployeeAsync(int id);
    }
}
