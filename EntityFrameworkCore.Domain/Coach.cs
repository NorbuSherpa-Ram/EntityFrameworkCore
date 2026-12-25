using EntityFrameworkCore.Domain.Common;

namespace EntityFrameworkCore.Domain
{
    public class Coach : BaseDomain
    {
        public string Name { get; set; }
        public int? TeamId { get; set; }
        public virtual Team Team { get; set; } // Navigation property for lazy loading.
    }
}
