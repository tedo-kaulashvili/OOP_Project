using System;
using System.Collections.Generic;
using System.Text;
using OOP_Project.Enums;

namespace OOP_Project.Models
{
    internal class EBook : Book
    {
        public int SizeMb { get; }

        public EBook(string title, string author, int year, int sizeMb) : base(title, author, year)
        {
            SizeMb = sizeMb;
        }

        public override BookType Type => BookType.Electronic;
        public override string Describe() => base.Describe() + $" | E-book ({SizeMb} MB)";
        public override string ToFileLine() => $"{Title}|{Author}|{Year}|{SizeMb}";
    }
}