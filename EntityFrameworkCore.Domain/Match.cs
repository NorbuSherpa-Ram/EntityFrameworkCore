using EntityFrameworkCore.Domain.Common;

namespace EntityFrameworkCore.Domain
{
    public class Match : BaseDomain
    {
        public DateTime MatchDate { get; set; }

        public int HomeTeamId { get; set; }
        public virtual Team HomeTeam { get; set; }

        public int AwayTeamId { get; set; }
        public virtual Team AwayTeam { get; set; }
    }
}
