using System;
using System.Collections.Generic;

namespace LibraryOfBooks
{
    public class Library
    {
        private List<string> _books;

        public Library()
        {
            _books = new List<string>
            {
            "Гарри Потер",
            "Муму",
            "Рассвет Жатвы",
            "Железное пламя",
            "Эйзен",
            "Лес"
            };
        }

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
