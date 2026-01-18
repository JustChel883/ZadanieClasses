using System;

namespace ZadanieClasses
{
    
    static class GameManager
    {
        
        public static int Score = 0;
        public static int Level = 1;

        
        public static void AddScore(int points)
        {
            Score = Score + points;
        }

        
        public static void NextLevel()
        {
            Level = Level + 1;
        }

        
        public static void ShowInfo()
        {
            Console.WriteLine($"Очки: {Score}");
            Console.WriteLine($"Уровень: {Level}");
        }
    }
}