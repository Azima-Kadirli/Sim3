using Sim3.Models.Common;

namespace Sim3.Models
{
    public class Position:BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public ICollection<Architect> Architects { get; set; } = new List<Architect>();
    }
}
