using Application.DTOs;
using Application.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using Dapper;
using Microsoft.Identity.Client;


namespace Infrastructure.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly IConfiguration _config;

        public EmployeeRepository(IConfiguration config)
        {
            _config = config;
        }

        private IDbConnection CreateConnection()       
            => new SqlConnection(_config.GetConnectionString("DefaultConnection"));

        public async Task<IEnumerable<EmployeeDto>> GetAllEmployeesAsync()
        {
            using var conn = CreateConnection();

            return await conn.QueryAsync<EmployeeDto>("sp_GetAllEmployees", commandType: CommandType.StoredProcedure);

        }

        public async Task<int> CreateEmployeeAsync(EmployeeDto employee)
        {
            using var conn = CreateConnection();

            var param = new
            {
                Name = employee.Name,
                Email = employee.Email,
                DepartmentId = employee.DepartmentId,
                Salary = employee.Salary,
                JoinedDate = employee.JoinedDate
            };

            return await conn.ExecuteAsync(
                "sp_InsertEmployee",
                param,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> DeleteEmployeeAsync(int id)
        {

            using var conn = CreateConnection();
            return await conn.ExecuteAsync(
                "sp_DeleteEmployee",
                new { Id = id },
                commandType: CommandType.StoredProcedure);
        }


        public async Task<EmployeeDto> GetByIdEmployeeAsync(int id)
        {
            using var conn = CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<EmployeeDto>(
                "sp_GetEmployeeById",
                new { Id = id }, 
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> UpdateEmployeeAsync(EmployeeDto employee)
        {
            using var conn = CreateConnection();
            return await conn.ExecuteAsync(
                "sp_UpdateEmployee",
                employee,
                commandType: CommandType.StoredProcedure);
        }
    }
}
