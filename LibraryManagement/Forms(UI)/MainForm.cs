using LibraryManagement.Data;
using LibraryManagement.Forms_UI_;
using LibraryManagement.Forms_UI_.BookForms;
using LibraryManagement.Forms_UI_.BorrowForms;
using LibraryManagement.Services.BookService;
using LibraryManagement.Services.BorrowingService;
using LibraryManagement.Services.MemberService;
using LibraryManagement.Utilities.Enums;

namespace LibraryManagement
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void MemberBtn_Click(object sender, EventArgs e)
        {
            LibraryDbContext context = new LibraryDbContext();
            MemberService memberService = new MemberService(context);
            MemberManagementForm memberForm = new MemberManagementForm(memberService, FormMode.View);
            memberForm.ShowDialog();
        }


        private void BookBtn_Click(object sender, EventArgs e)
        {
            LibraryDbContext context = new LibraryDbContext();
            BookService bookService = new BookService(context);
            BookManagementForm bookForm = new BookManagementForm(bookService, FormMode.View);
            bookForm.ShowDialog();

        }

        private void BorrowBtn_Click(object sender, EventArgs e)
        {
            LibraryDbContext context =new LibraryDbContext();
            MemberService memberService = new MemberService(context);
            BookService bookService = new BookService(context);
            BorrowService borrowService = new BorrowService(context);
            BorrowManagementForm borrowManagementForm = new BorrowManagementForm(memberService , bookService , borrowService, FormMode.View);
            borrowManagementForm.ShowDialog();
        }

        private void ReservationBtn_Click(object sender, EventArgs e)
        {

        }

    }
}