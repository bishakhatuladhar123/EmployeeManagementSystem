using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IDepartmentRepository _departmentRepository;

        public EmployeeController(IEmployeeRepository employeeRepository,IDepartmentRepository departmentRepository)
        {
            _employeeRepository = employeeRepository;
            _departmentRepository = departmentRepository;
        }
        #region Get All Employee List"
        private async Task PopulateDepartmentsAsync()
        {
            var departments = await _departmentRepository.GetAllDepartmentAsync();

            ViewBag.Departments = departments
                .Select(d => new SelectListItem
                {
                    Value = d.DepartmentId.ToString(),
                    Text = d.DepartmentName
                })
                .ToList();
        }
        public async Task<IActionResult> Index()
         {
            var employee = await _employeeRepository.GetAllEmployeeAsync();
            ViewBag.Departments = await _departmentRepository.GetAllDepartmentAsync();
            return View(employee);
        }
        #endregion
        
        #region "Create Employee"
        [HttpGet]
        public async Task<IActionResult> CreateEmployee()
        {
            await PopulateDepartmentsAsync();             
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateEmployee(Employee employee)
        {
            if (ModelState.IsValid)
            {
                bool result = await _employeeRepository.AddEmployeeAsync(employee);
                if (result) return RedirectToAction("Index");
            }
            return View(employee);
        }
        #endregion

        #region "Update Employee"
        public async Task<IActionResult> EditEmployee(int employeeId)
        {
            var employee = await _employeeRepository.GetEmployeeByIdAsync(employeeId);
            if (employee == null) return NotFound();
            await PopulateDepartmentsAsync();
            return View(employee);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditEmployee(int employeeId, Employee employee)
        {
            if (employeeId != employee.EmployeeId) return BadRequest();

            if (ModelState.IsValid)
            {
                bool updated = await _employeeRepository.UpdateEmployeeAsync(employee);
                if (!updated) return NotFound();

                return RedirectToAction(nameof(Index));
            }
            await PopulateDepartmentsAsync();
            return View(employee);
        }
        #endregion

        #region "Detail Employee"
        public async Task<IActionResult> DetailEmployee(int employeeId)
        {
            var employee = await _employeeRepository.GetEmployeeByIdAsync(employeeId);
            if (employee == null) return NotFound();

            var departments = await _departmentRepository.GetAllDepartmentAsync();
            ViewBag.DepartmentName = departments
                .FirstOrDefault(d => d.DepartmentId == employee.DepartmentId)?.DepartmentName
                ?? employee.DepartmentId.ToString();
            return View(employee);
        }
        #endregion

        #region "Delete Employee"
        // GET: /Employees/Delete/5
        public async Task<IActionResult> DeleteEmployee(int employeeId)
        {
            var employee = await _employeeRepository.GetEmployeeByIdAsync(employeeId);
            if (employee == null) return NotFound();

            var departments = await _departmentRepository.GetAllDepartmentAsync();
            ViewBag.DepartmentName = departments
                .FirstOrDefault(d => d.DepartmentId == employee.DepartmentId)?.DepartmentName
                ?? employee.DepartmentId.ToString();

            return View(employee);
        }

        // POST: /Employees/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteEmployeeConfirmed(int  employeeId)
        {
           await _employeeRepository.DeleteEmployee(employeeId);
            return RedirectToAction(nameof(Index));
        }
        #endregion

    }
}
