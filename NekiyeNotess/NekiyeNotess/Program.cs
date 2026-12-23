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
                //ошибк
                Console.WriteLine("1. Добавить заметку.");
                Console.WriteLine("2. Показать заметки");
                Console.WriteLine("3. Удалить заметку.");
                Console.WriteLine("4. Поиск заметок");
                Console.WriteLine("0. Выход");
                Console.WriteLine("Выбор");
                string choice = Console.ReadLine();
                if (choice == "2")
                {
                    ListNotes();
                }
                else if (choice == "3")
                {
                    DeleteNotes();
                }    
                if (choice == "1")
                {
                    AddNote();
                }
                else if (choice == "0")
                {
                    break;
                }
                else if (choice == "4")
                {
                    SearchNotes();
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
        static void DeleteNotes()
        {
            if (notes.Count == 0)
            {
                Console.WriteLine("Заметок нет.");
                return;
            }
            Console.Write("Номер заметки для удаления: ");
            if (int.TryParse(Console.ReadLine(), out int id) && id >= 1 && id <= notes.Count)
            {
                notes.RemoveAt(id-1);
                Console.WriteLine("Заметка удалена.");
            } 
            else
            {
                Console.WriteLine("Неверный номер.");
            }
        }
        static void SearchNotes()
        {
            Console.Write("Ввведите текст для поиска: ");
            string query = Console.ReadLine();
            bool found = false;
            for (int i=  0; i < notes.Count; i++)
            {
                if (notes[i].ToLower().Contains(query.ToLower()))
                {
                    Console.WriteLine($"{i + 1}.{notes[i]}");
                    found = true;
                }
            }
            if (!found)
            {
                Console.WriteLine("Ничего не найдено.");
            }
        }
    }
}