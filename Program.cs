using System;
using System.Threading.Tasks;
using ConsoleApp1.Services;
using ConsoleApp1.Models;
using System.Linq;

namespace ConsoleApp1
{
    class Program
    {
        static async Task Main(string[] args)
        {
            LibraryService service = new LibraryService();
            Console.WriteLine("Зареждане на базата данни...");
            await service.InitializeAsync();

            bool appRunning = true;

            while (appRunning)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("   БИБЛИОТЕЧНА СИСТЕМА (ConsoleApp1)    ");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Вход като АДМИНИСТРАТОР");
                Console.WriteLine("2. Вход като СТУДЕНТ");
                Console.WriteLine("0. ИЗХОД ОТ ПРОГРАМАТА");
                Console.WriteLine("========================================");
                Console.Write("Вашият избор: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        await RunAdminMenu(service);
                        break;
                    case "2":
                        await RunStudentMenu(service);
                        break;
                    case "0":
                        appRunning = false;
                        Console.WriteLine("Довиждане!");
                        break;
                    default:
                        Console.WriteLine("Невалиден избор! Натиснете клавиш...");
                        Console.ReadKey();
                        break;
                }
            }
        }
        static async Task RunAdminMenu(LibraryService service)
        {
            bool inAdmin = true;
            while (inAdmin)
            {
                Console.Clear();
                Console.WriteLine("--- ПАНЕЛ НА АДМИНИСТРАТОРА ---");
                Console.WriteLine("1. Добави нов СТУДЕНТ");
                Console.WriteLine("2. Редактирай СТУДЕНТ");
                Console.WriteLine("3. Изтрий СТУДЕНТ");
                Console.WriteLine("4. Виж всички СТУДЕНТИ");
                Console.WriteLine("-----------------------------");
                Console.WriteLine("5. Добави нова КНИГА");
                Console.WriteLine("6. Редактирай КНИГА");
                Console.WriteLine("7. Изтрий КНИГА");
                Console.WriteLine("8. Виж/Търси КНИГИ");
                Console.WriteLine("0. <-- Назад към главното меню");
                Console.Write("Избор: ");

                var input = Console.ReadLine();

                try
                {
                    switch (input)
                    {
                        case "1":
                            Console.Write("Име: ");
                            string name = Console.ReadLine();
                            Console.Write("Email: ");
                            string email = Console.ReadLine();
                            await service.AddStudentAsync(name, email);
                            Console.WriteLine("Успешно добавен студент!");
                            break;

                        case "2":
                            Console.Write("Въведете ID на студент за редакция: ");
                            int editSId = int.Parse(Console.ReadLine());
                            Console.Write("Ново име (Enter за да остане същото): ");
                            string newName = Console.ReadLine();
                            Console.Write("Нов Email (Enter за да остане същия): ");
                            string newEmail = Console.ReadLine();
                            await service.EditStudentAsync(editSId, newName, newEmail);
                            Console.WriteLine("Данните са обновени!");
                            break;

                        case "3":
                            Console.Write("Въведете ID на студент за изтриване: ");
                            int delSId = int.Parse(Console.ReadLine());
                            await service.DeleteStudentAsync(delSId);
                            Console.WriteLine("Студентът е изтрит успешно.");
                            break;

                        case "4":
                            var students = service.GetAllStudents();
                            Console.WriteLine($"\nСписък студенти ({students.Count}):");
                            foreach (var s in students) Console.WriteLine(s);
                            break;

                        case "5":
                            Console.Write("Заглавие: ");
                            string title = Console.ReadLine();
                            Console.Write("Автор: ");
                            string author = Console.ReadLine();
                            await service.AddBookAsync(title, author);
                            Console.WriteLine("Книгата е добавена!");
                            break;

                        case "6":
                            Console.Write("Въведете ID на книга за редакция: ");
                            int editBId = int.Parse(Console.ReadLine());
                            Console.Write("Ново заглавие (Enter за запазване): ");
                            string newTitle = Console.ReadLine();
                            Console.Write("Нов автор (Enter за запазване): ");
                            string newAuthor = Console.ReadLine();
                            await service.EditBookAsync(editBId, newTitle, newAuthor);
                            Console.WriteLine("Книгата е обновена!");
                            break;

                        case "7":
                            Console.Write("Въведете ID на книга за изтриване: ");
                            int delBId = int.Parse(Console.ReadLine());
                            await service.DeleteBookAsync(delBId);
                            Console.WriteLine("Книгата е изтрита от библиотеката.");
                            break;

                        case "8":
                            Console.Write("Търсене (Натиснете Enter за всички): ");
                            string q = Console.ReadLine();
                            var books = service.SearchBooks(q);
                            foreach (var b in books) Console.WriteLine(b);
                            break;

                        case "0":
                            inAdmin = false;
                            break;

                        default:
                            Console.WriteLine("Невалидна опция.");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("ГРЕШКА: Моля, въвеждайте валидно число за ID.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"ГРЕШКА: {ex.Message}");
                }

                if (inAdmin)
                {
                    Console.WriteLine("\nНатиснете клавиш за продължение...");
                    Console.ReadKey();
                }
            }
        }
        static async Task RunStudentMenu(LibraryService service)
        {
            Console.Clear();
            Console.WriteLine("--- ВХОД ЗА СТУДЕНТИ ---");
            Console.Write("Моля, въведете вашето студентско ID: ");

            string idInput = Console.ReadLine();
            if (!int.TryParse(idInput, out int studentId))
            {
                Console.WriteLine("Невалиден формат на ID. Натиснете клавиш...");
                Console.ReadKey();
                return;
            }

            var allStudents = service.GetAllStudents();
            var currentStudent = allStudents.FirstOrDefault(s => s.Id == studentId);

            if (currentStudent == null)
            {
                Console.WriteLine("Студент с такова ID не е намерен! Обърнете се към администратор.");
                Console.ReadKey();
                return;
            }

            bool inStudent = true;
            while (inStudent)
            {
                Console.Clear();
                Console.WriteLine($"Здравейте, {currentStudent.Name}!");
                Console.WriteLine("1. Търсене на книги");
                Console.WriteLine("2. Заемане на книга");
                Console.WriteLine("3. Връщане на книга");
                Console.WriteLine("0. <-- Изход (Logout)");
                Console.Write("Избор: ");

                var input = Console.ReadLine();

                try
                {
                    switch (input)
                    {
                        case "1":
                            Console.Write("Търсене по заглавие/автор: ");
                            string query = Console.ReadLine();
                            var books = service.SearchBooks(query);

                            Console.WriteLine("\nНамерени книги:");
                            foreach (var b in books) Console.WriteLine(b);
                            break;

                        case "2":
                            Console.Write("Въведете ID на книгата, която искате да заемете: ");
                            int borrowId = int.Parse(Console.ReadLine());
                            await service.BorrowBookAsync(borrowId, currentStudent.Id);
                            Console.WriteLine("Успешно заехте книгата!");
                            break;

                        case "3":
                            Console.Write("Въведете ID на книгата, която връщате: ");
                            int returnId = int.Parse(Console.ReadLine());
                            await service.ReturnBookAsync(returnId);
                            Console.WriteLine("Книгата е върната успешно.");
                            break;

                        case "0":
                            inStudent = false;
                            break;

                        default:
                            Console.WriteLine("Невалидна опция.");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("ГРЕШКА: Моля въвеждайте само цифри за ID.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"ГРЕШКА: {ex.Message}");
                }

                if (inStudent)
                {
                    Console.WriteLine("\nНатиснете клавиш за продължение...");
                    Console.ReadKey();
                }
            }
        }
    }
}