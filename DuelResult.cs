using System;

namespace DuelingSystem
{
    public class DuelResult
    {
        public int DuelNumber { get; }    
        public string Winner { get; }
        public string Log { get; }

        public DuelResult(int duelNumber, string winner, string log)
        {
            DuelNumber = duelNumber;
            Winner = winner;
            Log = log;
        }

        public void Print()
        {
            Console.WriteLine($"Дуель #{DuelNumber}: {Winner}");
            Console.WriteLine(Log);
        }
    }
}