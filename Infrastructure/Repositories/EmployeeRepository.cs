using Application.DTOs;
using Application.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using Dapper;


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
            var conn = CreateConnection();

            return await conn.QueryAsync<EmployeeDto>("sp_GetAllEmployees", commandType: CommandType.StoredProcedure);

        }

        public Task<int> CreateEmployeeAsync(EmployeeDto employeeDto)
        {
            throw new NotImplementedException();
        }

        public Task<int> DeleteEmployeeAsync(int id)
        {

            throw new NotImplementedException();
        }


        public async Task<EmployeeDto> GetByIdEmployeeAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<int> UpdateEmployeeAsync(EmployeeDto employeeDto)
        {
            throw new NotImplementedException();
        }
    }
}
