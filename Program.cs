// Program.cs - обновленный метод SerializationDemo
using FileEditorProject.Models;

static void SerializationDemo()
{
    Console.WriteLine("\n=== ДЕМОНСТРАЦИЯ СЕРИАЛИЗАЦИИ ===\n");

    // Создаем тестовый файл
    TextFile testFile = new TextFile("TestFile.txt", "Это тестовое содержимое для демонстрации сериализации.");

    Console.WriteLine("Исходный файл:");
    Console.WriteLine(testFile);
    Console.WriteLine($"Содержимое: {testFile.Content}");

    // JSON сериализация (замена бинарной)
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