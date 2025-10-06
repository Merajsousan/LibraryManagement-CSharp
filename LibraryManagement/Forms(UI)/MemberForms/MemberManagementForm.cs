using LibraryManagement.Data;
using LibraryManagement.Forms_UI_.MemberForms;
using LibraryManagement.Services.Interfaces;
using LibraryManagement.Services.MemberService;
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
using Microsoft.VisualBasic;
using LibraryManagement.Models;

namespace LibraryManagement.Forms_UI_
{
    public partial class MemberManagementForm : Form
    {
        private readonly IMemberService _memberService;
        private readonly FormMode _formMode;
        public MemberManagementForm(IMemberService memberService, FormMode formMode)
        {
            _formMode = formMode;
            _memberService = memberService;
            InitializeComponent();
        }

        private void MemberManagementForm_Load(object sender, EventArgs e)
        {
            LoadMembers();
        }

        private void LoadMembers()
        {
            var members = _memberService.GetAllMembers().Select(m => new
            {
                m.Id,
                m.MembershipNumber,
                FullName = m.FirstName + " " + m.LastName,
                m.NationalCode,
                m.PhoneNumber,
                m.IsActive
            }).ToList();
            MemberDataGridView.DataSource = members;
            MemberDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            MemberDataGridView.Columns["Id"].Visible = false;
        }

        private void AddMemberBtn_Click(object sender, EventArgs e)
        {
            AddOrUpdateForm addForm = new AddOrUpdateForm(_memberService, FormMode.Add);
            DialogResult result = addForm.ShowDialog();
            if (result == DialogResult.OK)
            {
                LoadMembers();
            }
        }

        private void UpdateMemberBtn_Click(object sender, EventArgs e)
        {
            if (!MemberDataGridView.CurrentRow.Selected)
            {
                MessageBox.Show("Please choose a member to update!", "Member selection error", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            else
            {
                int memberId;
                memberId = int.Parse(MemberDataGridView.CurrentRow.Cells["Id"].Value.ToString());
                var member = _memberService.GetMemberById(memberId);
                AddOrUpdateForm updateForm = new AddOrUpdateForm(_memberService, FormMode.Update, member);
                DialogResult result = updateForm.ShowDialog();
                if (result == DialogResult.OK)
                {
                    LoadMembers();
                }
            }
        }

        private void DeleteMemberBtn_Click(object sender, EventArgs e)
        {
            if (!MemberDataGridView.CurrentRow.Selected)
            {
                MessageBox.Show("Please choose a member to remove!", "Member selection error", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int memberId = int.Parse(MemberDataGridView.CurrentRow.Cells["Id"].Value.ToString());
            var member = _memberService.GetMemberById(memberId);

            DialogResult result = MessageBox.Show($"The member \'{member.FirstName + " " + member.LastName}\' will be permanently removed, do you want to proceed?", "Removing member",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _memberService.RemoveMember(memberId);
                MessageBox.Show($"The member \'{member.FirstName + " " + member.LastName}\' was successfully removed", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadMembers();
            }
        }

        private void RenewBtn_Click(object sender, EventArgs e)
        {
            if (!MemberDataGridView.CurrentRow.Selected)
            {
                MessageBox.Show("Please choose a member to renew!", "Member selection warning", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int memberId = int.Parse(MemberDataGridView.CurrentRow.Cells["Id"].Value.ToString());
            var member = _memberService.GetMemberById(memberId);

            string input = Interaction.InputBox($"Please enter the number of months to renew" +
                $" \'{member.FirstName + " " + member.LastName}\' membership:", "Renew Membership", "1");
            if (string.IsNullOrEmpty(input))
                return;


            if (!int.TryParse(input, out int numberOfMonths) || numberOfMonths <= 0)
            {
                MessageBox.Show("Your number is not valid or it is not greater than 0!", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool isRenewed = _memberService.RenewMembership(memberId, numberOfMonths);
            if (isRenewed)
            {
                MessageBox.Show($"The membership of \'{member.FirstName + " " + member.LastName}\' successfully extended until {member.ExpiryDate}!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadMembers();
            }
            else
            {
                MessageBox.Show("The Operation (renewing membership) failed!", "Error", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

        }
    }
}
