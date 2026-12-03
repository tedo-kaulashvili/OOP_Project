using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using OOP_Project.Models;

namespace OOP_Project.Database
{
    internal class BookDatabase
    {
        private readonly string _path;

        public BookDatabase(string path) => _path = path;

        public List<Book> Load()
        {
            var books = new List<Book>();
            if (!File.Exists(_path)) return books;

            foreach (string line in File.ReadAllLines(_path))
            {
                string[] p = line.Split('|');
                if (p.Length != 4) continue;
                int year = int.Parse(p[2]);
                int size = int.Parse(p[3]);
                books.Add(size > 0 ? new EBook(p[0], p[1], year, size) : new Book(p[0], p[1], year));
            }
            return books;
        }

        public void Save(List<Book> books) =>
            File.WriteAllLines(_path, books.Select(b => b.ToFileLine()));
    }
}