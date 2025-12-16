namespace Files_Demo
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            // List of books to manage book objects
            List<Book> books = new List<Book>();

            // Starting value of "" for our file (default value)
            string file = "";

            // Start program
            while (true)
            {
                // Display menu and have user choose an operation
                string operation = Menu();
                if (operation == "4")
                {
                    // End the program
                    break;
                }
                else if (operation == "1")
                {
                    // Send user back to menu if file is null
                    if (file == "")
                    {
                        continue; // Restart the loop
                    }

                    // Add a new book to the file
                    books = BookHelper.AddBook(NewBook(), file);
                }
                else if (operation == "2")
                {
                    if (SelectBook(books) == -1)
                    {
                        continue;
                    }
                    else
                    {
                        // Students must solve this part
                    }
                }
                else if (operation == "3")
                {
                    file = ChooseFile();
                }
            }
        }
        public static string Menu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Welcome to Book. Please choose an option:");
                Console.WriteLine("1- Add Book\n2- View/Edit Books\n3- Select File\n4- Exit");

                string[] validOptions = { "1", "2", "3", "4" };

                string choice = Console.ReadLine();

                if (validOptions.Contains(choice))
                {
                    return choice;
                }
            }
        }
        public static Book NewBook()
        {
            Console.Clear();

            Console.WriteLine("Please enter the title:");
            string title = Console.ReadLine();

            Console.WriteLine("Please enter the author's first name:");
            string authorF = Console.ReadLine();

            Console.WriteLine("Please enter the author's last name:");
            string authorL = Console.ReadLine();

            Author author = new Author
            {
                FirstName = authorF,
                LastName = authorL
            };

            string genre = "";
            while (true)
            {
                Console.WriteLine("Please select from the list of genres:");

                for (int i = 0; i < Book.Genres.Length; i++)
                {
                    Console.WriteLine($" {i + 1}- {Book.Genres[i]}");
                }

                string genreChoice = Console.ReadLine();

                if (int.TryParse(genreChoice, out int genreIndex))
                {
                    genre = Book.Genres[genreIndex - 1];
                    break;
                }
            }

            int pages = 0;
            while (true)
            {
                Console.WriteLine("Please enter the number of pages:");

                if (int.TryParse(Console.ReadLine(), out pages))
                {
                    break;
                }
            }

            Book book = new Book
            {
                Title = title,
                Author = author,
                Genre = genre,
                Pages = pages
            };

            return book;
        }
        public static string ChooseFile()
        {
            Console.WriteLine("Please paste the file path you would like to use:");
            return Console.ReadLine();
        }

        public static int SelectBook(List<Book> books)
        {
            while (true)
            {
                Console.WriteLine("Please choose a book to edit, or x to return to the menu:");
                for (int i = 0; i < books.Count; i++)
                {
                    Console.WriteLine($" {i + 1}- {books[i].Details()}");
                }

                string selection = Console.ReadLine();

                if (selection.ToLower() == "x")
                {
                    return -1;
                }

                if (int.TryParse(selection, out int bookIndex))
                {
                    if (bookIndex < books.Count)
                    {
                        return bookIndex - 1;
                    }
                }
            }
        }
    }
}
