using System;
using System.Collections.Generic;

namespace FileEditorProject.Models
{
    public class FileHistory
    {
        private Stack<FileMemento> _undoStack;
        private Stack<FileMemento> _redoStack;
        private const int MaxHistorySize = 100;

        public FileHistory()
        {
            _undoStack = new Stack<FileMemento>();
            _redoStack = new Stack<FileMemento>();
        }

        public void SaveState(string content)
        {
            if (_undoStack.Count >= MaxHistorySize)
            {
                var tempList = new List<FileMemento>(_undoStack);
                tempList.RemoveAt(tempList.Count - 1);
                _undoStack = new Stack<FileMemento>(tempList);
            }

            _undoStack.Push(new FileMemento(content));
            _redoStack.Clear();
        }

        public string Undo(string currentContent)
        {
            if (_undoStack.Count > 0)
            {
                _redoStack.Push(new FileMemento(currentContent));
                var memento = _undoStack.Pop();
                return memento.Content;
            }
            return currentContent;
        }

        public string Redo(string currentContent)
        {
            if (_redoStack.Count > 0)
            {
                _undoStack.Push(new FileMemento(currentContent));
                var memento = _redoStack.Pop();
                return memento.Content;
            }
            return currentContent;
        }

        public int UndoCount => _undoStack.Count;
        public int RedoCount => _redoStack.Count;

        public void Clear()
        {
            _undoStack.Clear();
            _redoStack.Clear();
        }
    }
}