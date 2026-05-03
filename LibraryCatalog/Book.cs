using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryCatalog.Models
{
    public class Book
    {
        private String isbn;
        private String title;
        private String author;
        private int yearPublished;
        private int numberOfCopies;

        public String ISBN { get => isbn; set => isbn = value; }
        public String Title { get => title; set => title = value; }
        public String Author { get => author; set => author = value; }
        public int Year { get => yearPublished; set { if (value < 1450 || value > DateTime.Now.Year)
                    yearPublished = 1450;
                else yearPublished = value; } }
        public int NumberOfCopies { get => numberOfCopies; set { if (value < 0)
                    numberOfCopies = 0;
                else numberOfCopies = value; } }

        public Book()
        {
            this.isbn = "000-0000000000";
            this.Title = "Untitled";
            this.Author = "Unknown";
            this.Year = 1450;
            this.NumberOfCopies = 0;
        }

        public Book(string isbn, string title, string author)
        {
            this.ISBN = isbn;
            this.Title = title;
            this.Author = author;
        }
        public Book(string isbn, string title, string author, int year, int copies) {
            ISBN = isbn;
            Title = title;
            Author = author;
            Year = year;
            NumberOfCopies = copies;
        }
        public String GetDetails() { 
        return $"ISBN: {ISBN}\r\n" + $"Title: {Title}\r\n" + $"Author: {Author}\r\n" + 
                $"Year Published: {Year}\r\n" + $"Number of Copies: {NumberOfCopies}";
        }
        public bool BorrowCopy() {
            if (NumberOfCopies > 0) {
                NumberOfCopies--;
                return true;
            }
            return false;
        }
        public bool ReturnCopy() {
            if (NumberOfCopies >= 0) {
                NumberOfCopies++;
            }
            return true;
        } 


    }
}


