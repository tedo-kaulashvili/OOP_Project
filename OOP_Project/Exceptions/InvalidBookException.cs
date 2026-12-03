using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Project.Exceptions
{
    internal class InvalidBookException : Exception
    {
        public InvalidBookException(string message) : base(message) { }
    }
}