using System.ComponentModel.DataAnnotations;

namespace Sim3.ViewModels.Position
{
    public class PositionCreateVM
    {
        [Required]
        public string Name { get; set; }
    }
}
