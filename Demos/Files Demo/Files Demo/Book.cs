using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Files_Demo
{
    internal class Book
    {
        // Private properties
        private string title;
        private Author author;
        private string genre;
        private int pages;

        // Static properties
        public static string[] Genres = { "Romance", "Horror", "Fantasy", "Sci-Fi" };

        // Public properties
        public string Title
        {
            get { return title; }
            set { title = value; }
        }

        public Author Author
        {
            get { return author; }
            set { author = value; }
        }

        public string Genre
        {
            get { return genre; }
            set { genre = Genres.Contains(value) ? value : "Unlisted"; }
        }

        public int Pages
        {
            get { return pages; }
            set { pages = value > 0 ? value : 0; }
        }

        // Methods
        public override string ToString()
        {
            return $"{title} by {author}";
        }

        public string Details()
        { 
            return $"{this}- {genre} | {pages} pages";
        }

        // Constructor
    }
}
