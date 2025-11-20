using System;

namespace DuelingSystem
{
    public enum DuelType
    {
        Standard,
        Tournament,
        Training,
        DeathMatch,
        Quick
    }

    public class DuelFactory
    {
        public static BaseDuel CreateDuel(DuelType type)
        {
            switch (type)
            {
                case DuelType.Standard:
                    return new StandardDuel();
                case DuelType.Tournament:
                    return new TournamentDuel();
                case DuelType.Training:
                    return new TrainingDuel();
                case DuelType.DeathMatch:
                    return new DeathMatchDuel();
                case DuelType.Quick:
                    return new QuickDuel();
                default:
                    throw new ArgumentException($"Невідомий тип дуелі: {type}");
            }
        }
        public static BaseDuel CreateRandomDuel()
        {
            Random rand = new Random();
            var values = (DuelType[])Enum.GetValues(typeof(DuelType));
            DuelType randomType = values[rand.Next(values.Length)];
            return CreateDuel(randomType);
        }

        // Створення дуелі за рівнем складності
        public static BaseDuel CreateDuelByDifficulty(string difficulty)
        {
            switch (difficulty.ToLower())
            {
                case "easy":
                case "легко":
                    return new TrainingDuel();
                case "normal":
                case "нормально":
                    return new StandardDuel();
                case "hard":
                case "важко":
                    return new TournamentDuel();
                case "extreme":
                case "екстрим":
                    return new DeathMatchDuel();
                default:
                    return new StandardDuel();
            }
        }

        // Отримання інформації про тип дуелі
        public static string GetDuelInfo(DuelType type)
        {
            BaseDuel duel = CreateDuel(type);
            switch (type)
            {
                case DuelType.Standard:
                    return $"Звичайна дуель - класичні правила. Ставка: {duel.GetRatingStake()} балів.";
                case DuelType.Tournament:
                    return $"Турнірна дуель - високі ставки і більше здоров'я. Ставка: {duel.GetRatingStake()} балів.";
                case DuelType.Training:
                    return $"Тренувальна дуель - для практики, зменшена шкода. Ставка: {duel.GetRatingStake()} балів.";
                case DuelType.DeathMatch:
                    return $"Смертельна дуель - подвійна шкода, максимальні ставки! Ставка: {duel.GetRatingStake()} балів.";
                case DuelType.Quick:
                    return $"Швидка дуель - перший до трьох попадань. Ставка: {duel.GetRatingStake()} балів.";
                default:
                    return "Невідомий тип дуелі.";
            }
        }
    }
}