using EmployeeManagementSystem.Models;
using Microsoft.Data.SqlClient;

namespace EmployeeManagementSystem.Services
{
    public class DepartmentRepository:IDepartmentRepository
    {
        private readonly string _connectionString;
        public DepartmentRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }
        public async Task<List<Department>>GetAllDepartmentAsync()
        {
            var departments = new List<Department>();
            using(SqlConnection conn=new SqlConnection(_connectionString))
            {
                string query = "SELECT DepartmentId,DepartmentName FROM tbl_Department";

                using (SqlCommand cmd = new SqlCommand(query, conn)) 
                {
                    await conn.OpenAsync();
                    using (SqlDataReader reader =await cmd.ExecuteReaderAsync())
                    {
                        while(await reader.ReadAsync())
                        {
                            departments.Add(new Department
                            {
                                DepartmentId = Convert.ToInt32(reader["DepartmentId"]),
                                DepartmentName = reader["DepartmentName"].ToString()??string.Empty
                            });
                        }
                    }
                }
                    
                     
            }
            return departments;
        }
    }
}
