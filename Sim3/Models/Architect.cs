using Microsoft.CodeAnalysis.Elfie.Diagnostics;
using Sim3.Models.Common;

namespace Sim3.Models
{
    public class Architect:BaseEntity
    {
        public string FullName { get; set; }=string.Empty;
        public string Description { get; set; }=string.Empty;
        public string Image { get; set; }      
        public string SocialMedia { get; set; }=string.Empty;
        public int PositionId { get; set; }
        public Position Position { get; set; }
    }
}
