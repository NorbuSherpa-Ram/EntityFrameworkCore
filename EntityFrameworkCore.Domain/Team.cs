namespace EntityFrameworkCore.Domain
{
    public class Team
    {
        public int Id { get; set; }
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
    }
}
