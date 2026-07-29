using System;

namespace FileEditorProject.Models
{
    public class FileMemento
    {
        public string Content { get; }
        public DateTime Timestamp { get; }

        public FileMemento(string content)
        {
            Content = content;
            Timestamp = DateTime.Now;
        }
    }
}