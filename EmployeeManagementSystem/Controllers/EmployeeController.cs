using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeRepository _repository;

        public EmployeeController(IEmployeeRepository repository)
        {
            _repository = repository;
        }
        #region Get All Employee List"
        public async Task<IActionResult> Index()
         {
            var employees = await _repository.GetAllEmployeeAsync();
            return View(employees);
        }
        #endregion
        
        #region "Create Employee"
        [HttpGet]
        public IActionResult CreateEmployee()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateEmployee(Employee employee)
        {
            if (ModelState.IsValid)
            {
                bool result = await _repository.AddEmployeeAsync(employee);
                if (result) return RedirectToAction("Index");
            }
            return View(employee);
        }
        #endregion

        #region "Update Employee"
        public async Task<IActionResult> EditEmployee(int employeeId)
        {
            var employee = await _repository.GetEmployeeByIdAsync(employeeId);
            if (employee == null) return NotFound();

            return View(employee);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditEmployee(int employeeId, Employee employee)
        {
            if (employeeId != employee.EmployeeId) return BadRequest();

            if (ModelState.IsValid)
            {
                bool updated = await _repository.UpdateEmployeeAsync(employee);
                if (!updated) return NotFound();

                return RedirectToAction(nameof(Index));
            }
            return View(employee);
        }
        #endregion

        #region "Detail Employee"
        public async Task<IActionResult> DetailEmployee(int employeeId)
        {
            var employee = await _repository.GetEmployeeByIdAsync(employeeId);
            if (employee == null) return NotFound();

            return View(employee);
        }
        #endregion

        #region "Delete Employee"
        // GET: /Employees/Delete/5
        public async Task<IActionResult> DeleteEmployee(int employeeId)
        {
            var employee = await _repository.GetEmployeeByIdAsync(employeeId);
            if (employee == null) return NotFound();

            return View(employee);
        }

        // POST: /Employees/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteEmployeeConfirmed(int  employeeId)
        {
           await _repository.DeleteEmployee(employeeId);
            return RedirectToAction(nameof(Index));
        }
        #endregion

    }
}
