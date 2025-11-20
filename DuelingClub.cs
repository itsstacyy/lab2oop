using System;

namespace DuelingSystem
{
    public class DuelingClub
    {
        public int duelCounter = 0; // лічильник дуелей

        public void HostDuel(BaseWizard wizard1, BaseWizard wizard2, BaseDuel duel)
        {
            duelCounter++;
            duel.DuelNumber = duelCounter;
            
            Console.WriteLine($"\n{'=',60}");
            Console.WriteLine($"Дуель #{duelCounter}");
            Console.WriteLine($"Тип дуелі: {duel.GetType().Name}");
            Console.WriteLine($"Ставка: {duel.GetRatingStake()} балів рейтингу");
            Console.WriteLine($"{wizard1.Name} (Рейтинг: {wizard1.Rating}) VS {wizard2.Name} (Рейтинг: {wizard2.Rating})");
            Console.WriteLine($"{'=',60}\n");
            
            DuelResult result = duel.Conduct(wizard1, wizard2);
            wizard1.Duels.Add(result);
            wizard2.Duels.Add(result);
            
            Console.WriteLine($"\n{result.Winner}");
            Console.WriteLine($"{'─',60}\n");
        }

        public void HostDuel(BaseWizard wizard1, BaseWizard wizard2)
        {
            BaseDuel standardDuel = DuelFactory.CreateDuel(DuelType.Standard);
            HostDuel(wizard1, wizard2, standardDuel);
        }
        public void HostRandomDuel(BaseWizard wizard1, BaseWizard wizard2)
        {
            BaseDuel randomDuel = DuelFactory.CreateRandomDuel();
            HostDuel(wizard1, wizard2, randomDuel);
        }
        public void HostTournament(params BaseWizard[] wizards)
        {
            if (wizards.Length < 2)
            {
                Console.WriteLine("Для турніру потрібно мінімум 2 чарівники!");
                return;
            }

            Console.WriteLine("\n ТУРНІР РОЗПОЧАТО! ");
            Console.WriteLine($"Учасники: {wizards.Length}");
            
            for (int i = 0; i < wizards.Length; i++)
            {
                for (int j = i + 1; j < wizards.Length; j++)
                {
                    BaseDuel tournamentDuel = DuelFactory.CreateDuel(DuelType.Tournament);
                    HostDuel(wizards[i], wizards[j], tournamentDuel);
                }
            }
            BaseWizard champion = wizards[0];
            foreach (var wizard in wizards)
            {
                if (wizard.Rating > champion.Rating)
                {
                    champion = wizard;
                }
            }

            Console.WriteLine("\n РЕЗУЛЬТАТИ ТУРНІРУ ");
            Console.WriteLine($"{'─',60}");
            Array.Sort(wizards, (w1, w2) => w2.Rating.CompareTo(w1.Rating));
            for (int i = 0; i < wizards.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {wizards[i].Name} - Рейтинг: {wizards[i].Rating}");
            }
            Console.WriteLine($"{'─',60}");
            Console.WriteLine($" ЧЕМПІОН: {champion.Name}! \n");
        }
        public void PrintStatistics()
        {
            Console.WriteLine("\n📊 СТАТИСТИКА КЛУБУ ДУЕЛЯНТІВ");
            Console.WriteLine($"Всього проведено дуелей: {duelCounter}");
        }
    }
}