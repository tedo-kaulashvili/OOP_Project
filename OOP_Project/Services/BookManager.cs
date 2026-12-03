using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using OOP_Project.Database;
using OOP_Project.Exceptions;
using OOP_Project.Extensions;
using OOP_Project.Interfaces;
using OOP_Project.Models;

namespace OOP_Project.Services
{
    internal class BookManager : IBookService
    {
        private readonly BookDatabase _db;
        private readonly List<Book> _books;

        public BookManager(BookDatabase db)
        {
            _db = db;
            _books = db.Load();
        }

        public void Add(Book book)
        {
            if (!book.Title.IsValidText() || !book.Author.IsValidText())
                throw new InvalidBookException("Title or author is invalid.");
            if (book.Year < 1000 || book.Year > DateTime.Now.Year)
                throw new InvalidBookException("Publication year is invalid.");

            _books.Add(book);
            _db.Save(_books);
        }

        public List<Book> GetAll() => _books;

        public List<Book> FindByTitle(string title) =>
            _books.Where(b => b.Title.Contains(title, StringComparison.OrdinalIgnoreCase)).ToList();

        public bool Remove(string title)
        {
            Book? b = _books.Find(x => x.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
            if (b == null) return false;
            _books.Remove(b);
            _db.Save(_books);
            return true;
        }
    }
}