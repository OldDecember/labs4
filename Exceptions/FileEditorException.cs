using System;

namespace FileEditorProject.Exceptions
{
    public class FileEditorException : Exception
    {
        public FileEditorException() : base() { }
        public FileEditorException(string message) : base(message) { }
        public FileEditorException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}