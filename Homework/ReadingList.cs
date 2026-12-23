using System;
using System.Collections.Generic;
using System.Text;

namespace Homework
{
    // Створіть додаток "Список книг для прочитання".
    // Додаток має давати змогу додавати книжки до списку,
    // видаляти книжки зі списку,
    // перевіряти, чи є книжка у списку, тощо.
    // Використовуйте механізм властивостей,
    // перевантаження операторів, індексаторів.
    internal class ReadingList(params Book[] book)
    {
        public List<Book> Reading { get; set; } = [.. book];

        public bool Contains(Book book)
        {
            foreach (Book b in Reading)
            {
                if (b.Name == book.Name)
                {
                    return true;
                }
            }
            return false;
        }

        public static ReadingList operator +(ReadingList list, Book book)
        {
            list.Reading.Add(book);
            return list;
        }

        public static ReadingList operator -(ReadingList list, Book book)
        {
            for (int i = list.Reading.Count - 1; i >= 0; i--)
            {
                if (list.Reading[i].Name == book.Name)
                {
                    list.Reading.RemoveAt(i);
                }
            }
            return list;
        }

        public Book this[int i]  // https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/indexers/using-indexers
        {
            get
            {
                return Reading[i];
            }
            set
            {
                Reading[i] = value;
            }
        }
    }

    class Book
    {
        required public string Name { get; set; }
        public int Pages { get; set; }
    }
}
