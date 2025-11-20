using System;
using System.Text;

namespace DuelingSystem
{
    public abstract class BaseDuel
    {
        public int DuelNumber { get; set; }
        public abstract int GetRatingStake();

        public abstract DuelResult Conduct(BaseWizard wizard1, BaseWizard wizard2);
        public virtual void UpdateRatings(BaseWizard winner, BaseWizard loser)
        {
            int stake = GetRatingStake();
            winner.Rating += stake;
            loser.Rating -= stake;
            
            if (loser.Rating < 0) loser.Rating = 0;
        }
        protected string CreateLog(StringBuilder log, BaseWizard winner, BaseWizard loser)
        {
            log.AppendLine($"\n Переможець: {winner.Name}");
            log.AppendLine($"Рейтинг {winner.Name}: {winner.Rating} (+{GetRatingStake()})");
            log.AppendLine($"Рейтинг {loser.Name}: {loser.Rating} (-{GetRatingStake()})");
            return log.ToString();
        }
    }
}