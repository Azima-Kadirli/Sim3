using System.ComponentModel.DataAnnotations;

namespace Sim3.ViewModels.Architect
{
    public class ArchitectGetVM
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(255)]
        public string FullName { get; set; }
        [Required]
        [MaxLength(255)]
        public string Description { get; set; }
        public string Image { get; set; }
        public string SocialMedia { get; set; }
        [Required]
        [MaxLength(255)]
         public string PositionName { get; set; }
    }
}
