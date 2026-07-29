using System;
using System.IO;
using System.Linq;
using FileEditorProject.Models;
using FileEditorProject.Services;

namespace FileEditorProject
{
    class Program
    {
        private static TextFile _currentFile;
        private static FileHistory _history;
        private static FileSearchService _searchService;
        private static FileIndexerService _indexerService;

        static void Main(string[] args)
        {
            Console.Title = "Текстовый редактор";
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════╗");
            Console.WriteLine("║        ТЕКСТОВЫЙ РЕДАКТОР               ║");
            Console.WriteLine("╚══════════════════════════════════════════╝");
            Console.ResetColor();

            _history = new FileHistory();
            _searchService = new FileSearchService();
            _indexerService = new FileIndexerService();

            bool exit = false;
            while (!exit)
            {
                try
                {
                    ShowMainMenu();
                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            CreateNewFile();
                            break;
                        case "2":
                            OpenFile();
                            break;
                        case "3":
                            EditFile();
                            break;
                        case "4":
                            SearchFiles();
                            break;
                        case "5":
                            IndexFiles();
                            break;
                        case "6":
                            SerializationDemo();
                            break;
                        case "7":
                            exit = true;
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("\nДо свидания!");
                            Console.ResetColor();
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Неверный выбор!");
                            Console.ResetColor();
                            break;
                    }

                    if (!exit)
                    {
                        Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                        Console.ReadKey();
                        Console.Clear();
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Ошибка: {ex.Message}");
                    Console.ResetColor();
                    Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        static void ShowMainMenu()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n┌────────────────────────────────────────┐");
            Console.WriteLine("│              ГЛАВНОЕ МЕНЮ              │");
            Console.WriteLine("└────────────────────────────────────────┘");
            Console.ResetColor();
            Console.WriteLine("1. Создать новый файл");
            Console.WriteLine("2. Открыть файл");
            Console.WriteLine("3. Редактировать файл");
            Console.WriteLine("4. Поиск файлов по ключевым словам");
            Console.WriteLine("5. Индексация файлов");
            Console.WriteLine("6. Демонстрация сериализации");
            Console.WriteLine("7. Выход");
            Console.Write("\nВаш выбор: ");
        }

        static void CreateNewFile()
        {
            Console.Write("Введите имя файла: ");
            string fileName = Console.ReadLine();

            Console.Write("Введите содержимое файла (или Enter для пустого): ");
            string content = Console.ReadLine();

            _currentFile = new TextFile(fileName, content);
            _history.Clear();
            _history.SaveState(content);

            Console.WriteLine($"Файл {fileName} создан!");
        }

        static void OpenFile()
        {
            Console.Write("Введите путь к файлу: ");
            string path = Console.ReadLine();

            if (!File.Exists(path))
            {
                Console.WriteLine("Файл не найден!");
                return;
            }

            _currentFile = new TextFile(path);
            _history.Clear();
            _history.SaveState(_currentFile.Content);

            Console.WriteLine($"Файл {_currentFile.FileName} загружен!");
            Console.WriteLine($"Содержимое:\n{_currentFile.Content}");
        }

        static void EditFile()
        {
            if (_currentFile == null)
            {
                Console.WriteLine("Сначала откройте или создайте файл!");
                return;
            }

            Console.WriteLine($"Редактирование файла: {_currentFile.FileName}");
            Console.WriteLine("Текущее содержимое:");
            Console.WriteLine(_currentFile.Content);
            Console.WriteLine("\nКоманды:");
            Console.WriteLine("  /save - сохранить файл");
            Console.WriteLine("  /undo - отменить изменение");
            Console.WriteLine("  /redo - повторить изменение");
            Console.WriteLine("  /exit - выйти без сохранения");
            Console.WriteLine("  Введите новый текст (поддерживается многострочный ввод, завершите строкой /end)\n");

            string newContent = "";
            while (true)
            {
                string line = Console.ReadLine();
                if (line == "/end") break;
                if (line == "/save")
                {
                    _currentFile.Content = newContent;
                    _currentFile.SaveToFile();
                    Console.WriteLine("Файл сохранен!");
                    continue;
                }
                if (line == "/undo")
                {
                    newContent = _history.Undo(newContent);
                    Console.WriteLine("Отменено последнее изменение");
                    continue;
                }
                if (line == "/redo")
                {
                    newContent = _history.Redo(newContent);
                    Console.WriteLine("Повторено изменение");
                    continue;
                }
                if (line == "/exit")
                {
                    Console.WriteLine("Выход без сохранения");
                    return;
                }

                newContent += line + "\n";
                _history.SaveState(newContent);
            }

            if (!string.IsNullOrEmpty(newContent))
            {
                _currentFile.Content = newContent.TrimEnd();
                Console.WriteLine("Содержимое обновлено! Не забудьте сохранить.");
            }
        }

        static void SearchFiles()
        {
            Console.Write("Введите директорию для поиска: ");
            string directory = Console.ReadLine();

            if (!Directory.Exists(directory))
            {
                Console.WriteLine("Директория не найдена!");
                return;
            }

            Console.Write("Введите ключевые слова (через запятую): ");
            string keywordsInput = Console.ReadLine();
            string[] keywords = keywordsInput.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                             .Select(k => k.Trim())
                                             .ToArray();

            Console.Write("Искать в поддиректориях? (да/нет): ");
            bool recursive = Console.ReadLine().ToLower() == "да";

            var results = _searchService.SearchByKeywords(directory, keywords, recursive);

            Console.WriteLine($"\nНайдено {results.Count} файлов:");
            foreach (var file in results)
            {
                Console.WriteLine($"- {file.FilePath}");
                Console.WriteLine($"  {file.ToString()}");
                Console.WriteLine();
            }
        }

        static void IndexFiles()
        {
            Console.Write("Введите директорию для индексации: ");
            string directory = Console.ReadLine();

            if (!Directory.Exists(directory))
            {
                Console.WriteLine("Директория не найдена!");
                return;
            }

            Console.Write("Введите ключевые слова для индексации (через запятую): ");
            string keywordsInput = Console.ReadLine();
            string[] keywords = keywordsInput.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                             .Select(k => k.Trim())
                                             .ToArray();

            Console.Write("Индексировать в поддиректориях? (да/нет): ");
            bool recursive = Console.ReadLine().ToLower() == "да";

            _indexerService.IndexDirectory(directory, keywords, recursive);
            _indexerService.PrintIndex();

            Console.WriteLine($"Всего проиндексировано файлов: {_indexerService.GetIndexedFileCount()}");
        }

        static void SerializationDemo()
        {
            Console.WriteLine("\n=== ДЕМОНСТРАЦИЯ СЕРИАЛИЗАЦИИ ===\n");

            TextFile testFile = new TextFile("TestFile.txt", "Это тестовое содержимое для демонстрации сериализации.");

            Console.WriteLine("Исходный файл:");
            Console.WriteLine(testFile);
            Console.WriteLine($"Содержимое: {testFile.Content}");

            // JSON сериализация
            string jsonPath = "test_json.json";
            testFile.SaveJson(jsonPath);
            Console.WriteLine($"\nJSON сериализация выполнена: {jsonPath}");

            TextFile loadedJson = TextFile.LoadJson(jsonPath);
            Console.WriteLine("Загруженный из JSON файла:");
            Console.WriteLine(loadedJson);
            Console.WriteLine($"Содержимое: {loadedJson.Content}");

            // XML сериализация
            string xmlPath = "test_xml.xml";
            testFile.SaveXml(xmlPath);
            Console.WriteLine($"\nXML сериализация выполнена: {xmlPath}");

            TextFile loadedXml = TextFile.LoadXml(xmlPath);
            Console.WriteLine("Загруженный из XML файла:");
            Console.WriteLine(loadedXml);
            Console.WriteLine($"Содержимое: {loadedXml.Content}");

            // Демонстрация Memento
            Console.WriteLine("\n=== ДЕМОНСТРАЦИЯ MEMENTO ===\n");
            var history = new FileHistory();
            string content = "Первая версия";
            history.SaveState(content);

            content = "Вторая версия";
            history.SaveState(content);

            content = "Третья версия";
            history.SaveState(content);

            Console.WriteLine($"Текущее содержимое: {content}");

            content = history.Undo(content);
            Console.WriteLine($"После Undo: {content}");

            content = history.Undo(content);
            Console.WriteLine($"После Undo: {content}");

            content = history.Redo(content);
            Console.WriteLine($"После Redo: {content}");

            // Очищаем тестовые файлы
            if (File.Exists(jsonPath)) File.Delete(jsonPath);
            if (File.Exists(xmlPath)) File.Delete(xmlPath);
            if (File.Exists("TestFile.txt")) File.Delete("TestFile.txt");

            Console.WriteLine("\nТестовые файлы удалены.");
        }
    }
}