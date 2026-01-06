using System;

namespace ConsoleApp1.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public override string ToString()
        {
            return $"[ID: {Id}] {Name} ({Email})";
        }
    }
}