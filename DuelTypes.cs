using System;
using System.Text;

namespace DuelingSystem
{
    // Звичайна дуель - класичні правила
    public class StandardDuel : BaseDuel
    {
        public override int GetRatingStake()
        {
            return 20; // 20 балів рейтингу
        }

        public override DuelResult Conduct(BaseWizard wizard1, BaseWizard wizard2)
        {
            int health1 = 100;
            int health2 = 100;
            Random rand = new Random();
            StringBuilder log = new StringBuilder();
            log.AppendLine(" ЗВИЧАЙНА ДУЕЛЬ");

            while (health1 > 0 && health2 > 0)
            {
                Spell spell1 = wizard1.ChooseSpell(rand, wizard2, health2);
                int damage1 = spell1.Damage + wizard1.GetAttackBonus();
                health2 -= damage1;
                if (health2 < 0) health2 = 0;
                log.AppendLine($"{wizard1.Name} кастує {spell1.Name} і завдає {damage1} шкоди. ({wizard2.Name} здоров'я: {health2})");
                
                if (health2 <= 0) break;

                Spell spell2 = wizard2.ChooseSpell(rand, wizard1, health1);
                int damage2 = spell2.Damage + wizard2.GetAttackBonus();
                health1 -= damage2;
                if (health1 < 0) health1 = 0;
                log.AppendLine($"{wizard2.Name} кастує {spell2.Name} і завдає {damage2} шкоди. ({wizard1.Name} здоров'я: {health1})");
            }

            BaseWizard winner = health1 > 0 ? wizard1 : wizard2;
            BaseWizard loser = health1 > 0 ? wizard2 : wizard1;
            
            UpdateRatings(winner, loser);
            winner.OnVictory(this);
            loser.OnDefeat(this);

            string finalLog = CreateLog(log, winner, loser);
            return new DuelResult(DuelNumber, $"{winner.Name} переміг {loser.Name}", finalLog);
        }
    }

    public class TournamentDuel : BaseDuel
    {
        public override int GetRatingStake()
        {
            return 50; 
        }

        public override DuelResult Conduct(BaseWizard wizard1, BaseWizard wizard2)
        {
            int health1 = 150; 
            int health2 = 150;
            Random rand = new Random();
            StringBuilder log = new StringBuilder();
            log.AppendLine(" ТУРНІРНА ДУЕЛЬ (Високі ставки!)");

            int round = 1;
            while (health1 > 0 && health2 > 0)
            {
                log.AppendLine($"\n--- Раунд {round} ---");
                
                Spell spell1 = wizard1.ChooseSpell(rand, wizard2, health2);
                int damage1 = spell1.Damage + wizard1.GetAttackBonus() + 5; // Бонус турніру
                health2 -= damage1;
                if (health2 < 0) health2 = 0;
                log.AppendLine($"{wizard1.Name} кастує {spell1.Name} і завдає {damage1} шкоди. ({wizard2.Name} здоров'я: {health2})");
                
                if (health2 <= 0) break;

                Spell spell2 = wizard2.ChooseSpell(rand, wizard1, health1);
                int damage2 = spell2.Damage + wizard2.GetAttackBonus() + 5;
                health1 -= damage2;
                if (health1 < 0) health1 = 0;
                log.AppendLine($"{wizard2.Name} кастує {spell2.Name} і завдає {damage2} шкоди. ({wizard1.Name} здоров'я: {health1})");
                
                round++;
            }

            BaseWizard winner = health1 > 0 ? wizard1 : wizard2;
            BaseWizard loser = health1 > 0 ? wizard2 : wizard1;
            
            UpdateRatings(winner, loser);
            winner.OnVictory(this);
            loser.OnDefeat(this);

            string finalLog = CreateLog(log, winner, loser);
            return new DuelResult(DuelNumber, $" {winner.Name} переміг {loser.Name} у турнірі!", finalLog);
        }
    }

    public class TrainingDuel : BaseDuel
    {
        public override int GetRatingStake()
        {
            return 5; 
        }

        public override DuelResult Conduct(BaseWizard wizard1, BaseWizard wizard2)
        {
            int health1 = 80; 
            int health2 = 80;
            Random rand = new Random();
            StringBuilder log = new StringBuilder();
            log.AppendLine("ТРЕНУВАЛЬНА ДУЕЛЬ");

            while (health1 > 0 && health2 > 0)
            {
                Spell spell1 = wizard1.ChooseSpell(rand, wizard2, health2);
                int damage1 = (spell1.Damage + wizard1.GetAttackBonus()) / 2; // Зменшена шкода
                health2 -= damage1;
                if (health2 < 0) health2 = 0;
                log.AppendLine($"{wizard1.Name} кастує {spell1.Name} (тренувально) і завдає {damage1} шкоди. ({wizard2.Name} здоров'я: {health2})");
                
                if (health2 <= 0) break;

                Spell spell2 = wizard2.ChooseSpell(rand, wizard1, health1);
                int damage2 = (spell2.Damage + wizard2.GetAttackBonus()) / 2;
                health1 -= damage2;
                if (health1 < 0) health1 = 0;
                log.AppendLine($"{wizard2.Name} кастує {spell2.Name} (тренувально) і завдає {damage2} шкоди. ({wizard1.Name} здоров'я: {health1})");
            }

            BaseWizard winner = health1 > 0 ? wizard1 : wizard2;
            BaseWizard loser = health1 > 0 ? wizard2 : wizard1;
            
            UpdateRatings(winner, loser);

            string finalLog = CreateLog(log, winner, loser);
            return new DuelResult(DuelNumber, $"{winner.Name} виграв тренувальну дуель", finalLog);
        }
    }
    public class DeathMatchDuel : BaseDuel
    {
        public override int GetRatingStake()
        {
            return 100; 
        }

        public override DuelResult Conduct(BaseWizard wizard1, BaseWizard wizard2)
        {
            int health1 = 100;
            int health2 = 100;
            Random rand = new Random();
            StringBuilder log = new StringBuilder();
            log.AppendLine(" СМЕРТЕЛЬНА ДУЕЛЬ! (Максимальні ставки!)");

            while (health1 > 0 && health2 > 0)
            {
                Spell spell1 = wizard1.ChooseSpell(rand, wizard2, health2);
                int damage1 = (spell1.Damage + wizard1.GetAttackBonus()) * 2; 
                health2 -= damage1;
                if (health2 < 0) health2 = 0;
                log.AppendLine($" {wizard1.Name} кастує {spell1.Name} і завдає {damage1} критичної шкоди! ({wizard2.Name} здоров'я: {health2})");
                
                if (health2 <= 0) break;

                Spell spell2 = wizard2.ChooseSpell(rand, wizard1, health1);
                int damage2 = (spell2.Damage + wizard2.GetAttackBonus()) * 2;
                health1 -= damage2;
                if (health1 < 0) health1 = 0;
                log.AppendLine($" {wizard2.Name} кастує {spell2.Name} і завдає {damage2} критичної шкоди! ({wizard1.Name} здоров'я: {health1})");
            }

            BaseWizard winner = health1 > 0 ? wizard1 : wizard2;
            BaseWizard loser = health1 > 0 ? wizard2 : wizard1;
            
            UpdateRatings(winner, loser);
            winner.OnVictory(this);
            loser.OnDefeat(this);

            string finalLog = CreateLog(log, winner, loser);
            return new DuelResult(DuelNumber, $" {winner.Name} знищив {loser.Name}!", finalLog);
        }
    }    public class QuickDuel : BaseDuel
    {
        public override int GetRatingStake()
        {
            return 15; 
        }

        public override DuelResult Conduct(BaseWizard wizard1, BaseWizard wizard2)
        {
            int hits1 = 0;
            int hits2 = 0;
            Random rand = new Random();
            StringBuilder log = new StringBuilder();
            log.AppendLine(" ШВИДКА ДУЕЛЬ (Перший до 3 попадань)");

            while (hits1 < 3 && hits2 < 3)
            {
                Spell spell1 = wizard1.ChooseSpell(rand, wizard2, 100);
                hits2++;
                log.AppendLine($"{wizard1.Name} кастує {spell1.Name} - попадання! (Рахунок: {hits1}-{hits2})");
                
                if (hits2 >= 3) break;

                Spell spell2 = wizard2.ChooseSpell(rand, wizard1, 100);
                hits1++;
                log.AppendLine($"{wizard2.Name} кастує {spell2.Name} - попадання! (Рахунок: {hits1}-{hits2})");
            }

            BaseWizard winner = hits2 >= 3 ? wizard1 : wizard2;
            BaseWizard loser = hits2 >= 3 ? wizard2 : wizard1;
            
            UpdateRatings(winner, loser);
            winner.OnVictory(this);
            loser.OnDefeat(this);

            string finalLog = CreateLog(log, winner, loser);
            return new DuelResult(DuelNumber, $" {winner.Name} виграв швидку дуель!", finalLog);
        }
    }
}