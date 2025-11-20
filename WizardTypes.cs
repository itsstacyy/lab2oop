using System;
using System.Linq;

namespace DuelingSystem
{
    // Агресивний чарівник - завжди вибирає найсильніші заклинання
    public class AggressiveWizard : BaseWizard
    {
        public AggressiveWizard(string name, string house) : base(name, house) { }

        public override Spell ChooseSpell(Random rand, BaseWizard opponent, int opponentHealth)
        {
            return Spells.OrderByDescending(s => s.Damage).First();
        }

        public override int GetAttackBonus()
        {
            return 5; 
        }

        public override void OnVictory(BaseDuel duel)
        {
            Console.WriteLine($"{Name} кричить: 'Ще один переможений!'");
        }
    }

    // Тактичний чарівник - аналізує ситуацію
    public class TacticalWizard : BaseWizard
    {
        public TacticalWizard(string name, string house) : base(name, house) { }

        public override Spell ChooseSpell(Random rand, BaseWizard opponent, int opponentHealth)
        {
           
            if (opponentHealth <= 20)
            {
                return Spells.OrderBy(s => s.Damage).First();
            }
            return Spells.OrderBy(s => s.Damage).Skip(Spells.Count / 2).First();
        }

        public override int GetAttackBonus()
        {
            return 3; 
        }

        public override void OnDefeat(BaseDuel duel)
        {
            Console.WriteLine($"{Name}: 'Цікава тактика, я проаналізую свої помилки.'");
        }
    }

    // Випадковий чарівник - грає на удачу
    public class RandomWizard : BaseWizard
    {
        public RandomWizard(string name, string house) : base(name, house) { }

        public override Spell ChooseSpell(Random rand, BaseWizard opponent, int opponentHealth)
        {
            return Spells[rand.Next(Spells.Count)];
        }

        public override int GetAttackBonus()
        {
            return new Random().Next(0, 11);
        }

        public override void OnVictory(BaseDuel duel)
        {
            Console.WriteLine($"{Name}: 'Удача на моєму боці!'");
        }
    }

    // Оборонний чарівник - більше фокусується на виживанні
    public class DefensiveWizard : BaseWizard
    {
        public DefensiveWizard(string name, string house) : base(name, house) { }

        public override Spell ChooseSpell(Random rand, BaseWizard opponent, int opponentHealth)
        {
            var orderedSpells = Spells.OrderBy(s => s.Damage).ToList();
            int middleIndex = orderedSpells.Count / 2;
            return orderedSpells[middleIndex];
        }

        public override int GetAttackBonus()
        {
            return 0; 
        }

        public override void GetDuelHistory()
        {
            Console.WriteLine($" Детальна історія дуелей для {Name} (Рейтинг: {Rating}):");
            foreach (var duel in Duels)
            {
                duel.Print();
                Console.WriteLine("─────────────────────────────────");
            }
        }
    }

    // Магістр - досвідчений чарівник з балансованим підходом
    public class MasterWizard : BaseWizard
    {
        private int consecutiveWins = 0;

        public MasterWizard(string name, string house) : base(name, house) { }

        public override Spell ChooseSpell(Random rand, BaseWizard opponent, int opponentHealth)
        {
            
            if (opponentHealth > 70)
            {
                return Spells.OrderByDescending(s => s.Damage).First();
            }
            else if (opponentHealth > 30)
            {
                return Spells[rand.Next(Spells.Count)];
            }
            else
            {
                return Spells.OrderByDescending(s => s.Damage).First();
            }
        }

        public override int GetAttackBonus()
        {
            
            return 2 + consecutiveWins * 2;
        }

        public override void OnVictory(BaseDuel duel)
        {
            consecutiveWins++;
            Console.WriteLine($"{Name}: 'Досвід - найкращий учитель.' (Серія перемог: {consecutiveWins})");
        }

        public override void OnDefeat(BaseDuel duel)
        {
            consecutiveWins = 0;
            Console.WriteLine($"{Name}: 'Навіть майстри можуть програти.'");
        }
    }
}