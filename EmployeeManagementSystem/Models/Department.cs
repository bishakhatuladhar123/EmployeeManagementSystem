using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystem.Models
{
    public class Department
    {
        public int DepartmentId { get; set; }
        [Required(ErrorMessage = "Department Name is required")]
        [RegularExpression(@"^[A-Za-z]+$", ErrorMessage = "Department Name must contain only letters.")]
        [StringLength(50, ErrorMessage = "Department Name cannot exceed 50 characters.")]
        public string DepartmentName { get; set; }
    }
}
