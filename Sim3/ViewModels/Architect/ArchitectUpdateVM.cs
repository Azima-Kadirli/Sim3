using System.ComponentModel.DataAnnotations;

namespace Sim3.ViewModels.Architect
{
    public class ArchitectUpdateVM
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(255)]
        public string FullName { get; set; }
        [Required]
        [MaxLength(255)]
        public string Description { get; set; }
        public IFormFile? Image { get; set; }
        public string SocialMedia { get; set; }
        [Required]
       public int PositionId { get; set; }
    }
}
