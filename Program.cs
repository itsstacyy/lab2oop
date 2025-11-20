using System;

namespace DuelingSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // --- Закляття ---
            Spell expelliarmus = new Spell("Експеліармус", 15, SpellEffect.Disarming);
            Spell stupefy = new Spell("Ступефай", 20, SpellEffect.Stunning);
            Spell petrificus = new Spell("Петрифікус Тоталус", 25, SpellEffect.Damage);
            Spell incendio = new Spell("Інсендіо", 18, SpellEffect.Damage);
            Spell protego = new Spell("Протего", 10, SpellEffect.Stunning);
            Spell reducto = new Spell("Редукто", 22, SpellEffect.Damage);
            Spell tarantallegra = new Spell("Таранталеґра", 14, SpellEffect.Stunning);
            Spell sectumsempra = new Spell("Сектумсемпра", 30, SpellEffect.Damage);

            // --- Створюємо різних типів чарівників ---
            BaseWizard harry = new AggressiveWizard("Гаррі Поттер", "Гріфіндор");
            BaseWizard draco = new TacticalWizard("Драко Малфой", "Слізерін");
            BaseWizard luna = new RandomWizard("Луна Лавґуд", "Рейвенклов");
            BaseWizard hermione = new MasterWizard("Герміона Грейнджер", "Гріфіндор");
            BaseWizard neville = new DefensiveWizard("Невіл Лонгботтом", "Гріфіндор");

            // --- Навчаємо чарівників ---
            harry.LearnSpell(expelliarmus);
            harry.LearnSpell(stupefy);
            harry.LearnSpell(protego);
            harry.LearnSpell(incendio);

            draco.LearnSpell(stupefy);
            draco.LearnSpell(petrificus);
            draco.LearnSpell(reducto);
            draco.LearnSpell(sectumsempra);

            luna.LearnSpell(expelliarmus);
            luna.LearnSpell(petrificus);
            luna.LearnSpell(stupefy);
            luna.LearnSpell(incendio);
            luna.LearnSpell(tarantallegra);

            hermione.LearnSpell(expelliarmus);
            hermione.LearnSpell(stupefy);
            hermione.LearnSpell(petrificus);
            hermione.LearnSpell(protego);

            neville.LearnSpell(stupefy);
            neville.LearnSpell(incendio);
            neville.LearnSpell(protego);
            neville.LearnSpell(petrificus);

            // --- Клуб ---
            DuelingClub club = new DuelingClub();

            // --- Демонстрація роботи фабрики ---
            Console.WriteLine("\n ІНФОРМАЦІЯ ПРО ТИПИ ДУЕЛЕЙ:\n");
            foreach (DuelType type in Enum.GetValues(typeof(DuelType)))
            {
                Console.WriteLine(DuelFactory.GetDuelInfo(type));
            }

            Console.WriteLine("\n\n ПОЧАТОК ДУЕЛЕЙ! \n");
            Console.ReadKey();

            // --- Дуелі різних типів ---
            
            // Тренувальна дуель
            BaseDuel training = DuelFactory.CreateDuel(DuelType.Training);
            club.HostDuel(neville, luna, training);

            // Звичайна дуель
            BaseDuel standard = DuelFactory.CreateDuel(DuelType.Standard);
            club.HostDuel(harry, draco, standard);

            // Швидка дуель
            BaseDuel quick = DuelFactory.CreateDuel(DuelType.Quick);
            club.HostDuel(hermione, luna, quick);

            // Турнірна дуель
            BaseDuel tournament = DuelFactory.CreateDuel(DuelType.Tournament);
            club.HostDuel(harry, hermione, tournament);

            // Смертельна дуель
            BaseDuel deathMatch = DuelFactory.CreateDuel(DuelType.DeathMatch);
            club.HostDuel(draco, neville, deathMatch);

            // Випадкові дуелі
            Console.WriteLine("\n\n ВИПАДКОВІ ДУЕЛІ! \n");
            Console.ReadKey();
            club.HostRandomDuel(harry, luna);
            club.HostRandomDuel(hermione, draco);

            // --- Турнір ---
            Console.WriteLine("\n\n ЧАС ДЛЯ ВЕЛИКОГО ТУРНІРУ! ");
            Console.ReadKey();
            club.HostTournament(harry, draco, luna, hermione, neville);

            // --- Статистика ---
            club.PrintStatistics();

            // --- Історія дуелей ---
            Console.WriteLine("\n\n ІСТОРІЯ ДУЕЛЕЙ:");
            Console.WriteLine("\nНатисніть будь-яку клавішу для перегляду історії кожного чарівника...\n");
            Console.ReadKey();

            harry.GetDuelHistory();
            Console.ReadKey();

            draco.GetDuelHistory();
            Console.ReadKey();

            luna.GetDuelHistory();
            Console.ReadKey();

            hermione.GetDuelHistory();
            Console.ReadKey();

            neville.GetDuelHistory();

            Console.WriteLine("\n\n ДЯКУЄМО ЗА ГРУ! ");
            Console.ReadKey();
        }
    }
}