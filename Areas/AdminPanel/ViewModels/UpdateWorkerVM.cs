using System.ComponentModel.DataAnnotations;

namespace SoftLanding.Areas.AdminPanel.ViewModels
{
    public class UpdateWorkerVM
    {
        public string? FullName { get; set; }
        public string? Profession { get; set; }
        public string? Description { get; set; }
        public string ImageUrl { get; set; }
        public IFormFile? Photo { get; set; }
    }
}
