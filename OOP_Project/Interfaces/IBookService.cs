using System;
using System.Collections.Generic;
using System.Text;
using OOP_Project.Models;

namespace OOP_Project.Interfaces
{
    internal interface IBookService
    {
        void Add(Book book);
        List<Book> GetAll();
        List<Book> FindByTitle(string title);
        bool Remove(string title);
    }
}