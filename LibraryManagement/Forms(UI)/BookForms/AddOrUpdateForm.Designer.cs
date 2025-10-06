namespace LibraryManagement.Forms_UI_.BookForms
{
    partial class AddOrUpdateForm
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
            BookInfoGB = new GroupBox();
            BookCategoryCbx = new ComboBox();
            BookLocationLabel = new Label();
            BookLocationTxt = new TextBox();
            AuthorsTxt = new TextBox();
            AuthorsLabel = new Label();
            CategoryLabel = new Label();
            PriceTxt = new TextBox();
            DescriptionTxt = new TextBox();
            DescriptionLabel = new Label();
            PriceLabel = new Label();
            ISBNLabel = new Label();
            ISBNTxt = new TextBox();
            BookTitleTxt = new TextBox();
            BookTitleLabel = new Label();
            SaveBookBtn = new Button();
            CancelBtn = new Button();
            BookInfoGB.SuspendLayout();
            SuspendLayout();
            // 
            // BookInfoGB
            // 
            BookInfoGB.Controls.Add(BookCategoryCbx);
            BookInfoGB.Controls.Add(BookLocationLabel);
            BookInfoGB.Controls.Add(BookLocationTxt);
            BookInfoGB.Controls.Add(AuthorsTxt);
            BookInfoGB.Controls.Add(AuthorsLabel);
            BookInfoGB.Controls.Add(CategoryLabel);
            BookInfoGB.Controls.Add(PriceTxt);
            BookInfoGB.Controls.Add(DescriptionTxt);
            BookInfoGB.Controls.Add(DescriptionLabel);
            BookInfoGB.Controls.Add(PriceLabel);
            BookInfoGB.Controls.Add(ISBNLabel);
            BookInfoGB.Controls.Add(ISBNTxt);
            BookInfoGB.Controls.Add(BookTitleTxt);
            BookInfoGB.Controls.Add(BookTitleLabel);
            BookInfoGB.Font = new Font("Century Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            BookInfoGB.Location = new Point(12, 12);
            BookInfoGB.Name = "BookInfoGB";
            BookInfoGB.Size = new Size(582, 349);
            BookInfoGB.TabIndex = 13;
            BookInfoGB.TabStop = false;
            BookInfoGB.Text = "Book information";
            // 
            // BookCategoryCbx
            // 
            BookCategoryCbx.Font = new Font("Yu Gothic UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            BookCategoryCbx.FormattingEnabled = true;
            BookCategoryCbx.Location = new Point(399, 52);
            BookCategoryCbx.Name = "BookCategoryCbx";
            BookCategoryCbx.Size = new Size(162, 28);
            BookCategoryCbx.TabIndex = 26;
            BookCategoryCbx.Text = "Choose a category";
            // 
            // BookLocationLabel
            // 
            BookLocationLabel.AutoSize = true;
            BookLocationLabel.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            BookLocationLabel.Location = new Point(6, 198);
            BookLocationLabel.Name = "BookLocationLabel";
            BookLocationLabel.Size = new Size(122, 20);
            BookLocationLabel.TabIndex = 25;
            BookLocationLabel.Text = "Book Location :";
            // 
            // BookLocationTxt
            // 
            BookLocationTxt.Location = new Point(134, 198);
            BookLocationTxt.Name = "BookLocationTxt";
            BookLocationTxt.Size = new Size(162, 26);
            BookLocationTxt.TabIndex = 24;
            // 
            // AuthorsTxt
            // 
            AuthorsTxt.Location = new Point(399, 100);
            AuthorsTxt.Name = "AuthorsTxt";
            AuthorsTxt.Size = new Size(162, 26);
            AuthorsTxt.TabIndex = 23;
            // 
            // AuthorsLabel
            // 
            AuthorsLabel.AutoSize = true;
            AuthorsLabel.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            AuthorsLabel.Location = new Point(306, 100);
            AuthorsLabel.Name = "AuthorsLabel";
            AuthorsLabel.Size = new Size(66, 20);
            AuthorsLabel.TabIndex = 22;
            AuthorsLabel.Text = "Author :";
            // 
            // CategoryLabel
            // 
            CategoryLabel.AutoSize = true;
            CategoryLabel.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            CategoryLabel.Location = new Point(306, 52);
            CategoryLabel.Name = "CategoryLabel";
            CategoryLabel.Size = new Size(87, 20);
            CategoryLabel.TabIndex = 21;
            CategoryLabel.Text = "Category :";
            // 
            // PriceTxt
            // 
            PriceTxt.Location = new Point(96, 149);
            PriceTxt.Name = "PriceTxt";
            PriceTxt.Size = new Size(166, 26);
            PriceTxt.TabIndex = 20;
            // 
            // DescriptionTxt
            // 
            DescriptionTxt.Location = new Point(134, 254);
            DescriptionTxt.Multiline = true;
            DescriptionTxt.Name = "DescriptionTxt";
            DescriptionTxt.Size = new Size(166, 80);
            DescriptionTxt.TabIndex = 19;
            // 
            // DescriptionLabel
            // 
            DescriptionLabel.AutoSize = true;
            DescriptionLabel.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            DescriptionLabel.Location = new Point(6, 256);
            DescriptionLabel.Name = "DescriptionLabel";
            DescriptionLabel.Size = new Size(99, 20);
            DescriptionLabel.TabIndex = 18;
            DescriptionLabel.Text = "Description :";
            // 
            // PriceLabel
            // 
            PriceLabel.AutoSize = true;
            PriceLabel.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            PriceLabel.Location = new Point(6, 149);
            PriceLabel.Name = "PriceLabel";
            PriceLabel.Size = new Size(54, 20);
            PriceLabel.TabIndex = 17;
            PriceLabel.Text = "Price :";
            // 
            // ISBNLabel
            // 
            ISBNLabel.AutoSize = true;
            ISBNLabel.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            ISBNLabel.Location = new Point(6, 100);
            ISBNLabel.Name = "ISBNLabel";
            ISBNLabel.Size = new Size(49, 20);
            ISBNLabel.TabIndex = 16;
            ISBNLabel.Text = "ISBN :";
            // 
            // ISBNTxt
            // 
            ISBNTxt.Location = new Point(96, 100);
            ISBNTxt.Name = "ISBNTxt";
            ISBNTxt.Size = new Size(162, 26);
            ISBNTxt.TabIndex = 15;
            // 
            // BookTitleTxt
            // 
            BookTitleTxt.Location = new Point(96, 52);
            BookTitleTxt.Name = "BookTitleTxt";
            BookTitleTxt.Size = new Size(162, 26);
            BookTitleTxt.TabIndex = 14;
            // 
            // BookTitleLabel
            // 
            BookTitleLabel.AutoSize = true;
            BookTitleLabel.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            BookTitleLabel.Location = new Point(6, 52);
            BookTitleLabel.Name = "BookTitleLabel";
            BookTitleLabel.Size = new Size(84, 20);
            BookTitleLabel.TabIndex = 13;
            BookTitleLabel.Text = "Book Title :";
            // 
            // SaveBookBtn
            // 
            SaveBookBtn.AutoSize = true;
            SaveBookBtn.Location = new Point(500, 374);
            SaveBookBtn.Name = "SaveBookBtn";
            SaveBookBtn.Size = new Size(94, 30);
            SaveBookBtn.TabIndex = 14;
            SaveBookBtn.Text = "Save";
            SaveBookBtn.UseVisualStyleBackColor = true;
            SaveBookBtn.Click += SaveBookBtn_Click;
            // 
            // CancelBtn
            // 
            CancelBtn.AutoSize = true;
            CancelBtn.Location = new Point(12, 374);
            CancelBtn.Name = "CancelBtn";
            CancelBtn.Size = new Size(94, 30);
            CancelBtn.TabIndex = 15;
            CancelBtn.Text = "Cancel";
            CancelBtn.UseVisualStyleBackColor = true;
            CancelBtn.Click += CancelBtn_Click;
            // 
            // AddOrUpdateForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(606, 415);
            Controls.Add(CancelBtn);
            Controls.Add(SaveBookBtn);
            Controls.Add(BookInfoGB);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Name = "AddOrUpdateForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add new book";
            Load += AddOrUpdateForm_Load;
            BookInfoGB.ResumeLayout(false);
            BookInfoGB.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private GroupBox BookInfoGB;
        private Label BookLocationLabel;
        private TextBox BookLocationTxt;
        private TextBox AuthorsTxt;
        private Label AuthorsLabel;
        private Label CategoryLabel;
        private TextBox PriceTxt;
        private TextBox DescriptionTxt;
        private Label DescriptionLabel;
        private Label PriceLabel;
        private Label ISBNLabel;
        private TextBox ISBNTxt;
        private TextBox BookTitleTxt;
        private Label BookTitleLabel;
        private ComboBox BookCategoryCbx;
        private Button SaveBookBtn;
        private Button CancelBtn;
    }
}