using LabProject.Enums;
using LabProject.Models;
using LabProject.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace LabProject.Services
{
    public class BookService
    {
        public List<Book> _books = new List<Book>();

        private readonly string _bookFilePath = @"C:\Users\ertug\Desktop\\LabProject\LabProject\Files\Books.json";
       public BookService()
        {
            LoadData();
        }
        public void AddBook()
        {
            string name = string.Empty;
            string author = string.Empty;
            int stock = 0;
            while (true)
            {
                Console.Write("Enter book name(or type 'menu' to back) : ");
                string? input = Console.ReadLine()?.Trim();

                if (input?.ToLower() == "menu")
                {
                    Console.WriteLine("Returning to menu...");
                    return;
                }
                if (string.IsNullOrEmpty(input))
                {
                    Console.WriteLine("Error:Book name cannot be empty. Please try again.\n");
                    continue;
                }
                if (_books.Any(b => b.Name.ToLower() == input.ToLower()))
                {
                    Console.WriteLine("Error: Book already exists.\n");
                    continue;
                }
                name = input;
                break;

            }
            while (true)
            {
                Console.WriteLine("Enter author name (or type 'menu' to back ): ");
                string? input2 = Console.ReadLine();

                if (input2?.ToLower() == "menu")
                {
                    Console.WriteLine("Returning to menu...");
                    return;
                }
                if (string.IsNullOrEmpty(input2))
                {
                    Console.WriteLine("Error: Author name cannot be empty.\n");
                    continue;
                }
                if (!Regex.IsMatch(input2, @"^[a-zA-Z\s]+$"))
                {
                    Console.WriteLine("Error: Author name can only contain letters. ");
                    continue;
                }

                author = input2;
                break;
            }
            while (true)
            {
                Console.WriteLine("Enter stock (or type 'menu' to back): ");
                string? input = Console.ReadLine();

                if (input?.ToLower() == "menu")
                {
                    Console.WriteLine("Returning to menu...");
                    return;
                }
                if (!int.TryParse(input, out stock) || stock <= 0)
                {
                    Console.WriteLine("Error: Stock must be a positive number. \n");
                    continue;
                }
                break;
            }
            Book newBook = new Book
            {
                Name = name,
                Author = author,
                Stock = stock,
                OriginalStock = stock,
                Status = BookStatus.Available
            };
            _books.Add(newBook);
            SaveData();
            Console.WriteLine("Book added successfully!");
            newBook.PrintInfo();
        }
        public void RemoveBook()
        {
            ShowAllBooks();
            while (true)
            {
                Console.WriteLine("Enter Book Id to remove (or 'menu' to back): ");
                string? input = Console.ReadLine()?.Trim();

                if (input?.ToLower() == "menu")
                {
                    Console.WriteLine("Returning to menu...");
                    return;
                }

                if (!Guid.TryParse(input, out Guid id))
                {
                    Console.WriteLine("Error: Invalid ID format. Please try again.\n");
                    continue;
                }

                var bookToRemove = _books.FirstOrDefault(b => b.Id == id);

                if (bookToRemove == null)
                {
                    Console.WriteLine("Error: Book not found.\n");
                    continue;
                }

                _books.Remove(bookToRemove);
                SaveData();
                Console.WriteLine($"Book'{bookToRemove.Name}' removed successfully!\n");
                break;
            }
        }
        public void GetBookById()
        {
            Book bookToShow = null;

            while (true)
            {
                Console.WriteLine("Enter Book Id to search (or 'menu' to back): ");
                string? input = Console.ReadLine()?.Trim();
                if (input?.ToLower() == "menu")
                {
                    Console.WriteLine("Returning to menu...");
                    return;
                }
                if (!Guid.TryParse(input, out Guid id))
                {
                    Console.WriteLine("Error: Invalid ID format. Please try again.\n");
                    continue;
                }

                Book book = _books.FirstOrDefault(b => b.Id == id);

                if (book == null)
                {
                    Console.WriteLine("Error: Book not found.\n");
                    continue;
                }
                bookToShow = book;
                break;
            }
            bookToShow.PrintInfo();
        }
        public void ShowAllBooks()
        {
            Console.Clear();
            Console.WriteLine("==================================================================");
            Console.WriteLine(string.Format("| {0,-36} | {1,-10} | {2,-8} | {3,-5} |", "BOOK ID", "NAME", "AUTHOR", "STOCK"));
            Console.WriteLine("==================================================================");

            if (_books.Count == 0)
            {
                Console.WriteLine("The library is currently empty.");
                return;
            }
            foreach (Book book in _books)
            {
                if (book.Stock <= 5)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }
                Console.WriteLine(string.Format("| {0,-36} | {1,-10} | {2,-8} | {3,-5} |", book.Id, book.Name, book.Author, book.Stock));
                Console.ResetColor();
            }
            Console.WriteLine("==================================================================");
        }
        public void BorrowBook()
        {
            ShowAllBooks();
            while (true)
            {
                Console.Write("Enter Book ID to borrow (or 'menu'): ");
                string? input = Console.ReadLine()?.Trim();

                if (input?.ToLower() == "menu") return;

                if (!Guid.TryParse(input, out Guid id))
                {
                    Console.WriteLine("Error: Invalid ID format.\n");
                    continue;
                }

                var book = _books.FirstOrDefault(b => b.Id == id);

                if (book == null)
                {
                    Console.WriteLine("Error: Book not found.\n");
                    continue;
                }
                if (book.Stock <= 0)
                {
                    Console.WriteLine($"Error: '{book.Name}' is out of stock.\n");
                    continue;
                }
                
                    book.Stock -= 1;
                    book.Status = BookStatus.Borrowed;
                    SaveData();

                    Console.WriteLine($"Success: You have borrowed '{book.Name}'.");
                    break;
                }
            }
        
        public void ReturnBook()
        {
            while (true)
            {
                Console.Write("Enter Book ID to return (or 'menu'): ");
                string? input = Console.ReadLine()?.Trim();

                if (input?.ToLower() == "menu") return;

                if (!Guid.TryParse(input, out Guid id))
                {
                    Console.WriteLine("Error: Invalid ID format.\n");
                    continue;
                }

                var book = _books.FirstOrDefault(b => b.Id == id);
                if (book == null)
                {
                    Console.WriteLine("Error: Book not found.\n");
                    continue;
                }
                if (book.Stock >= book.OriginalStock)
                {
                    Console.WriteLine("Error: All copies of this book are already in the library.");
                    return;
                }
                book.Stock += 1;
                book.Status = (book.Stock >= book.OriginalStock) ? BookStatus.Available : BookStatus.Borrowed;
                SaveData();

                Console.WriteLine($"Success: '{book.Name}' has been returned successfully.");
                break;
            }
        }

        private void LoadData()
        {
            _books = Repository.Deserialize<Book>(_bookFilePath);
        }

        private void SaveData()
        {
            Repository.Serialize(_bookFilePath, _books);
        }

    }
}
    


