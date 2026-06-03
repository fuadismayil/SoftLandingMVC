using System.ComponentModel.DataAnnotations;

namespace SoftLanding.Areas.AdminPanel.ViewModels
{
    public class CreateWorkerVM
    {
        [Required(ErrorMessage = "fullname is required cant be emppty"), StringLength(100, MinimumLength = 7, ErrorMessage = "fullname must be between 7 and 100 characters")]
        public string FullName { get; set; }
        [Required(ErrorMessage = "profession is required cant be emppty"), StringLength(50, MinimumLength = 5, ErrorMessage = "profession must be between 5 and 50 characters")]
        public string Profession { get; set; }
        [Required(ErrorMessage = "description is required cant be emppty"), StringLength(500, MinimumLength = 10, ErrorMessage = "description must be between 10 and 500 characters")]
        public string Description { get; set; }
        [Required]
        public IFormFile Photo { get; set; }
    }
}
