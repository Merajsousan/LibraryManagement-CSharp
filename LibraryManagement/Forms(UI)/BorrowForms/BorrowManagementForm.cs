using LibraryManagement.Models;
using LibraryManagement.Services.BookService;
using LibraryManagement.Services.BorrowingService;
using LibraryManagement.Services.Interfaces;
using LibraryManagement.Utilities.Enums;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace LibraryManagement.Forms_UI_.BorrowForms
{
    public partial class BorrowManagementForm : Form
    {
        private readonly IBorrowService _borrowService;
        private readonly IMemberService _memberService;
        private readonly IBookService _bookService;
        private readonly FormMode _formMode;


        public BorrowManagementForm(IMemberService memberService, IBookService bookService, IBorrowService borrowService, FormMode formMode)
        {
            _memberService = memberService;
            _bookService = bookService;
            _borrowService = borrowService;
            _formMode = formMode;
            InitializeComponent();
        }

        private void BorrowManagementForm_Load(object sender, EventArgs e)
        {
            LoadActiveBorrows();
            LoadBorrowsHistory();
        }

        private void LoadActiveBorrows()
        {
            var borrowedItems = _borrowService.GetActiveBorrowedItems().Select(b => new
            {
                b.Id,
                Member = b.BorrowTransaction.Member.MemberInfo,
                b.Book.BookInfo,
                b.BorrowDate,
                b.DueDate,
                DaysLeft = b.IsOverdue ? 0 : (b.DueDate - DateTime.Now).Days,
                b.Status,
                OriginalItem = b,
            }).ToList();

            ActiveBorrowsDataGridView.DataSource = borrowedItems;
            ActiveBorrowsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ActiveBorrowsDataGridView.Columns["Id"].Visible = false;
            ActiveBorrowsDataGridView.Columns["OriginalItem"].Visible = false;

            ActiveBorrowsPage.Text = $"Active Borrows : \'{borrowedItems.Capacity}\'";
        }

        private void LoadBorrowsHistory()
        {
            var borrowsHistory = _borrowService.GetBorrowsHistory().Select(b => new
            {
                b.Id,
                Member = b.BorrowTransaction.Member.MemberInfo,
                b.Book.BookInfo,
                b.BorrowDate,
                b.ReturnDate,
                b.Status,
                OriginalItem = b
            }).ToList();

            BorrowHistoryDataGridView.DataSource = borrowsHistory;
            BorrowHistoryDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            BorrowHistoryDataGridView.Columns["Id"].Visible = false;
            BorrowHistoryDataGridView.Columns["OriginalItem"].Visible = false;

            BorrowsHistoryPage.Text = $"Borrows History : \'{borrowsHistory.Capacity}\'";
        }

        private void BorrowBookBtn_Click(object sender, EventArgs e)
        {
            BorrowBookForm borrowForm = new BorrowBookForm(_memberService, _bookService, _borrowService, FormMode.Add);
            DialogResult result = borrowForm.ShowDialog();
            if (result == DialogResult.OK)
            {
                LoadActiveBorrows();
                LoadBorrowsHistory();
            }
        }

        private void BookReturnBtn_Click(object sender, EventArgs e)
        {
            if (ActiveBorrowsDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Please select a borrow item to proceed!", "Item selection error", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            else
            {
                int borrowedItemId = int.Parse(ActiveBorrowsDataGridView.CurrentRow.Cells["Id"].Value.ToString());
                ReturnBookForm returnBookForm = new ReturnBookForm(borrowedItemId, FormMode.Update, _borrowService);
                DialogResult result = returnBookForm.ShowDialog();
                if (result == DialogResult.OK)
                {
                    LoadActiveBorrows();
                    LoadBorrowsHistory();
                }
            }
        }

        private void ActiveBorrowsDataGridView_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            dynamic rowData = ActiveBorrowsDataGridView.Rows[e.RowIndex].DataBoundItem;
            var item = rowData.OriginalItem as BorrowedItem;

            if (item != null && item.IsOverdue)
                ActiveBorrowsDataGridView.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Yellow;
            else
                ActiveBorrowsDataGridView.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightGreen;
        }

        private void BorrowHistoryDataGridView_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            dynamic rowData = BorrowHistoryDataGridView.Rows[e.RowIndex].DataBoundItem;
            var item = rowData.OriginalItem as BorrowedItem;

            if (item != null && item.Status == BorrowStatus.Returned)
                BorrowHistoryDataGridView.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.GreenYellow;
            else
                BorrowHistoryDataGridView.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Red;
        }


        private void ExportExcelBtn_Click(object sender, EventArgs e)
        {
            var excelApp = new Excel.Application();
            excelApp.Visible = true;

            Excel.Workbook workbook = excelApp.Workbooks.Add();
            Excel.Worksheet worksheet = (Excel.Worksheet)workbook.ActiveSheet;

            worksheet.Cells[1, 1] = "Member";
            worksheet.Cells[1, 2] = "BookInfo";
            worksheet.Cells[1, 3] = "BorrowDate";
            worksheet.Cells[1, 4] = "ReturnDate";
            worksheet.Cells[1, 5] = "Status";

            for (int i = 0; i < BorrowHistoryDataGridView.Rows.Count; i++)
            {
                worksheet.Cells[i + 2, 1] = BorrowHistoryDataGridView.Rows[i].Cells["Member"].Value;
                worksheet.Cells[i + 2, 2] = BorrowHistoryDataGridView.Rows[i].Cells["BookInfo"].Value;
                worksheet.Cells[i + 2, 3] = BorrowHistoryDataGridView.Rows[i].Cells["BorrowDate"].Value;
                worksheet.Cells[i + 2, 4] = BorrowHistoryDataGridView.Rows[i].Cells["ReturnDate"].Value;
                worksheet.Cells[i + 2, 5] = BorrowHistoryDataGridView.Rows[i].Cells["Status"].Value;
            }
        }

        private void ExtendBorrowBtn_Click(object sender, EventArgs e)
        {
            if (ActiveBorrowsDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Please choose a borrow item to extend!", "Borrow selection warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int borrowItemId = (int)ActiveBorrowsDataGridView.CurrentRow.Cells["Id"].Value;

            string input = Interaction.InputBox("Please enter the number of days to extend!", "Days to extend", "7");

            if (string.IsNullOrEmpty(input))
                return;


            if (!int.TryParse(input, out int daysToExtend) || daysToExtend <= 0)
            {
                MessageBox.Show("Your number is not valid or it is not greater than 0!", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool isExtended = _borrowService.ExtendBorrow(borrowItemId, daysToExtend, out string message);
            if (isExtended)
            {
                MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadActiveBorrows();
            }
            else
            {
                MessageBox.Show(message, "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
    }
}