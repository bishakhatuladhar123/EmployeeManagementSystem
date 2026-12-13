using EmployeeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace EmployeeManagementSystem.Services
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly string _connectionString;

        public EmployeeRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

        // 1. READ ALL (SELECT)
        public async Task<List<Employee>> GetAllEmployeeAsync()
        {
            var employees = new List<Employee>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT EmployeeId, FirstName, LastName, Email, DepartmentId, Salary, JoiningDate FROM tbl_Employee";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    await conn.OpenAsync();
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            employees.Add(new Employee
                            {
                                EmployeeId = Convert.ToInt32(reader["EmployeeId"]),
                                FirstName = reader["FirstName"].ToString() ?? string.Empty,
                                LastName = reader["LastName"].ToString() ?? string.Empty,
                                Email = reader["Email"].ToString() ?? string.Empty,
                                DepartmentId = Convert.ToInt32(reader["DepartmentId"]),
                                Salary = Convert.ToDecimal(reader["Salary"]),
                                JoiningDate = Convert.ToDateTime(reader["JoiningDate"])
                            });
                        }
                    }
                }
            }
            return employees;
        }

        #region "Employee Add"
        public async Task<bool> AddEmployeeAsync(Employee employee)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO tbl_Employee(FirstName,LastName,Email, DepartmentId,Salary, JoiningDate) VALUES(@FirstName,@LastName,@Email,@DepartmentId, @Salary, @JoiningDate)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue(@"FirstName", employee.FirstName);
                    cmd.Parameters.AddWithValue(@"LastName", employee.LastName);
                    cmd.Parameters.AddWithValue(@"Email", employee.Email);
                    cmd.Parameters.AddWithValue(@"DepartmentId", employee.DepartmentId);
                    cmd.Parameters.AddWithValue(@"Salary", employee.Salary);

                    cmd.Parameters.AddWithValue(@"JoiningDate", employee.JoiningDate);

                    await conn.OpenAsync();
                    int rowsAfftected = await cmd.ExecuteNonQueryAsync();
                    return rowsAfftected > 0;
                }
            }
        }
        #endregion
        #region "EditEmployee
        // 2. READ BY ID (SELECT)
        public async Task<Employee?> GetEmployeeByIdAsync(int employeeId)
        {
            Employee? employee = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT EmployeeId, FirstName, LastName, Email, DepartmentId, Salary, JoiningDate FROM tbl_Employee WHERE EmployeeId = @EmployeeId";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@EmployeeId", employeeId);

                    await conn.OpenAsync();
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            employee = new Employee
                            {
                                EmployeeId = Convert.ToInt32(reader["EmployeeId"]),
                                FirstName = reader["FirstName"].ToString() ?? string.Empty,
                                LastName = reader["LastName"].ToString() ?? string.Empty,
                                Email = reader["Email"].ToString() ?? string.Empty,
                                DepartmentId = Convert.ToInt32(reader["DepartmentId"]),
                                Salary = Convert.ToDecimal(reader["Salary"]),
                                JoiningDate = Convert.ToDateTime(reader["JoiningDate"])
                            };
                        }
                    }
                }
            }
            return employee;
        }
        public async Task<bool> UpdateEmployeeAsync(Employee employee)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE tbl_Employee 
                                SET FirstName = @FirstName, 
                                    LastName = @LastName, 
                                    Email = @Email, 
                                    DepartmentId = @DepartmentId, 
                                    Salary = @Salary, 
                                    JoiningDate = @JoiningDate 
                                WHERE EmployeeId = @EmployeeId";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@EmployeeId", employee.EmployeeId);
                    cmd.Parameters.AddWithValue("@FirstName", employee.FirstName);
                    cmd.Parameters.AddWithValue("@LastName", employee.LastName);
                    cmd.Parameters.AddWithValue("@Email", employee.Email);
                    cmd.Parameters.AddWithValue("@DepartmentId", employee.DepartmentId);
                    cmd.Parameters.AddWithValue("@Salary", employee.Salary);
                    cmd.Parameters.AddWithValue("@JoiningDate", employee.JoiningDate);

                    await conn.OpenAsync();
                    int rowsAffected = await cmd.ExecuteNonQueryAsync();
                    return rowsAffected > 0;
                }
            }
        }

        #endregion
        #region
        public async Task<bool> DeleteEmployee(int employeeId)
        {
            string sql = "DELETE FROM tbl_Employee WHERE EmployeeId = @employeeId";

            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@EmployeeId", employeeId);

            await conn.OpenAsync();
            int rowsAffected = cmd.ExecuteNonQuery();
            return rowsAffected > 0;
        }
        #endregion
    }
}
