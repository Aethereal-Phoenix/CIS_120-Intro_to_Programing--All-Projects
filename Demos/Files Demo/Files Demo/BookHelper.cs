using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Files_Demo
{
    internal class BookHelper
    {
        // Methods
        public static List<Book> ImportBooks(string file)
        {
            // Create a list of books to return later
            List<Book> books = new List<Book>();

            // Check to see if the file exists
            if (!File.Exists(file))
            {
                // Create the file
                using(StreamWriter writer = File.CreateText(file));
            }

            // Read in the data using StreamReader
            using(StreamReader reader = new StreamReader(file))
            {
                // Read each line through the end of the file
                while (!reader.EndOfStream)
                {
                    // Read a line
                    string line = reader.ReadLine();

                    // Convert each item in the line to an element in an array
                    string[] lineData = line.Split(",");

                    // Convert author string to two strings
                    string[] authorData = lineData[1].Split(" ");

                    // Create an author object
                    Author author = new Author
                    {
                        FirstName = authorData[0],
                        LastName = authorData[1]
                    };

                    // Create a book object
                    Book book = new Book
                    {
                        Title = lineData[0],
                        Author = author,
                        Genre = lineData[2],
                        Pages = int.Parse(lineData[3])
                    };

                    // Add the newly imported book to the book list
                    books.Add(book);

                    // Confirmation message in debug terminal
                    Debug.WriteLine($"Successfully imported book: {book}");
                }
            }
            // Return the list of books
            return books;
        }
        public static string SerializeBook(Book book)
        {
            return $"{book.Title},{book.Author},{book.Genre},{book.Pages}";
        }

        public static List<Book> AddBook(Book newBook, string file)
        {
            // Get the list of existing books from the file
            List<Book> books = ImportBooks(file);

            // Setup a writer to write to the file
            using(StreamWriter writer = new StreamWriter(file, true))
            {
                // Add the new book to our book list
                books.Add(newBook);

                // Write each book to our book list
                foreach (Book currentBook in books)
                {
                    writer.WriteLine(SerializeBook(currentBook));
                    Debug.WriteLine($"Successfully exported: {currentBook}");
                }
                Debug.WriteLine($"Exported {books.Count} books");
            }
            // Return the list of books
            return books;
        }
    }// Methods go above this line
}
