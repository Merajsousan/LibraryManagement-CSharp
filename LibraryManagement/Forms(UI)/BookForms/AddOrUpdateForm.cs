using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LibraryManagement.Models;
using LibraryManagement.Services.BookService;
using LibraryManagement.Utilities.Enums;

namespace LibraryManagement.Forms_UI_.BookForms
{
    public partial class AddOrUpdateForm : Form
    {
        private readonly IBookService _bookService;
        private readonly FormMode _formMode;
        private readonly int? _bookId;

        public AddOrUpdateForm(IBookService bookService, FormMode formMode)
        {
            _bookService = bookService;
            _formMode = formMode;
            InitializeComponent();
        }

        public AddOrUpdateForm(IBookService bookService, FormMode formMode, int bookId)
        {
            _bookService = bookService;
            _formMode = formMode;
            _bookId = bookId;
            InitializeComponent();
        }

        private void AddOrUpdateForm_Load(object sender, EventArgs e)
        {
            foreach (var item in Enum.GetValues(typeof(BookCategory)))
            {
                BookCategoryCbx.Items.Add(item);
            }
            BookCategoryCbx.DropDownStyle = ComboBoxStyle.DropDownList;

            if (_formMode == FormMode.Update && _bookId != null)
            {
                var book = _bookService.GetBookById(_bookId);
                if(book == null)
                {
                    MessageBox.Show("The book could not be found!","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                    Close();
                    return;
                }
                this.Text = $"Update book \'{book.BookTitle}\' information";

                BookTitleTxt.Text = book.BookTitle;
                PriceTxt.Text = book.Price.ToString();
                ISBNTxt.Text = book.ISBN;
                BookLocationTxt.Text = book.BookLocation;
                DescriptionTxt.Text = book.Description;
                AuthorsTxt.Text = book.Authors;
                BookCategoryCbx.SelectedItem = book.Category;
            }

        }

        private void SaveBookBtn_Click(object sender, EventArgs e)
        {
            if (_formMode == FormMode.Add && _bookId == null)
            {
                var book = new Book 
                {
                    BookTitle = BookTitleTxt.Text,
                    ISBN = ISBNTxt.Text,
                    Price = int.Parse(PriceTxt.Text),
                    Description = DescriptionTxt.Text,
                    Authors = AuthorsTxt.Text,
                    BookLocation = BookLocationTxt.Text,
                    Category = (BookCategory)BookCategoryCbx.SelectedItem
                };
                _bookService.AddBook(book);
                MessageBox.Show($"The Book \'{book.BookTitle}\' was successfully added!","Book added",MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }

            else if (_formMode == FormMode.Update && _bookId.HasValue)
            {
                var book = _bookService.GetBookById(_bookId);

                book.BookTitle = BookTitleTxt.Text;
                book.ISBN = ISBNTxt.Text;
                book.Price = int.Parse(PriceTxt.Text);
                book.Description = DescriptionTxt.Text;
                book.Authors = AuthorsTxt.Text;
                book.BookLocation = BookLocationTxt.Text;
                book.Category = (BookCategory)BookCategoryCbx.SelectedItem;

                _bookService.UpdateBook(book.BookId);
                MessageBox.Show($"The Book \'{book.BookTitle}\' was successfully updated!", "Book updated", MessageBoxButtons.OK,
                MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }

            
        }

        private void CancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
