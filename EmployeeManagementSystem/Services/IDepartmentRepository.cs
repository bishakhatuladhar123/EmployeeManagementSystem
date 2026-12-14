using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Services
{
    public interface IDepartmentRepository
    {
        Task<List<Department>> GetAllDepartmentAsync();
    }
}
