using System;
using System.IO;
using System.Text;
using System.Runtime.Serialization.Formatters.Binary;
using System.Xml.Serialization;

namespace FileEditorProject.Models
{
    [Serializable]
    public class TextFile
    {
        public string FileName { get; set; }
        public string Content { get; set; }
        public DateTime LastModified { get; set; }
        public string FilePath { get; set; }

        public TextFile()
        {
            Content = string.Empty;
            LastModified = DateTime.Now;
        }

        public TextFile(string fileName, string content)
        {
            FileName = fileName;
            Content = content;
            LastModified = DateTime.Now;
        }

        public TextFile(string filePath)
        {
            FilePath = filePath;
            FileName = Path.GetFileName(filePath);
            LoadFromFile();
        }

        public void LoadFromFile()
        {
            if (File.Exists(FilePath))
            {
                Content = File.ReadAllText(FilePath, Encoding.UTF8);
                LastModified = File.GetLastWriteTime(FilePath);
            }
            else
            {
                throw new FileNotFoundException($"Файл {FilePath} не найден");
            }
        }

        public void SaveToFile()
        {
            if (string.IsNullOrEmpty(FilePath))
            {
                FilePath = Path.Combine(Directory.GetCurrentDirectory(), FileName);
            }
            File.WriteAllText(FilePath, Content, Encoding.UTF8);
            LastModified = DateTime.Now;
        }

        // Бинарная сериализация
        public void SaveBinary(string filePath)
        {
            try
            {
                BinaryFormatter formatter = new BinaryFormatter();
                using (FileStream stream = new FileStream(filePath, FileMode.Create))
                {
                    formatter.Serialize(stream, this);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка бинарной сериализации: {ex.Message}");
            }
        }

        public static TextFile LoadBinary(string filePath)
        {
            try
            {
                BinaryFormatter formatter = new BinaryFormatter();
                using (FileStream stream = new FileStream(filePath, FileMode.Open))
                {
                    return (TextFile)formatter.Deserialize(stream);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка бинарной десериализации: {ex.Message}");
            }
        }

        // XML сериализация
        public void SaveXml(string filePath)
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(TextFile));
                using (FileStream stream = new FileStream(filePath, FileMode.Create))
                {
                    serializer.Serialize(stream, this);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка XML сериализации: {ex.Message}");
            }
        }

        public static TextFile LoadXml(string filePath)
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(TextFile));
                using (FileStream stream = new FileStream(filePath, FileMode.Open))
                {
                    return (TextFile)serializer.Deserialize(stream);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка XML десериализации: {ex.Message}");
            }
        }

        public override string ToString()
        {
            return $"Файл: {FileName}, Размер: {Content.Length} символов, Изменен: {LastModified}";
        }
    }
}