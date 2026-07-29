// Utilities/FileHelper.cs (добавляем вспомогательный класс)
using System;
using System.IO;

namespace FileEditorProject.Utilities
{
    public static class FileHelper
    {
        public static string GetFileSizeString(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            double len = bytes;
            int order = 0;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }

        public static void EnsureDirectoryExists(string path)
        {
            string directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }

        public static string GetFileExtension(string fileName)
        {
            return Path.GetExtension(fileName);
        }

        public static bool IsTextFile(string filePath)
        {
            string ext = Path.GetExtension(filePath).ToLower();
            return ext == ".txt" || ext == ".log" || ext == ".xml" || ext == ".json";
        }
    }
}