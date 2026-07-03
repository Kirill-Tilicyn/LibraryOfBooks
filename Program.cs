using System;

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
}