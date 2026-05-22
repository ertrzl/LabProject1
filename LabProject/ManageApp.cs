using LabProject.Models;
using LabProject.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabProject
{
    internal class ManageApp
    {
        public void Run()
        {
            BookService bookService = new BookService();

            bool isRunning = true;


            while (isRunning)
            {
                Console.Clear();
                
                Console.WriteLine("\n--- LIBRARY MANAGEMENT SYSTEM ---\n1. Add Book\n2. Remove Book\n3. Get Book By Id\n4. Show All Books\n5. Borrow Book\n6. Return Book\n\n0. Exit");
                
                Console.Write("Enter your choice: ");
                string choice = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(choice))
                    continue;

                switch (choice.Trim())
                {
                    case "1":
                        Console.Clear();
                        bookService.AddBook();
                        break;
                    case "2":
                        Console.Clear();
                        bookService.RemoveBook();
                        break;
                    case "3":
                        Console.Clear();
                        bookService.GetBookById();
                        break;
                    case "4":
                        Console.Clear();
                        bookService.ShowAllBooks();
                        break;
                    case "5":
                        Console.Clear();
                        bookService.BorrowBook();
                        break;
                    case "6":
                        Console.Clear();
                        bookService.ReturnBook();
                        break;
                    case "0":
                        isRunning = false;
                        Console.WriteLine("Exiting...");
                        break;
                    default:
                        Console.WriteLine("Invalid choice, please try again.");
                        break;
                }
                Console.ReadLine();
            }
        }

    }
}
