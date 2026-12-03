using System;
using System.Collections.Generic;
using System.Text;
using OOP_Project.Enums;

namespace OOP_Project.Models
{
    internal class Book
    {
        public string Title { get; }
        public string Author { get; }
        public int Year { get; }

        public Book(string title, string author, int year)
        {
            Title = title;
            Author = author;
            Year = year;
        }

        public virtual BookType Type => BookType.Printed;
        public virtual string Describe() => $"{Title} | {Author} | {Year}";
        public virtual string ToFileLine() => $"{Title}|{Author}|{Year}|0";
    }
}