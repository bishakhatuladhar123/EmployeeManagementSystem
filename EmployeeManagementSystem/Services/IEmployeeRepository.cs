using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Services
{
    public interface IEmployeeRepository
    {
        Task<List<Employee>> GetAllEmployeeAsync();
        Task<bool> AddEmployeeAsync(Employee employee);
        Task<Employee?> GetEmployeeByIdAsync(int employeeId);
        Task<bool> UpdateEmployeeAsync(Employee employee);
        Task<bool> DeleteEmployee(int employeeId);
    }
}
