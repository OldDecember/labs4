using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace FileEditorProject.Services
{
    public class FileIndexerService
    {
        private Dictionary<string, List<string>> _index;
        private string _indexedDirectory;

        public FileIndexerService()
        {
            _index = new Dictionary<string, List<string>>();
        }

        public void IndexDirectory(string directory, string[] keywords, bool recursive = true)
        {
            if (!Directory.Exists(directory))
                throw new DirectoryNotFoundException($"Директория {directory} не найдена");

            _indexedDirectory = directory;
            _index.Clear();

            var searchOption = recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
            var files = Directory.GetFiles(directory, "*.txt", searchOption);

            foreach (var keyword in keywords)
            {
                _index[keyword] = new List<string>();

                foreach (var filePath in files)
                {
                    try
                    {
                        string content = File.ReadAllText(filePath);
                        if (content.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                        {
                            _index[keyword].Add(filePath);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка при индексации {filePath}: {ex.Message}");
                    }
                }
            }

            Console.WriteLine($"Индексация завершена. Проиндексировано {files.Length} файлов.");
        }

        public List<string> SearchIndexed(string keyword)
        {
            if (_index.ContainsKey(keyword))
            {
                return _index[keyword];
            }
            return new List<string>();
        }

        public void PrintIndex()
        {
            Console.WriteLine("\n=== ИНДЕКС ФАЙЛОВ ===");
            foreach (var kvp in _index)
            {
                Console.WriteLine($"Ключевое слово: {kvp.Key}");
                foreach (var file in kvp.Value)
                {
                    Console.WriteLine($"  - {file}");
                }
                Console.WriteLine();
            }
        }

        public int GetIndexedFileCount()
        {
            return _index.Values.SelectMany(x => x).Distinct().Count();
        }
    }
}