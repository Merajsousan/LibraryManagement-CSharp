namespace LibraryManagement.Forms_UI_.BorrowForms
{
    partial class BorrowBookForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ChooseMemberGBox = new GroupBox();
            BorrowDateLabel = new Label();
            BorrowDatetimePicker = new DateTimePicker();
            MemberComboBox = new ComboBox();
            ChooseMemberLabel = new Label();
            ChooseBooksGBox = new GroupBox();
            RemoveBookBtn = new Button();
            AddBookBtn = new Button();
            RemoveBookLabel = new Label();
            ChooseBookLabel = new Label();
            SelectedBooksListBox = new ListBox();
            AvailableBooksListBox = new ListBox();
            CancelBtn = new Button();
            SaveBtn = new Button();
            ChooseMemberGBox.SuspendLayout();
            ChooseBooksGBox.SuspendLayout();
            SuspendLayout();
            // 
            // ChooseMemberGBox
            // 
            ChooseMemberGBox.Controls.Add(BorrowDateLabel);
            ChooseMemberGBox.Controls.Add(BorrowDatetimePicker);
            ChooseMemberGBox.Controls.Add(MemberComboBox);
            ChooseMemberGBox.Controls.Add(ChooseMemberLabel);
            ChooseMemberGBox.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            ChooseMemberGBox.Location = new Point(12, 12);
            ChooseMemberGBox.Name = "ChooseMemberGBox";
            ChooseMemberGBox.Size = new Size(434, 155);
            ChooseMemberGBox.TabIndex = 2;
            ChooseMemberGBox.TabStop = false;
            ChooseMemberGBox.Text = " Member";
            // 
            // BorrowDateLabel
            // 
            BorrowDateLabel.AutoSize = true;
            BorrowDateLabel.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            BorrowDateLabel.Location = new Point(9, 116);
            BorrowDateLabel.Name = "BorrowDateLabel";
            BorrowDateLabel.Size = new Size(110, 20);
            BorrowDateLabel.TabIndex = 7;
            BorrowDateLabel.Text = "Borrow Date :";
            // 
            // BorrowDatetimePicker
            // 
            BorrowDatetimePicker.Location = new Point(178, 116);
            BorrowDatetimePicker.Name = "BorrowDatetimePicker";
            BorrowDatetimePicker.Size = new Size(250, 27);
            BorrowDatetimePicker.TabIndex = 6;
            // 
            // MemberComboBox
            // 
            MemberComboBox.FormattingEnabled = true;
            MemberComboBox.Location = new Point(9, 75);
            MemberComboBox.Name = "MemberComboBox";
            MemberComboBox.Size = new Size(419, 28);
            MemberComboBox.TabIndex = 2;
            MemberComboBox.Text = "Active Members";
            // 
            // ChooseMemberLabel
            // 
            ChooseMemberLabel.AutoSize = true;
            ChooseMemberLabel.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            ChooseMemberLabel.Location = new Point(6, 41);
            ChooseMemberLabel.Name = "ChooseMemberLabel";
            ChooseMemberLabel.Size = new Size(153, 20);
            ChooseMemberLabel.TabIndex = 1;
            ChooseMemberLabel.Text = "Choose a member :";
            // 
            // ChooseBooksGBox
            // 
            ChooseBooksGBox.Controls.Add(RemoveBookBtn);
            ChooseBooksGBox.Controls.Add(AddBookBtn);
            ChooseBooksGBox.Controls.Add(RemoveBookLabel);
            ChooseBooksGBox.Controls.Add(ChooseBookLabel);
            ChooseBooksGBox.Controls.Add(SelectedBooksListBox);
            ChooseBooksGBox.Controls.Add(AvailableBooksListBox);
            ChooseBooksGBox.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            ChooseBooksGBox.Location = new Point(12, 173);
            ChooseBooksGBox.Name = "ChooseBooksGBox";
            ChooseBooksGBox.Size = new Size(434, 228);
            ChooseBooksGBox.TabIndex = 3;
            ChooseBooksGBox.TabStop = false;
            ChooseBooksGBox.Text = "Books";
            // 
            // RemoveBookBtn
            // 
            RemoveBookBtn.AutoSize = true;
            RemoveBookBtn.Location = new Point(270, 183);
            RemoveBookBtn.Name = "RemoveBookBtn";
            RemoveBookBtn.Size = new Size(94, 30);
            RemoveBookBtn.TabIndex = 7;
            RemoveBookBtn.Text = "Remove";
            RemoveBookBtn.UseVisualStyleBackColor = true;
            RemoveBookBtn.Click += RemoveBookBtn_Click;
            // 
            // AddBookBtn
            // 
            AddBookBtn.AutoSize = true;
            AddBookBtn.Location = new Point(56, 183);
            AddBookBtn.Name = "AddBookBtn";
            AddBookBtn.Size = new Size(94, 30);
            AddBookBtn.TabIndex = 6;
            AddBookBtn.Text = "Add";
            AddBookBtn.UseVisualStyleBackColor = true;
            AddBookBtn.Click += AddBookBtn_Click;
            // 
            // RemoveBookLabel
            // 
            RemoveBookLabel.AutoSize = true;
            RemoveBookLabel.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            RemoveBookLabel.Location = new Point(217, 40);
            RemoveBookLabel.Name = "RemoveBookLabel";
            RemoveBookLabel.Size = new Size(211, 20);
            RemoveBookLabel.TabIndex = 5;
            RemoveBookLabel.Text = "Choose a book to remove :";
            // 
            // ChooseBookLabel
            // 
            ChooseBookLabel.AutoSize = true;
            ChooseBookLabel.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            ChooseBookLabel.Location = new Point(9, 40);
            ChooseBookLabel.Name = "ChooseBookLabel";
            ChooseBookLabel.Size = new Size(183, 20);
            ChooseBookLabel.TabIndex = 4;
            ChooseBookLabel.Text = "Choose a book to add :";
            // 
            // SelectedBooksListBox
            // 
            SelectedBooksListBox.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            SelectedBooksListBox.FormattingEnabled = true;
            SelectedBooksListBox.ItemHeight = 20;
            SelectedBooksListBox.Location = new Point(217, 73);
            SelectedBooksListBox.Name = "SelectedBooksListBox";
            SelectedBooksListBox.Size = new Size(183, 104);
            SelectedBooksListBox.TabIndex = 3;
            // 
            // AvailableBooksListBox
            // 
            AvailableBooksListBox.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            AvailableBooksListBox.FormattingEnabled = true;
            AvailableBooksListBox.ItemHeight = 20;
            AvailableBooksListBox.Location = new Point(9, 73);
            AvailableBooksListBox.Name = "AvailableBooksListBox";
            AvailableBooksListBox.Size = new Size(183, 104);
            AvailableBooksListBox.TabIndex = 2;
            // 
            // CancelBtn
            // 
            CancelBtn.AutoSize = true;
            CancelBtn.Location = new Point(12, 417);
            CancelBtn.Name = "CancelBtn";
            CancelBtn.Size = new Size(94, 30);
            CancelBtn.TabIndex = 4;
            CancelBtn.Text = "Cancel";
            CancelBtn.UseVisualStyleBackColor = true;
            CancelBtn.Click += CancelBtn_Click;
            // 
            // SaveBtn
            // 
            SaveBtn.AutoSize = true;
            SaveBtn.Location = new Point(352, 417);
            SaveBtn.Name = "SaveBtn";
            SaveBtn.Size = new Size(94, 30);
            SaveBtn.TabIndex = 5;
            SaveBtn.Text = "Save";
            SaveBtn.UseVisualStyleBackColor = true;
            SaveBtn.Click += SaveBtn_Click;
            // 
            // BorrowBookForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(458, 459);
            Controls.Add(SaveBtn);
            Controls.Add(CancelBtn);
            Controls.Add(ChooseBooksGBox);
            Controls.Add(ChooseMemberGBox);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Name = "BorrowBookForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Borrow Book";
            Load += BorrowBookForm_Load;
            ChooseMemberGBox.ResumeLayout(false);
            ChooseMemberGBox.PerformLayout();
            ChooseBooksGBox.ResumeLayout(false);
            ChooseBooksGBox.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private GroupBox ChooseMemberGBox;
        private Label ChooseMemberLabel;
        private GroupBox ChooseBooksGBox;
        private ListBox SelectedBooksListBox;
        private ListBox AvailableBooksListBox;
        private Label RemoveBookLabel;
        private Label ChooseBookLabel;
        private Button AddBookBtn;
        private Button RemoveBookBtn;
        private Button CancelBtn;
        private Button SaveBtn;
        private ComboBox MemberComboBox;
        private Label BorrowDateLabel;
        private DateTimePicker BorrowDatetimePicker;
    }
}