using System;
using System.Collections.Generic;
using System.Linq;
using LibraryManagement;
class Program
{
    static void Main()
    {
        List<Book> books = new List<Book>();

        while (true)
        {
            Console.WriteLine("\n=== Library Management System ===");
            Console.WriteLine("1. Add Book");
            Console.WriteLine("2. View Books");
            Console.WriteLine("3. Delete Book");
            Console.WriteLine("4. Exit");

            Console.Write("Enter your choice: ");
            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Enter Book ID: ");
                    int id = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Enter Book Title: ");
                    string title = Console.ReadLine();

                    Console.Write("Enter Author Name: ");
                    string author = Console.ReadLine();

                    Book book = new Book();
                    book.Id = id;
                    book.Title = title;
                    book.Author = author;
                    books.Add(book);
                    Console.WriteLine("Book Added Successfully!");
                    break;
                case 2:
                    if (books.Count == 0)
                    {
                        Console.WriteLine("No books available!");
                    }
                    else
                    {
                        foreach (Book b in books)
                        {
                            b.DisplayBook();
                            Console.WriteLine("------------------");
                        }
                    }
                    break;

                case 3:
                    Console.Write("Enter Book ID to Delete: ");
                    int deleteId = Convert.ToInt32(Console.ReadLine());

                    Book bookToDelete = books.FirstOrDefault(b => b.Id == deleteId);

                    if (bookToDelete != null)
                    {
                        books.Remove(bookToDelete);
                        Console.WriteLine("Book Deleted Successfully!");
                    }
                    else
                    {
                        Console.WriteLine("Book Not Found!");
                    }
                    break;

                case 4:
                    Console.WriteLine("Thank You!");
                    return;

                default:
                    Console.WriteLine("Invalid Choice!");
                    break;
            }
        }
    }
}