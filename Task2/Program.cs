using System;
using System.Collections.Generic;

namespace Task2_DamageProcessor
{
    public class DamageProcessor
    {
        private readonly List<Func<float, float>> modifiers = new List<Func<float, float>>();

        public void AddModifier(Func<float, float> modifier)
        {
            if (modifier != null)
            {
                modifiers.Add(modifier);
            }
        }

        public void RemoveLastModifier()
        {
            if (modifiers.Count > 0)
            {
                modifiers.RemoveAt(modifiers.Count - 1);
            }
        }

        public float Process(float baseDamage)
        {
            float currentDamage = baseDamage;
            foreach (var modifier in modifiers)
            {
                currentDamage = modifier(currentDamage);
            }
            return currentDamage;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            DamageProcessor processor = new DamageProcessor();
            processor.AddModifier(dmg => dmg * 2.0f);
            processor.AddModifier(dmg => dmg - 10.0f);
            processor.AddModifier(dmg => Math.Max(1.0f, dmg * 0.5f));
            float result1 = processor.Process(30.0f);
            Console.WriteLine($"Итоговый урон (с 3 модификаторами): {result1}");
            processor.RemoveLastModifier();

            float result2 = processor.Process(30.0f);
            Console.WriteLine($"Итоговый урон (после удаления защиты от огня): {result2}");
        }
    }
}