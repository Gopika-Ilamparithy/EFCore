using System.ComponentModel.DataAnnotations;

namespace EFCore_StoredPocedure.Models
{
    public class DepartmentViewModel
    {
        public int DepartmentId { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }
    }
}
