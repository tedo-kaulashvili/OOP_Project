using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Project.Extensions
{
    internal static class StringExtensions
    {
        public static bool IsValidText(this string? s) =>
            !string.IsNullOrWhiteSpace(s) && !s.Contains('|');
    }
}