using System;
using System.Collections.Generic;

namespace Task3_EventBus
{
    public class EventBus
    {
        private readonly Dictionary<string, Action<string>?> subscribers = new Dictionary<string, Action<string>?>();

        public void Subscribe(string eventName, Action<string> handler)
        {
            if (handler == null) return;

            if (subscribers.TryGetValue(eventName, out var existing))
            {
                subscribers[eventName] = existing + handler;
            }
            else
            {
                subscribers[eventName] = handler;
            }
        }

        public void Unsubscribe(string eventName, Action<string> handler)
        {
            if (handler == null) return;

            if (subscribers.TryGetValue(eventName, out var existing) && existing != null)
            {
                existing -= handler;
                subscribers[eventName] = existing;
            }
        }

        public void Publish(string eventName, string data)
        {
            if (subscribers.TryGetValue(eventName, out var handlers))
            {
                handlers?.Invoke(data);
            }
        }
    }

    public class GameSystems
    {
        public static void LogSystem(string msg)
        {
            Console.WriteLine($"[Лог] {msg}");
        }

        public static void UISystem(string msg)
        {
            Console.WriteLine($"[Интерфейс] {msg}");
        }

        public static void SoundSystem(string msg)
        {
            Console.WriteLine($"[Звук] {msg}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            EventBus eventBus = new EventBus();

            eventBus.Subscribe("EnemyKilled", GameSystems.LogSystem);
            eventBus.Subscribe("EnemyKilled", GameSystems.UISystem);

            eventBus.Subscribe("ItemPicked", GameSystems.LogSystem);
            eventBus.Subscribe("ItemPicked", GameSystems.SoundSystem);

            Console.WriteLine("Публикация 'EnemyKilled' ('Гоблин повержен'):");
            eventBus.Publish("EnemyKilled", "Гоблин повержен");

            Console.WriteLine("\nПубликация 'ItemPicked' ('Поднят зелье здоровья'):");
            eventBus.Publish("ItemPicked", "Поднят зелье здоровья");

            Console.WriteLine("\nОтписываем LogSystem от 'EnemyKilled'...");
            eventBus.Unsubscribe("EnemyKilled", GameSystems.LogSystem);

            Console.WriteLine("Публикация 'EnemyKilled' ('Скелет повержен'):");
            eventBus.Publish("EnemyKilled", "Скелет повержен");
        }
    }
}