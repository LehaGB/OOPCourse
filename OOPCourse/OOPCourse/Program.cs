using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPCourse
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            Player alice = new Player();
            alice.Name = "Алиса";
            alice.Health = 100;

            Player bob = new Player();
            bob.Name = "Боб";
            bob.Health = 80;

            alice.Attack();
            bob.Attack();

            Console.WriteLine($"Алиса: {alice.Health} HP, Боб: {bob.Health} HP");

            Player clone = alice;
            clone.Health = 1;
            Console.WriteLine($"Алиса после изменения clone: {alice.Health} HP");
        }
    }
}
class Player
{
    public string Name;
    public int Health;

    public void Attack()
    {
        Console.WriteLine($"{Name} атакует");
    }
}
