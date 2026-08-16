using System.ComponentModel.DataAnnotations;

namespace EFCore_AutoMapper.Models
{
    public class EmployeeViewModel
    {
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "Please enter the name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please enter the address")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Please select Department")]
        [Display(Name = "Department")]
        public int DepartmentId { get; set; }

        public string? DepartmentName { get; set; }
    }
}
