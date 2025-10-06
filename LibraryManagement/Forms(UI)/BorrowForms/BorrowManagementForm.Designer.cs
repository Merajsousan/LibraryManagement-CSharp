namespace LibraryManagement.Forms_UI_.BorrowForms
{
    partial class BorrowManagementForm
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
            BorrowTabControl = new TabControl();
            ActiveBorrowsPage = new TabPage();
            ExtendBorrowBtn = new Button();
            BookReturnBtn = new Button();
            BorrowBookBtn = new Button();
            ActiveBorrowsDataGridView = new DataGridView();
            BorrowsHistoryPage = new TabPage();
            ExportExcelBtn = new Button();
            BorrowHistoryDataGridView = new DataGridView();
            BorrowTabControl.SuspendLayout();
            ActiveBorrowsPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ActiveBorrowsDataGridView).BeginInit();
            BorrowsHistoryPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)BorrowHistoryDataGridView).BeginInit();
            SuspendLayout();
            // 
            // BorrowTabControl
            // 
            BorrowTabControl.Controls.Add(ActiveBorrowsPage);
            BorrowTabControl.Controls.Add(BorrowsHistoryPage);
            BorrowTabControl.Location = new Point(12, 12);
            BorrowTabControl.Name = "BorrowTabControl";
            BorrowTabControl.SelectedIndex = 0;
            BorrowTabControl.Size = new Size(776, 429);
            BorrowTabControl.TabIndex = 0;
            // 
            // ActiveBorrowsPage
            // 
            ActiveBorrowsPage.Controls.Add(ExtendBorrowBtn);
            ActiveBorrowsPage.Controls.Add(BookReturnBtn);
            ActiveBorrowsPage.Controls.Add(BorrowBookBtn);
            ActiveBorrowsPage.Controls.Add(ActiveBorrowsDataGridView);
            ActiveBorrowsPage.Location = new Point(4, 29);
            ActiveBorrowsPage.Name = "ActiveBorrowsPage";
            ActiveBorrowsPage.Padding = new Padding(3);
            ActiveBorrowsPage.Size = new Size(768, 396);
            ActiveBorrowsPage.TabIndex = 0;
            ActiveBorrowsPage.Text = "Active Borrows ";
            ActiveBorrowsPage.UseVisualStyleBackColor = true;
            // 
            // ExtendBorrowBtn
            // 
            ExtendBorrowBtn.AutoSize = true;
            ExtendBorrowBtn.Location = new Point(277, 359);
            ExtendBorrowBtn.Name = "ExtendBorrowBtn";
            ExtendBorrowBtn.Size = new Size(116, 30);
            ExtendBorrowBtn.TabIndex = 3;
            ExtendBorrowBtn.Text = "Extend borrow";
            ExtendBorrowBtn.UseVisualStyleBackColor = true;
            ExtendBorrowBtn.Click += ExtendBorrowBtn_Click;
            // 
            // BookReturnBtn
            // 
            BookReturnBtn.AutoSize = true;
            BookReturnBtn.Location = new Point(117, 359);
            BookReturnBtn.Name = "BookReturnBtn";
            BookReturnBtn.Size = new Size(154, 30);
            BookReturnBtn.TabIndex = 2;
            BookReturnBtn.Text = "Register book return";
            BookReturnBtn.UseVisualStyleBackColor = true;
            BookReturnBtn.Click += BookReturnBtn_Click;
            // 
            // BorrowBookBtn
            // 
            BorrowBookBtn.AutoSize = true;
            BorrowBookBtn.Location = new Point(6, 359);
            BorrowBookBtn.Name = "BorrowBookBtn";
            BorrowBookBtn.Size = new Size(105, 30);
            BorrowBookBtn.TabIndex = 1;
            BorrowBookBtn.Text = "Borrow book";
            BorrowBookBtn.UseVisualStyleBackColor = true;
            BorrowBookBtn.Click += BorrowBookBtn_Click;
            // 
            // ActiveBorrowsDataGridView
            // 
            ActiveBorrowsDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ActiveBorrowsDataGridView.Location = new Point(6, 6);
            ActiveBorrowsDataGridView.Name = "ActiveBorrowsDataGridView";
            ActiveBorrowsDataGridView.RowHeadersWidth = 51;
            ActiveBorrowsDataGridView.RowTemplate.Height = 29;
            ActiveBorrowsDataGridView.Size = new Size(756, 347);
            ActiveBorrowsDataGridView.TabIndex = 0;
            ActiveBorrowsDataGridView.RowPrePaint += ActiveBorrowsDataGridView_RowPrePaint;
            // 
            // BorrowsHistoryPage
            // 
            BorrowsHistoryPage.Controls.Add(ExportExcelBtn);
            BorrowsHistoryPage.Controls.Add(BorrowHistoryDataGridView);
            BorrowsHistoryPage.Location = new Point(4, 29);
            BorrowsHistoryPage.Name = "BorrowsHistoryPage";
            BorrowsHistoryPage.Padding = new Padding(3);
            BorrowsHistoryPage.Size = new Size(768, 396);
            BorrowsHistoryPage.TabIndex = 1;
            BorrowsHistoryPage.Text = "Borrows History";
            BorrowsHistoryPage.UseVisualStyleBackColor = true;
            // 
            // ExportExcelBtn
            // 
            ExportExcelBtn.AutoSize = true;
            ExportExcelBtn.Location = new Point(6, 344);
            ExportExcelBtn.Name = "ExportExcelBtn";
            ExportExcelBtn.Size = new Size(100, 30);
            ExportExcelBtn.TabIndex = 2;
            ExportExcelBtn.Text = "Export Excel";
            ExportExcelBtn.UseVisualStyleBackColor = true;
            ExportExcelBtn.Click += ExportExcelBtn_Click;
            // 
            // BorrowHistoryDataGridView
            // 
            BorrowHistoryDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            BorrowHistoryDataGridView.Location = new Point(6, 6);
            BorrowHistoryDataGridView.Name = "BorrowHistoryDataGridView";
            BorrowHistoryDataGridView.RowHeadersWidth = 51;
            BorrowHistoryDataGridView.RowTemplate.Height = 29;
            BorrowHistoryDataGridView.Size = new Size(756, 332);
            BorrowHistoryDataGridView.TabIndex = 0;
            BorrowHistoryDataGridView.RowPrePaint += BorrowHistoryDataGridView_RowPrePaint;
            // 
            // BorrowManagementForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 477);
            Controls.Add(BorrowTabControl);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Name = "BorrowManagementForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Borrow Management";
            Load += BorrowManagementForm_Load;
            BorrowTabControl.ResumeLayout(false);
            ActiveBorrowsPage.ResumeLayout(false);
            ActiveBorrowsPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ActiveBorrowsDataGridView).EndInit();
            BorrowsHistoryPage.ResumeLayout(false);
            BorrowsHistoryPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)BorrowHistoryDataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl BorrowTabControl;
        private TabPage ActiveBorrowsPage;
        private TabPage BorrowsHistoryPage;
        private DataGridView ActiveBorrowsDataGridView;
        private Button BorrowBookBtn;
        private Button BookReturnBtn;
        private DataGridView BorrowHistoryDataGridView;
        private Button ExportExcelBtn;
        private Button ExtendBorrowBtn;
    }
}