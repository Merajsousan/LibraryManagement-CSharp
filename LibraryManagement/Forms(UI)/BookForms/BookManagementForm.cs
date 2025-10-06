using LibraryManagement.Models;
using LibraryManagement.Services.BookService;
using LibraryManagement.Utilities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagement.Forms_UI_.BookForms
{
    public partial class BookManagementForm : Form
    {
        private readonly IBookService _bookService;
        private readonly FormMode _formMode;
        public BookManagementForm(IBookService bookService, FormMode formMode)
        {
            _bookService = bookService;
            _formMode = formMode;
            InitializeComponent();
        }

        private void BookManagementForm_Load(object sender, EventArgs e)
        {
            LoadBooks();
        }

        private void LoadBooks()
        {
            var books = _bookService.GetAllBooks().Select(b => new
            {
                b.BookId,
                b.BookTitle,
                b.ISBN,
                b.Authors,
                b.Category,
                b.IsAvailable
            }).ToList();
            BookDataGridView.DataSource = books;
            BookDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            BookDataGridView.Columns["BookId"].Visible = false;
        }

        private void AddBookBtn_Click(object sender, EventArgs e)
        {
            AddOrUpdateForm addBookForm = new AddOrUpdateForm(_bookService, FormMode.Add);
            DialogResult result = addBookForm.ShowDialog();
            if (result == DialogResult.OK)
                LoadBooks();
        }

        private void UpdateBookBtn_Click(object sender, EventArgs e)
        {
            if (!BookDataGridView.CurrentRow.Selected)
            {
                MessageBox.Show("Please choose a book to update!", "Book selection error", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            else
            {
                int bookId;
                bookId = int.Parse(BookDataGridView.CurrentRow.Cells["bookId"].Value.ToString());
                AddOrUpdateForm updateBookForm = new AddOrUpdateForm(_bookService, FormMode.Update, bookId);
                DialogResult result = updateBookForm.ShowDialog();
                if (result == DialogResult.OK)
                    LoadBooks();
            }
        }

        private void RemoveBookBtn_Click(object sender, EventArgs e)
        {
            if (!BookDataGridView.CurrentRow.Selected)
            {
                MessageBox.Show("Please choose a book to remove!", "Book selection error", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }


            int bookId;
            bookId = int.Parse(BookDataGridView.CurrentRow.Cells["bookId"].Value.ToString());
            var book = _bookService.GetBookById(bookId);

            DialogResult result = MessageBox.Show($"The book \'{book.BookTitle}\' will be permanently removed, do you want to proceed?", "Removing book",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _bookService.RemoveBook(bookId);
                MessageBox.Show($"The book \'{book.BookTitle}\' was successfully removed", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadBooks();
            }
        }
    }
}
