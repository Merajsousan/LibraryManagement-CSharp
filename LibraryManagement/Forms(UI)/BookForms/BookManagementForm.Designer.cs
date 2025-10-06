namespace LibraryManagement.Forms_UI_.BookForms
{
    partial class BookManagementForm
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
            BookDataGridView = new DataGridView();
            AddBookBtn = new Button();
            UpdateBookBtn = new Button();
            RemoveBookBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)BookDataGridView).BeginInit();
            SuspendLayout();
            // 
            // BookDataGridView
            // 
            BookDataGridView.BackgroundColor = Color.FromArgb(0, 192, 192);
            BookDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            BookDataGridView.Location = new Point(12, 12);
            BookDataGridView.Name = "BookDataGridView";
            BookDataGridView.RowHeadersWidth = 51;
            BookDataGridView.RowTemplate.Height = 29;
            BookDataGridView.Size = new Size(799, 346);
            BookDataGridView.TabIndex = 0;
            // 
            // AddBookBtn
            // 
            AddBookBtn.AutoSize = true;
            AddBookBtn.BackColor = SystemColors.ControlLight;
            AddBookBtn.ForeColor = SystemColors.ControlText;
            AddBookBtn.Location = new Point(12, 373);
            AddBookBtn.Name = "AddBookBtn";
            AddBookBtn.Size = new Size(116, 30);
            AddBookBtn.TabIndex = 1;
            AddBookBtn.Text = "Add new book";
            AddBookBtn.UseVisualStyleBackColor = false;
            AddBookBtn.Click += AddBookBtn_Click;
            // 
            // UpdateBookBtn
            // 
            UpdateBookBtn.AutoSize = true;
            UpdateBookBtn.BackColor = SystemColors.ControlLight;
            UpdateBookBtn.ForeColor = SystemColors.ControlText;
            UpdateBookBtn.Location = new Point(12, 409);
            UpdateBookBtn.Name = "UpdateBookBtn";
            UpdateBookBtn.Size = new Size(188, 30);
            UpdateBookBtn.TabIndex = 2;
            UpdateBookBtn.Text = "Update book information";
            UpdateBookBtn.UseVisualStyleBackColor = false;
            UpdateBookBtn.Click += UpdateBookBtn_Click;
            // 
            // RemoveBookBtn
            // 
            RemoveBookBtn.AutoSize = true;
            RemoveBookBtn.BackColor = SystemColors.ControlLight;
            RemoveBookBtn.ForeColor = SystemColors.ControlText;
            RemoveBookBtn.Location = new Point(206, 409);
            RemoveBookBtn.Name = "RemoveBookBtn";
            RemoveBookBtn.Size = new Size(116, 30);
            RemoveBookBtn.TabIndex = 3;
            RemoveBookBtn.Text = "Remove book";
            RemoveBookBtn.UseVisualStyleBackColor = false;
            RemoveBookBtn.Click += RemoveBookBtn_Click;
            // 
            // BookManagementForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(823, 450);
            Controls.Add(RemoveBookBtn);
            Controls.Add(UpdateBookBtn);
            Controls.Add(AddBookBtn);
            Controls.Add(BookDataGridView);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Name = "BookManagementForm";
            Text = "Book Management";
            Load += BookManagementForm_Load;
            ((System.ComponentModel.ISupportInitialize)BookDataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView BookDataGridView;
        private Button AddBookBtn;
        private Button UpdateBookBtn;
        private Button RemoveBookBtn;
    }
}