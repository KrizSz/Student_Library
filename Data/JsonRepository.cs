using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using ConsoleApp1.Models;

namespace ConsoleApp1.Data
{
    public class JsonRepository<T>
    {
        private readonly string _filePath;

        public JsonRepository(string fileName)
        {
            _filePath = fileName;
            if (!File.Exists(_filePath))
            {
                File.WriteAllText(_filePath, "[]");
            }
        }
        public async Task<List<T>> LoadAllAsync()
        {
            using FileStream stream = File.OpenRead(_filePath);
            return await JsonSerializer.DeserializeAsync<List<T>>(stream) ?? new List<T>();
        }
        public async Task SaveAllAsync(List<T> data)
        {
            using FileStream stream = File.Create(_filePath);
            await JsonSerializer.SerializeAsync(stream, data, new JsonSerializerOptions { WriteIndented = true });
        }
    }
}