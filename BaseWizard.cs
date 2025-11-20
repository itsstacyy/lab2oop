using System;
using System.Collections.Generic;

namespace DuelingSystem
{
    public abstract class BaseWizard
    {
        public string Name { get; }
        public string House { get; }
        public List<Spell> Spells { get; } = new List<Spell>();
        public List<DuelResult> Duels { get; } = new List<DuelResult>();
        public int Rating { get; set; } = 1000; // Початковий рейтинг

        protected BaseWizard(string name, string house)
        {
            Name = name;
            House = house;
        }

        public void LearnSpell(Spell spell)
        {
            Spells.Add(spell);
        }

        public virtual void GetDuelHistory()
        {
            Console.WriteLine($"Історія дуелей для {Name} (Рейтинг: {Rating}):");
            foreach (var duel in Duels)
            {
                duel.Print();
                Console.WriteLine();
            }
        }

       
        public abstract Spell ChooseSpell(Random rand, BaseWizard opponent, int opponentHealth);
        public abstract int GetAttackBonus();

        public virtual void OnVictory(BaseDuel duel)
        {
            Console.WriteLine($"{Name} святкує перемогу!");
        }

        public virtual void OnDefeat(BaseDuel duel)
        {
            Console.WriteLine($"{Name} прийняв поразку з честю.");
        }
    }
}