using LibraryManagement.Models;
using LibraryManagement.Services.BookService;
using LibraryManagement.Services.BorrowingService;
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

namespace LibraryManagement.Forms_UI_.BorrowForms
{
    public partial class ReturnBookForm : Form
    {
        private readonly int _borrowedItemId;
        private readonly FormMode _formMode;
        private readonly IBorrowService _borrowService;
        private BorrowedItem _item;

        public ReturnBookForm(int borrowedItemId, FormMode formMode, IBorrowService borrowService)
        {
            _borrowedItemId = borrowedItemId;
            _formMode = formMode;
            _borrowService = borrowService;
            InitializeComponent();
        }

        private void ReturnBookForm_Load(object sender, EventArgs e)
        {
            DateTimePickerSetup();
            LoadBorrowItem();
        }

        private void DateTimePickerSetup()
        {
            ReturnDateTimePicker.Format = DateTimePickerFormat.Custom;
            ReturnDateTimePicker.CustomFormat = "dd/MM/yyyy";
            ReturnDateTimePicker.Value = DateTime.Today;
            //BorrowDatetimePicker.ShowCheckBox = true;
            //BorrowDatetimePicker.Checked = false;
        }

        private void LoadBorrowItem()
        {
            _item = _borrowService.GetBorrowedItemById(_borrowedItemId);
            if (_item != null)
            {
                MemberInfoLabel.Text = $"{_item.BorrowTransaction.Member.FullName}\n" +
                $"{_item.BorrowTransaction.Member.MembershipNumber}";
                BorrowedItemInfoLabel.Text = $"{_item.Book.BookInfo}";
            }
            else
            {
                MessageBox.Show("Borrowed item could not be found!","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                Close();
            }

        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            if (_item.BorrowDate > ReturnDateTimePicker.Value || ReturnDateTimePicker.Value > DateTime.Now)
            {
                MessageBox.Show("Return date cannot be registered before borrow date or in the future!","Datetime logic error!",MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            bool isSuccess = _borrowService.ReturnBook(_borrowedItemId, ReturnDateTimePicker.Value, out string message);
            if (isSuccess)
            {
                MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
            }
            else
                MessageBox.Show(message, "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);

            this.Close();
        }

        private void CancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
