using System;
using System.Collections.Generic;
using static System.Collections.Specialized.BitVector32;

namespace LibraryOfBooks
{
    internal class Program
    {
        private enum MenuAction
        {
            AddBook = 1,
            DeleteBook = 2,
            ShowBooks = 3,
            Exit = 4
        }

        public static void Main(string[] args)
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

                    bool hasActionCompleted = false;
                    string userBook = null;

                    List<string> books = new List<string>();

                    if (userNumber == (int)MenuAction.AddBook || userNumber == (int)MenuAction.DeleteBook)
                    {
                        userBook = RequestBookFromUser();
                    }

                    switch (selectedAction)
                    {
                        case MenuAction.AddBook:
                            hasActionCompleted = library.AddBook(userBook);
                            break;

                        case MenuAction.DeleteBook:
                            hasActionCompleted = library.DeleteBook(userBook);
                            break;

                        case MenuAction.ShowBooks:
                            books = library.ShowBooks();
                            break;

                        case MenuAction.Exit:
                            isMenuActive = false;
                            break;

                        default:
                            Console.WriteLine("Действия под таким номером нет!");
                            break;
                    }

                    if (userNumber == (int)MenuAction.AddBook || userNumber == (int)MenuAction.DeleteBook)
                    {
                        if (hasActionCompleted)
                        {
                            Console.WriteLine("Действие выполнено успешно!");
                        }
                        else
                        {
                            Console.WriteLine("Не получилось совершить действие!");
                        }
                    }
                    else if (userNumber == (int)MenuAction.ShowBooks)
                    {
                        foreach (string book in books)
                        {
                            Console.WriteLine(book);
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Введите число!");
                }

                Console.WriteLine();
            }

            Console.WriteLine("Спасибо за использование нашей программы!");
            Console.ReadKey();
        }

        public static string RequestBookFromUser()
        {
            Console.Write("Введите название книги: ");
            string userBook = Console.ReadLine()?.Trim();

            return userBook;
        }
    }
}