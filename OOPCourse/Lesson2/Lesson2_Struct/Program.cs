using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Lesson2_Struct
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Struct — копирование значения
            Point p1 = new Point { X = 1, Y = 2 };
            Point p2 = p1;
            p2.X = 99;
            Console.WriteLine("=== Struct ===");
            Console.Write("p1: "); p1.Print();   // (1, 2)
            Console.Write("p2: "); p2.Print();   // (99, 2)

            // 2. Class — копирование ссылки
            Player alice = new Player { Name = "Алиса", Health = 100 };
            Player clone = alice;
            clone.Health = 1;
            Console.WriteLine("=== Class ===");
            Console.WriteLine($"alice.Health = {alice.Health}");   // 1

            // 3. Передача в метод
            int number = 5;
            ChangeInt(number);
            Console.WriteLine("=== By value ===");
            Console.WriteLine($"number после ChangeInt: {number}");   // 5

            Player bob = new Player { Name = "Боб", Health = 100 };
            ChangePlayer(bob);
            Console.WriteLine($"bob.Health после ChangePlayer: {bob.Health}");   // 999

            // 4. ref
            int a = 1, b = 2;
            Swap(ref a, ref b);
            Console.WriteLine("=== ref ===");
            Console.WriteLine($"a={a}, b={b}");   // a=2, b=1

            // 5. Nullable<T>
            int? maybeAge = null;
            Console.WriteLine("=== Nullable ===");
            Console.WriteLine($"maybeAge.HasValue = {maybeAge.HasValue}");   // False
            maybeAge = 25;
            Console.WriteLine($"maybeAge = {maybeAge.Value}");               // 25
        }

        static void ChangeInt(int x) { x = 999; }
        static void ChangePlayer(Player p) { p.Health = 999; }
        static void Swap(ref int a, ref int b) { int t = a; a = b; b = t; }
    }
}
struct Point
{
    public int X;
    public int Y;

    public void Print()
    {
        Console.WriteLine($"Point({X}, {Y})");
    }
}
class Player
{
    public string Name;
    public int Health;
}
