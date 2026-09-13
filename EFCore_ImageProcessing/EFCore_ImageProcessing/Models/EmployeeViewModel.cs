using System.ComponentModel.DataAnnotations;

namespace EFCore_ImageProcessing.Models
{
    public class EmployeeViewModel
    {
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Address is required")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Image is required")]
        [Display(Name = "Picture")]
        public IFormFile Image { get; set; }
        public string? ImagePath { get; set; }
    }
}
