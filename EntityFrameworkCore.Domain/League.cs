using EntityFrameworkCore.Domain.Common;

namespace EntityFrameworkCore.Domain
{
    public class League : BaseDomain
    {
        public string LeagueName { get; set; }

        public IEnumerable<Team> TeamList { get; set; }
    }
}
