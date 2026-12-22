using System;
using System.Collections.Generic;

namespace NekiyeNotess
{
    internal class Program
    {
        static List<string> notes = new List<string>();
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("2. Показать заметки");
                Console.WriteLine("0. Выход");
                Console.WriteLine("Выбор");
                string choice = Console.ReadLine();
                if (choice == "2")
                {
                    ListNotes();
                }
                else if (choice == "3")
                    Console.WriteLine($"1. Добавить заметку.");
                Console.WriteLine($"0. Выход");
                if (choice == "1")
                {
                    AddNote();
                }
                else if (choice == "0")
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
        static void ListNotes()
        {
            if (notes.Count == 0)
            {
                Console.WriteLine("Заметок нет");
                return;
            }
            for (int i = 0; i < notes.Count; i++)
            {
                Console.WriteLine($"{i + 1}.{notes[i]}");
            }
            
        }
    }
}