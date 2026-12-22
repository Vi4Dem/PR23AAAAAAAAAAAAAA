using System;
using System.Collections.Generic;

namespace NekiyeNotess
{
    internal class Program
    {
        static List<string> notes= new List<string>();
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine($"1. Добавить заметку.");
                Console.WriteLine($"0. Выход");
                string choice = Console.ReadLine();
                if ( choice == "1")
                {
                    AddNote();
                }
                else if ( choice == "0")
                {
                    break;
                }
            }
        }
        static void AddNote()
        {
            Console.Write($"Введите заметку: ");
            string note = Console.ReadLine();
            notes.Add(note);
            Console.WriteLine($"Заметка добавлена.");
        }
    }
}
