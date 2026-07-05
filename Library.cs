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

        public bool AddBook(string nameBook)
        {
            if (nameBook != null)
            {
                if (_books.Contains(nameBook))
                {
                    return false;
                }
            }
            else
            {
                return false;
            }

            _books.Add(nameBook);

            return true;
        }

        public bool DeleteBook(string nameBook)
        {
            if (nameBook != null)
            {
                if (!_books.Contains(nameBook))
                {
                    return false;
                }
            }
            else
            {
                return false;
            }

            _books.Remove(nameBook);

            return true;
        }

        public List<string> ShowBooks()
        {
            return _books;
        }
    }
}