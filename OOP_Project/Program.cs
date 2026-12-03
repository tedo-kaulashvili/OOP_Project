using OOP_Project.Database;
using OOP_Project.Exceptions;
using OOP_Project.Extensions;
using OOP_Project.Interfaces;
using OOP_Project.Models;
using OOP_Project.Services;

IBookService service = new BookManager(new BookDatabase("books.txt"));

while (true)
{
    Console.WriteLine("\n1. Add\n2. Show all\n3. Search\n4. Remove\n0. Exit");
    Console.Write("Choice: ");

    switch (Console.ReadLine())
    {
        case "1":
            string title = ConsoleInput.ReadText("Title: ");
            string author = ConsoleInput.ReadText("Author: ");
            int year = ConsoleInput.ReadInt("Year: ", 1000, DateTime.Now.Year);
            Console.Write("Is it an e-book? (y/n): ");
            try
            {
                if (Console.ReadLine()?.Trim().ToLower() == "y")
                    service.Add(new EBook(title, author, year, ConsoleInput.ReadInt("Size MB: ", 1, 10000)));
                else
                    service.Add(new Book(title, author, year));
                Console.WriteLine("Added.");
            }
            catch (InvalidBookException ex)
            {
                Console.WriteLine(ex.Message);
            }
            break;

        case "2":
            var all = service.GetAll();
            if (all.Count == 0) Console.WriteLine("The list is empty.");
            foreach (Book b in all) Console.WriteLine(b.Describe());
            break;

        case "3":
            var found = service.FindByTitle(ConsoleInput.ReadText("Title: "));
            if (found.Count == 0) Console.WriteLine("Not found.");
            foreach (Book b in found) Console.WriteLine(b.Describe());
            break;

        case "4":
            Console.WriteLine(service.Remove(ConsoleInput.ReadText("Title: ")) ? "Removed." : "Not found.");
            break;

        case "0":
            return;

        default:
            Console.WriteLine("Invalid choice!");
            break;
    }
}