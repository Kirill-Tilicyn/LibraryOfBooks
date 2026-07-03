using System;
using System.Collections.Generic;

namespace LibraryOfBooks
{
    internal class Program
    {
        public enum MenuAction
        {
            AddBook = 1,
            DeleteBook = 2,
            ShowBooks = 3,
            Exit = 4
        }

        static void Main(string[] args)
        {
            Library library = new Library();

            bool isMenuActive = true;

            while (isMenuActive)
            {
                Console.WriteLine("Выберите действие:");
                Console.WriteLine($"{(int)MenuAction.AddBook} - Добавить книгу");
                Console.WriteLine($"{(int)MenuAction.DeleteBook} - Удалить книгу");
                Console.WriteLine($"{(int)MenuAction.ShowBooks} - Посмотреть список книг");
                Console.WriteLine($"{(int)MenuAction.Exit} - Закончить работу");
                Console.Write("Номер действия: ");
                string userNumberText = Console.ReadLine()?.Trim();
                bool isUserNumberValid = int.TryParse(userNumberText, out int userNumber);

                Console.WriteLine();

                if (isUserNumberValid)
                {
                    MenuAction selectedAction = (MenuAction)userNumber;

                    switch (selectedAction)
                    {
                        case MenuAction.AddBook:
                            library.AddBook();
                            break;

                        case MenuAction.DeleteBook:
                            library.DeleteBook();
                            break;

                        case MenuAction.ShowBooks:
                            library.ShowBooks();
                            break;

                        case MenuAction.Exit:
                            isMenuActive = false;
                            Console.WriteLine("Спасибо за использование нашей программы!");
                            break;

                        default:
                            Console.WriteLine("Действия под таким номером нет!");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Введите число!");
                }

                Console.WriteLine();
            }

            Console.ReadKey();
        }
    }

    public class Library
    {
        private List<string> _books = new List<string>()
        {
            "Гарри Потер",
            "Муму",
            "Рассвет Жатвы",
            "Железное пламя",
            "Эйзен",
            "Лес",
        };

        public void AddBook()
        {
            string userBook = RequestBookFromUser();

            if (userBook != null)
            {
                if (_books.Contains(userBook))
                {
                    Console.WriteLine("Такая книга в библиотеке уже есть!");
                }
                else
                {
                    _books.Add(userBook);
                    Console.WriteLine("Книги добавлена в библиотеку!");
                }
            }
            else
            {
                Console.WriteLine($"Вы ввели некорректное название - {userBook}");
            }
        }

        public void DeleteBook()
        {
            string userBook = RequestBookFromUser();

            if (userBook != null)
            {
                if (_books.Contains(userBook))
                {
                    _books.Remove(userBook);
                    Console.WriteLine("Книга удалена из библиотеки!");
                }
                else
                {
                    Console.WriteLine($"Книги - {userBook} - в библиотеке нет!");
                }
            }
            else
            {
                Console.WriteLine($"Вы ввели некорректное название - {userBook}"); ;
            }
        }

        public void ShowBooks()
        {
            Console.WriteLine("Список книг: ");

            foreach (string book in _books)
            {
                Console.WriteLine(book);
            }
        }

        private string RequestBookFromUser()
        {
            Console.Write("Введите название книги: ");
            string userBook = Console.ReadLine()?.Trim();

            return userBook;
        }
    }
}