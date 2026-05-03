using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LibraryCatalog.Models;

namespace LibraryCatalog
{
    public partial class Form1 : Form
    {
        private List<Book> books;
        private BindingSource bookSource;
        public Form1()
        {
            InitializeComponent();

            books = new List<Book>();
            books.Add(new Book());

            bookSource = new BindingSource();
            bookSource.DataSource = books;
            dgvBooks.DataSource = bookSource;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string isbn = txtISBN.Text.Trim();
            string title = txtTitle.Text.Trim();
            string author = txtAuthor.Text.Trim();
            string year = txtYear.Text.Trim();
            string copies = txtCopies.Text.Trim();

            if (string.IsNullOrEmpty(isbn) ||
                string.IsNullOrEmpty(title) ||
                string.IsNullOrEmpty(author))

            {
                MessageBox.Show("ISBN, Title, and Author are required fields.");
                return;
            }
            Book newBook;

            if (string.IsNullOrEmpty(year) && string.IsNullOrEmpty(copies))
            {
                newBook = new Book(isbn, title, author);
            }
            else if (int.TryParse(year, out int parsedYear) && int.TryParse(copies, out int parsedCopies))
            {
                newBook = new Book(isbn, title, author, parsedYear, parsedCopies);
            }
            else
            {
                MessageBox.Show("Year and Number of Copies must be a valid numbers.");
                return;
            }
            books.Add(newBook);
            bookSource.ResetBindings(false);
        }

        private void dgvBooks_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow?.DataBoundItem is Book selectedBook)
            {
                txtDetails.Text = selectedBook.GetDetails();
            }
        }

        private void btnBorow_Click(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow?.DataBoundItem is Book selectedBook)
            {
                if (!selectedBook.BorrowCopy())
                {
                    MessageBox.Show("No copies available to borrow.");
                }
                txtDetails.Text = selectedBook.GetDetails();
                bookSource.ResetBindings(false);
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow?.DataBoundItem is Book selectedBook)
            {
                selectedBook.ReturnCopy();
                txtDetails.Text = selectedBook.GetDetails();
                bookSource.ResetBindings(false);
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow?.DataBoundItem is Book selectedBook)
            {
                books.Remove(selectedBook);
                bookSource.ResetBindings(false);
                txtDetails.Clear();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtISBN.Clear();
            txtTitle.Clear();
            txtAuthor.Clear();
            txtYear.Clear();
            txtCopies.Clear();
            txtISBN.Focus();
        }

        private void dgvBooks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
