using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ConsoleApp1.Models;
using ConsoleApp1.Data;

namespace ConsoleApp1.Services
{
    public class LibraryService
    {
        private readonly JsonRepository<Book> _bookRepo;
        private readonly JsonRepository<Student> _studentRepo;
        private List<Book> _books;
        private List<Student> _students;
        public LibraryService()
        {
            _bookRepo = new JsonRepository<Book>("books.json");
            _studentRepo = new JsonRepository<Student>("students.json");
            _books = new List<Book>();
            _students = new List<Student>();
        }
        public async Task InitializeAsync()
        {
            _books = await _bookRepo.LoadAllAsync();
            _students = await _studentRepo.LoadAllAsync();
        }
        private async Task SaveChangesAsync()
        {
            await _bookRepo.SaveAllAsync(_books);
            await _studentRepo.SaveAllAsync(_students);
        }
        public async Task AddBookAsync(string title, string author)
        {
            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author))
                throw new ArgumentException("Невалидни данни за книга.");

            int newId = _books.Any() ? _books.Max(b => b.Id) + 1 : 1;
            _books.Add(new Book { Id = newId, Title = title, Author = author, IsBorrowed = false });
            await SaveChangesAsync();
        }
        public List<Book> SearchBooks(string query)
        {
            return _books
                .Where(b => b.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                            b.Author.Contains(query, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        public async Task AddStudentAsync(string name, string email)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Името е задължително.");

            int newId = _students.Any() ? _students.Max(s => s.Id) + 1 : 1;
            _students.Add(new Student { Id = newId, Name = name, Email = email });
            await SaveChangesAsync();
        }
        public List<Student> GetAllStudents() => _students;
        public async Task BorrowBookAsync(int bookId, int studentId)
        {
            var book = _books.FirstOrDefault(b => b.Id == bookId);
            var student = _students.FirstOrDefault(s => s.Id == studentId);

            if (book == null) throw new Exception("Книгата не е намерена.");
            if (student == null) throw new Exception("Студентът не е намерен.");
            if (book.IsBorrowed) throw new Exception("Книгата вече е заета.");

            book.IsBorrowed = true;
            book.BorrowedByStudentId = student.Id;
            await SaveChangesAsync();
        }
        public async Task ReturnBookAsync(int bookId)
        {
            var book = _books.FirstOrDefault(b => b.Id == bookId);
            if (book == null) throw new Exception("Книгата не е намерена.");
            if (!book.IsBorrowed) throw new Exception("Тази книга не е заета.");

            book.IsBorrowed = false;
            book.BorrowedByStudentId = null;
            await SaveChangesAsync();
        }
        public async Task DeleteStudentAsync(int id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            if (student == null) throw new Exception("Студент с това ID не съществува.");

            bool hasBooks = _books.Any(b => b.BorrowedByStudentId == id);
            if (hasBooks) throw new Exception("Не може да изтриете студент, който не е върнал всички книги!");

            _students.Remove(student);
            await SaveChangesAsync();
        }

        public async Task EditStudentAsync(int id, string newName, string newEmail)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            if (student == null) throw new Exception("Студент с това ID не съществува.");
            if (!string.IsNullOrWhiteSpace(newName)) student.Name = newName;
            if (!string.IsNullOrWhiteSpace(newEmail)) student.Email = newEmail;
            await SaveChangesAsync();
        }
        public async Task DeleteBookAsync(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book == null) throw new Exception("Книга с това ID не съществува.");

            if (book.IsBorrowed) throw new Exception("Не може да изтриете книга, която в момента е заета!");

            _books.Remove(book);
            await SaveChangesAsync();
        }

        public async Task EditBookAsync(int id, string newTitle, string newAuthor)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book == null) throw new Exception("Книга с това ID не съществува.");

            if (!string.IsNullOrWhiteSpace(newTitle)) book.Title = newTitle;
            if (!string.IsNullOrWhiteSpace(newAuthor)) book.Author = newAuthor;

            await SaveChangesAsync();
        }
    }
}