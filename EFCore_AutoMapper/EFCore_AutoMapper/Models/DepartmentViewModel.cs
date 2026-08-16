using System.ComponentModel.DataAnnotations;

namespace EFCore_AutoMapper.Models
{
    public class DepartmentViewModel
    {
        public int DepartmentId { get; set; }

        [Required(ErrorMessage = "Please enter the name")]
        public string Name { get; set; }
    }
}
