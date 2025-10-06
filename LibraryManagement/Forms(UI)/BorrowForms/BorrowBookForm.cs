using LibraryManagement.Models;
using LibraryManagement.Services.BookService;
using LibraryManagement.Services.BorrowingService;
using LibraryManagement.Services.Interfaces;
using LibraryManagement.Utilities.Enums;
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

namespace LibraryManagement.Forms_UI_.BorrowForms
{
    public partial class BorrowBookForm : Form
    {
        private readonly IMemberService _memberService;
        private readonly IBookService _bookService;
        private readonly IBorrowService _borrowService;
        private readonly FormMode _formMode;
        private BindingList<Book> _availableBooks = new();
        private BindingList<Book> _selectedBooks = new();

        public BorrowBookForm(IMemberService memberService, IBookService bookService, IBorrowService borrowService,FormMode formMode)
        {
            _bookService = bookService;
            _memberService = memberService;
            _borrowService = borrowService;
            _formMode = formMode;   
            InitializeComponent();
        }

        private void BorrowBookForm_Load(object sender, EventArgs e)
        {
            DateTimePickerSetup();
            LoadActiveMembers();
            LoadAvailableBooks();
        }

        private void DateTimePickerSetup()
        {
            BorrowDatetimePicker.Format = DateTimePickerFormat.Custom;
            BorrowDatetimePicker.CustomFormat = "dd/MM/yyyy";
            BorrowDatetimePicker.Value = DateTime.Today;
            //BorrowDatetimePicker.ShowCheckBox = true;
            //BorrowDatetimePicker.Checked = false;
        }

        private void LoadActiveMembers()
        {
            var activeMembers = _memberService.GetActiveMembers();
            MemberComboBox.DataSource = activeMembers;
            MemberComboBox.DisplayMember = "MemberInfo";
            MemberComboBox.ValueMember = "Id";
            MemberComboBox.Text = "Active Members";
            MemberComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            MemberComboBox.SelectedItem = null;
        }

        private void LoadAvailableBooks()
        {
            var availableBooks = _bookService.GetAvailableBooks().ToList();

            _availableBooks = new BindingList<Book>(availableBooks);
            _selectedBooks = new BindingList<Book>();

            AvailableBooksListBox.DataSource = _availableBooks;
            AvailableBooksListBox.DisplayMember = "BookInfo";
            AvailableBooksListBox.ValueMember = "BookId";

            SelectedBooksListBox.DataSource = _selectedBooks;
            SelectedBooksListBox.DisplayMember = "BookInfo";
            SelectedBooksListBox.ValueMember = "BookId";

            AvailableBooksListBox.SelectedItem = null;
        }

        private void AddBookBtn_Click(object sender, EventArgs e)
        {
            if (AvailableBooksListBox.SelectedItem != null)
            {
                var selectedBook = (Book)AvailableBooksListBox.SelectedItem;
                _selectedBooks.Add(selectedBook);
                _availableBooks.Remove(selectedBook);
            }
        }

        private void RemoveBookBtn_Click(object sender, EventArgs e)
        {
            if (SelectedBooksListBox.SelectedItem != null)
            {
                var bookToRemove = (Book)SelectedBooksListBox.SelectedItem;
                _availableBooks.Add(bookToRemove);
                _selectedBooks.Remove(bookToRemove);
            }
        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            if (MemberComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please Select a member!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (SelectedBooksListBox.Items.Count != 0)
            {
                int memberId = (int)MemberComboBox.SelectedValue;
                var member = _memberService.GetMemberById(memberId);
                List<int> bookIds = new List<int>();

                foreach (var book in _selectedBooks)
                {
                    bookIds.Add(book.BookId);
                }

                bool isBorrowed = _borrowService.BorrowBooks(memberId, bookIds, BorrowDatetimePicker.Value, out string message,
                    out List<int> unavailableBookIds , out List<int> bookIdsToBorrow);

                if (isBorrowed)
                {
                    List<Book> unavailableBooks = new List<Book>();
                    List<Book> availableBooks = new List<Book>();
                    var availableBookIds = bookIds.Except(unavailableBookIds).ToList();
                    List<Book> booksToBorrow = new List<Book>();

                    foreach (var bookId in unavailableBookIds)
                    {
                        var book = _bookService.GetBookById(bookId);
                        unavailableBooks.Add(book);
                    }
                    foreach (var bookId in availableBookIds)
                    {
                        var book = _bookService.GetBookById(bookId);
                        availableBooks.Add(book);
                    }
                    foreach (var bookId in bookIdsToBorrow)
                    {
                        var book = _bookService.GetBookById(bookId);
                        booksToBorrow.Add(book);
                    }

                    MessageBox.Show(message + $"\nList of available books :\n" +
                        $"{string.Join(",",availableBooks.Select(b => b.BookTitle))}\n" +
                        $"List of unavailable books :\n " +
                        $"{string.Join(",",unavailableBooks.Select(b => b.BookTitle))}\n" +
                        $"The books that successfully borrowed to {member.FullName} :\n" +
                        $"{string.Join(",",booksToBorrow.Select(b => b.BookTitle))}",
                        "Borrow Transaction",MessageBoxButtons.OK,MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show(message,"Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                MessageBox.Show("No book has been selected!","Book selection",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }

        }

        private void CancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
