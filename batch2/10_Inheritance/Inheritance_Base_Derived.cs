// ============================================================
// File: Inheritance_Base_Derived.cs
// Tujuan: Memahami pewarisan: 'Derived : Base' dan akses member.
// ============================================================

using System;

namespace Batch2.Inheritance
{
    internal class Animal
    {
        public string Name { get; set; } = "";  // properti umum untuk semua hewan
        public void Eat() => Console.WriteLine($"{Name} eats."); // perilaku umum
    }

    internal class Dog : Animal
    {
        public void Bark() => Console.WriteLine("Woof!");        // perilaku spesifik Dog
    }

    internal static class Program
    {
        private static void Main()
        {
            var d = new Dog { Name = "Buddy" }; // Dog mewarisi properti 'Name'
            d.Eat();                            // menggunakan method dari Base (Animal)
            d.Bark();                           // method milik Dog sendiri
        }
    }
}
