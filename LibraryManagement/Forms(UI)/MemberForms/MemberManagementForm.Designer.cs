namespace LibraryManagement.Forms_UI_
{
    partial class MemberManagementForm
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
            MemberDataGridView = new DataGridView();
            AddMemberBtn = new Button();
            UpdateMemberBtn = new Button();
            DeleteMemberBtn = new Button();
            RenewBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)MemberDataGridView).BeginInit();
            SuspendLayout();
            // 
            // MemberDataGridView
            // 
            MemberDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            MemberDataGridView.Location = new Point(12, 12);
            MemberDataGridView.Name = "MemberDataGridView";
            MemberDataGridView.RowHeadersWidth = 51;
            MemberDataGridView.RowTemplate.Height = 29;
            MemberDataGridView.Size = new Size(795, 320);
            MemberDataGridView.TabIndex = 0;
            // 
            // AddMemberBtn
            // 
            AddMemberBtn.AutoSize = true;
            AddMemberBtn.Location = new Point(12, 348);
            AddMemberBtn.Name = "AddMemberBtn";
            AddMemberBtn.Size = new Size(164, 30);
            AddMemberBtn.TabIndex = 1;
            AddMemberBtn.Text = "Register new member";
            AddMemberBtn.UseVisualStyleBackColor = true;
            AddMemberBtn.Click += AddMemberBtn_Click;
            // 
            // UpdateMemberBtn
            // 
            UpdateMemberBtn.AutoSize = true;
            UpdateMemberBtn.Location = new Point(12, 390);
            UpdateMemberBtn.Name = "UpdateMemberBtn";
            UpdateMemberBtn.Size = new Size(210, 30);
            UpdateMemberBtn.TabIndex = 2;
            UpdateMemberBtn.Text = "Update member information";
            UpdateMemberBtn.UseVisualStyleBackColor = true;
            UpdateMemberBtn.Click += UpdateMemberBtn_Click;
            // 
            // DeleteMemberBtn
            // 
            DeleteMemberBtn.AutoSize = true;
            DeleteMemberBtn.Location = new Point(228, 390);
            DeleteMemberBtn.Name = "DeleteMemberBtn";
            DeleteMemberBtn.Size = new Size(133, 30);
            DeleteMemberBtn.TabIndex = 3;
            DeleteMemberBtn.Text = "Remove member";
            DeleteMemberBtn.UseVisualStyleBackColor = true;
            DeleteMemberBtn.Click += DeleteMemberBtn_Click;
            // 
            // RenewBtn
            // 
            RenewBtn.AutoSize = true;
            RenewBtn.Location = new Point(367, 390);
            RenewBtn.Name = "RenewBtn";
            RenewBtn.Size = new Size(150, 30);
            RenewBtn.TabIndex = 4;
            RenewBtn.Text = "Renew membership";
            RenewBtn.UseVisualStyleBackColor = true;
            RenewBtn.Click += RenewBtn_Click;
            // 
            // MemberManagementForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(819, 432);
            Controls.Add(RenewBtn);
            Controls.Add(DeleteMemberBtn);
            Controls.Add(UpdateMemberBtn);
            Controls.Add(AddMemberBtn);
            Controls.Add(MemberDataGridView);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Name = "MemberManagementForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Member Management";
            Load += MemberManagementForm_Load;
            ((System.ComponentModel.ISupportInitialize)MemberDataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView MemberDataGridView;
        private Button AddMemberBtn;
        private Button UpdateMemberBtn;
        private Button DeleteMemberBtn;
        private Button RenewBtn;
    }
}