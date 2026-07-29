using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FileEditorProject.Models;

namespace FileEditorProject.Services
{
    public class FileSearchService
    {
        public List<TextFile> SearchByKeywords(string directory, string[] keywords, bool recursive = true)
        {
            if (!Directory.Exists(directory))
                throw new DirectoryNotFoundException($"Директория {directory} не найдена");

            var results = new List<TextFile>();
            var searchOption = recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;

            var files = Directory.GetFiles(directory, "*.txt", searchOption);

            foreach (var filePath in files)
            {
                try
                {
                    var textFile = new TextFile(filePath);
                    bool containsAll = keywords.All(k =>
                        textFile.Content.Contains(k, StringComparison.OrdinalIgnoreCase));

                    if (containsAll)
                    {
                        results.Add(textFile);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при чтении файла {filePath}: {ex.Message}");
                }
            }

            return results;
        }

        public List<TextFile> SearchByKeyword(string directory, string keyword, bool recursive = true)
        {
            return SearchByKeywords(directory, new[] { keyword }, recursive);
        }
    }
}