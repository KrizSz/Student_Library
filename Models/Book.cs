using System;

namespace ConsoleApp1.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public bool IsBorrowed { get; set; }
        public int? BorrowedByStudentId { get; set; }
        public override string ToString()
        {
            string status = IsBorrowed ? $"Заета от студент #{BorrowedByStudentId}" : "Налична";
            return $"[ID: {Id}] {Title} - {Author} ({status})";
        }
    }
}