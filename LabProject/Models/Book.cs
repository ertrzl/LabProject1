using LabProject.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabProject.Models
{
    public class Book
    {
        public Guid Id { get; init; }

        private string _name;
        private string _author;
        
        public string Name
        {
            get=> _name;
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    string lower = value.ToLower();
                    _name= char.ToUpper(lower[0]) + lower.Substring(1);
                }
                else
                {
                    _name = value;
                }
            }
        }
        public string Author
        {
            get => _author;
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    string lower = value.ToLower();
                    _author = char.ToUpper(lower[0]) + lower.Substring(1);
                }
                else
                {
                    _author = value;
                }
            }
        }
        public int Stock { get; set; }
        public int OriginalStock { get; set; }
        public BookStatus Status { get; set; } = BookStatus.Available;

        public Book()
        {
            Id = Guid.NewGuid();
        }

        public void PrintInfo()
        {
            Console.WriteLine($"ID:{Id} | Name: {Name} | Author: {Author} | Stock: {Stock}");
        }

    }
}
