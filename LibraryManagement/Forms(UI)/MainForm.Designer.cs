namespace LibraryManagement
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            MemberBtn = new Button();
            BorrowBtn = new Button();
            ReservationBtn = new Button();
            BookBtn = new Button();
            SuspendLayout();
            // 
            // MemberBtn
            // 
            MemberBtn.AutoSize = true;
            MemberBtn.BackColor = Color.LightGray;
            MemberBtn.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            MemberBtn.ForeColor = SystemColors.ActiveCaptionText;
            MemberBtn.Location = new Point(150, 42);
            MemberBtn.Name = "MemberBtn";
            MemberBtn.Size = new Size(263, 63);
            MemberBtn.TabIndex = 0;
            MemberBtn.Text = "Member Management";
            MemberBtn.UseVisualStyleBackColor = false;
            MemberBtn.Click += MemberBtn_Click;
            // 
            // BorrowBtn
            // 
            BorrowBtn.AutoSize = true;
            BorrowBtn.BackColor = Color.LightGray;
            BorrowBtn.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            BorrowBtn.ForeColor = SystemColors.ActiveCaptionText;
            BorrowBtn.Location = new Point(150, 138);
            BorrowBtn.Name = "BorrowBtn";
            BorrowBtn.Size = new Size(263, 63);
            BorrowBtn.TabIndex = 1;
            BorrowBtn.Text = "Borrow Management";
            BorrowBtn.UseVisualStyleBackColor = false;
            BorrowBtn.Click += BorrowBtn_Click;
            // 
            // ReservationBtn
            // 
            ReservationBtn.AutoSize = true;
            ReservationBtn.BackColor = Color.LightGray;
            ReservationBtn.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            ReservationBtn.ForeColor = SystemColors.ActiveCaptionText;
            ReservationBtn.Location = new Point(150, 339);
            ReservationBtn.Name = "ReservationBtn";
            ReservationBtn.Size = new Size(263, 63);
            ReservationBtn.TabIndex = 2;
            ReservationBtn.Text = "Desk Reservation";
            ReservationBtn.UseVisualStyleBackColor = false;
            ReservationBtn.Click += ReservationBtn_Click;
            // 
            // BookBtn
            // 
            BookBtn.AutoSize = true;
            BookBtn.BackColor = Color.LightGray;
            BookBtn.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            BookBtn.ForeColor = SystemColors.ActiveCaptionText;
            BookBtn.Location = new Point(150, 240);
            BookBtn.Name = "BookBtn";
            BookBtn.Size = new Size(263, 63);
            BookBtn.TabIndex = 3;
            BookBtn.Text = "Book Management";
            BookBtn.UseVisualStyleBackColor = false;
            BookBtn.Click += BookBtn_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(558, 474);
            Controls.Add(BookBtn);
            Controls.Add(ReservationBtn);
            Controls.Add(BorrowBtn);
            Controls.Add(MemberBtn);
            ForeColor = SystemColors.ActiveCaptionText;
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library Management";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button MemberBtn;
        private Button BorrowBtn;
        private Button ReservationBtn;
        private Button BookBtn;
    }
}