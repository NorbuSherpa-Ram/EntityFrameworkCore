using EntityFrameworkCore.Domain.Common;

namespace EntityFrameworkCore.Domain
{
    public class Team : BaseDomain
    {
        public string TeamName { get; set; }

        /// <summary>
        /// I Can Assig The League Object Or Id And When Data Save To Database it will automatically assign Id
        /// </summary>
        // Foreign key property
        public int LeagueId { get; set; }
        // Navigation property for lazy loading.
        // With virtual + UseLazyLoadingProxies(), EF Core automatically loads
        // the related League when accessed. Without lazy loading, use Include().
        public virtual League League { get; set; }

        public virtual Coach Coach { get; set; }

        public IEnumerable<Match> HomeMatcheList { get; set; }
        public IEnumerable<Match> AwayMatcheList { get; set; }
    }
}
