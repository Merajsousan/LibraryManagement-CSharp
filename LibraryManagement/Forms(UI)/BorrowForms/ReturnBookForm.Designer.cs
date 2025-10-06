namespace LibraryManagement.Forms_UI_.BorrowForms
{
    partial class ReturnBookForm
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
            MemberGroupBox = new GroupBox();
            MemberInfoLabel = new Label();
            BorrowBookGroupBox = new GroupBox();
            BorrowedItemInfoLabel = new Label();
            ReturnDateLabel = new Label();
            ReturnDateTimePicker = new DateTimePicker();
            CancelBtn = new Button();
            SaveBtn = new Button();
            MemberGroupBox.SuspendLayout();
            BorrowBookGroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // MemberGroupBox
            // 
            MemberGroupBox.Controls.Add(MemberInfoLabel);
            MemberGroupBox.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            MemberGroupBox.Location = new Point(12, 12);
            MemberGroupBox.Name = "MemberGroupBox";
            MemberGroupBox.Size = new Size(309, 96);
            MemberGroupBox.TabIndex = 0;
            MemberGroupBox.TabStop = false;
            MemberGroupBox.Text = "Member information";
            // 
            // MemberInfoLabel
            // 
            MemberInfoLabel.AutoSize = true;
            MemberInfoLabel.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            MemberInfoLabel.Location = new Point(6, 40);
            MemberInfoLabel.Name = "MemberInfoLabel";
            MemberInfoLabel.Size = new Size(101, 20);
            MemberInfoLabel.TabIndex = 3;
            MemberInfoLabel.Text = "MemberInfo";
            // 
            // BorrowBookGroupBox
            // 
            BorrowBookGroupBox.Controls.Add(BorrowedItemInfoLabel);
            BorrowBookGroupBox.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            BorrowBookGroupBox.Location = new Point(12, 114);
            BorrowBookGroupBox.Name = "BorrowBookGroupBox";
            BorrowBookGroupBox.Size = new Size(309, 163);
            BorrowBookGroupBox.TabIndex = 1;
            BorrowBookGroupBox.TabStop = false;
            BorrowBookGroupBox.Text = "Borrowed item information";
            // 
            // BorrowedItemInfoLabel
            // 
            BorrowedItemInfoLabel.AutoSize = true;
            BorrowedItemInfoLabel.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            BorrowedItemInfoLabel.Location = new Point(6, 57);
            BorrowedItemInfoLabel.Name = "BorrowedItemInfoLabel";
            BorrowedItemInfoLabel.Size = new Size(144, 20);
            BorrowedItemInfoLabel.TabIndex = 4;
            BorrowedItemInfoLabel.Text = "BorrowedItemInfo";
            // 
            // ReturnDateLabel
            // 
            ReturnDateLabel.AutoSize = true;
            ReturnDateLabel.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            ReturnDateLabel.Location = new Point(12, 290);
            ReturnDateLabel.Name = "ReturnDateLabel";
            ReturnDateLabel.Size = new Size(104, 20);
            ReturnDateLabel.TabIndex = 2;
            ReturnDateLabel.Text = "Return Date :";
            // 
            // ReturnDateTimePicker
            // 
            ReturnDateTimePicker.Location = new Point(12, 322);
            ReturnDateTimePicker.Name = "ReturnDateTimePicker";
            ReturnDateTimePicker.Size = new Size(309, 27);
            ReturnDateTimePicker.TabIndex = 3;
            // 
            // CancelBtn
            // 
            CancelBtn.Location = new Point(12, 362);
            CancelBtn.Name = "CancelBtn";
            CancelBtn.Size = new Size(94, 29);
            CancelBtn.TabIndex = 5;
            CancelBtn.Text = "Cancel";
            CancelBtn.UseVisualStyleBackColor = true;
            CancelBtn.Click += CancelBtn_Click;
            // 
            // SaveBtn
            // 
            SaveBtn.Location = new Point(227, 362);
            SaveBtn.Name = "SaveBtn";
            SaveBtn.Size = new Size(94, 29);
            SaveBtn.TabIndex = 1;
            SaveBtn.Text = "Save";
            SaveBtn.UseVisualStyleBackColor = true;
            SaveBtn.Click += SaveBtn_Click;
            // 
            // ReturnBookForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(333, 403);
            Controls.Add(SaveBtn);
            Controls.Add(CancelBtn);
            Controls.Add(ReturnDateTimePicker);
            Controls.Add(ReturnDateLabel);
            Controls.Add(BorrowBookGroupBox);
            Controls.Add(MemberGroupBox);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Name = "ReturnBookForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Return Book";
            Load += ReturnBookForm_Load;
            MemberGroupBox.ResumeLayout(false);
            MemberGroupBox.PerformLayout();
            BorrowBookGroupBox.ResumeLayout(false);
            BorrowBookGroupBox.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox MemberGroupBox;
        private GroupBox BorrowBookGroupBox;
        private Label ReturnDateLabel;
        private DateTimePicker ReturnDateTimePicker;
        private Label MemberInfoLabel;
        private Label BorrowedItemInfoLabel;
        private Button CancelBtn;
        private Button SaveBtn;
    }
}