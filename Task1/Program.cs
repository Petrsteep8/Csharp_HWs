using System;
using System.Collections.Generic;

namespace Task1_Achievements
{
    public class Player
    {
        public string Name { get; set; }
        public int Kills { get; set; }
        public int Gold { get; set; }

        public event Action<string, int>? StatChanged;

        public Player(string name, int kills = 0, int gold = 0)
        {
            Name = name;
            Kills = kills;
            Gold = gold;
        }

        public void AddKill()
        {
            Kills++;
            StatChanged?.Invoke("Kills", Kills);
        }

        public void AddGold(int amount)
        {
            Gold += amount;
            StatChanged?.Invoke("Gold", Gold);
        }
    }

    public class AchievementSystem
    {
        public List<string> Unlocked { get; } = new List<string>();

        public void Check(string stat, int value)
        {
            if (stat == "Kills")
            {
                if (value >= 1)
                {
                    Unlock("Первая кровь");
                }
                if (value >= 10)
                {
                    Unlock("Охотник");
                }
            }
            else if (stat == "Gold")
            {
                if (value >= 100)
                {
                    Unlock("Богач");
                }
            }
        }

        private void Unlock(string achievementName)
        {
            if (!Unlocked.Contains(achievementName))
            {
                Unlocked.Add(achievementName);
                Console.WriteLine($"Достижение разблокировано: {achievementName}");
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Player player = new Player("Герой");
            AchievementSystem achievementSystem = new AchievementSystem();
            player.StatChanged += achievementSystem.Check;
            player.AddKill();
            for (int i = 0; i < 9; i++)
            {
                player.AddKill();
            }
            player.AddGold(150);

            Console.WriteLine("\nСписок открытых достижений:");
            foreach (var ach in achievementSystem.Unlocked)
            {
                Console.WriteLine($"- {ach}");
            }
        }
    }
}