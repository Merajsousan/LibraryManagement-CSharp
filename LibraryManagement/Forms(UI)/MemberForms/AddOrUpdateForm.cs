using LibraryManagement.Models;
using LibraryManagement.Services.Interfaces;
using LibraryManagement.Utilities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace LibraryManagement.Forms_UI_.MemberForms
{
    public partial class AddOrUpdateForm : Form
    {
        private readonly IMemberService _memberService;
        private readonly FormMode _formMode;
        private Member? Member { get; set; }


        public AddOrUpdateForm(IMemberService memberService, FormMode formMode)
        {
            _memberService = memberService;
            _formMode = formMode;
            InitializeComponent();

        }

        public AddOrUpdateForm(IMemberService memberService, FormMode formMode, Member member)
        {
            _memberService = memberService;
            _formMode = formMode;
            Member = member;
            InitializeComponent();
            this.Text = $"Update \'{Member.FirstName} {Member.LastName}\' information";
        }

        private void AddOrUpdateForm_Load(object sender, EventArgs e)
        {
            DateTimePicker.Format = DateTimePickerFormat.Custom;
            DateTimePicker.CustomFormat = "dd/MM/yyyy";
            DateTimePicker.Value = DateTime.Today;
            DateTimePicker.ShowCheckBox = true;
            DateTimePicker.Checked = false;

            if (_formMode == FormMode.Update && Member != null)
            {
                FirstNameTbx.Text = Member.FirstName;
                LastNameTbx.Text = Member.LastName;
                NationalCodeTbx.Text = Member.NationalCode;
                PhoneNumberTbx.Text = Member.PhoneNumber;
                EmailTbx.Text = Member.Email;
                AddressTbx.Text = Member.Address;
                DateTimePicker.Value = Member.BirthDate;
                if (Member.Gender == Gender.Male)
                {
                    MaleRadioButton.Checked = true;
                }
                else
                {
                    FemaleRadioButton.Checked = true;
                }
            }
        }

        private void CancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SaveMemberBtn_Click(object sender, EventArgs e)
        {
            if (_formMode == FormMode.Add && Member == null)
            {
                Member = new Member
                {
                    MembershipNumber = _memberService.GenerateMembershipNumber(),
                    FirstName = FirstNameTbx.Text,
                    LastName = LastNameTbx.Text,
                    NationalCode = NationalCodeTbx.Text,
                    PhoneNumber = PhoneNumberTbx.Text,
                    Email = EmailTbx.Text,
                    Address = AddressTbx.Text,
                    Gender = GetSelectedGender(),
                    BirthDate = DateTimePicker.Value,
                    MembershipDate = DateTime.Now,
                    ExpiryDate = DateTime.Now.AddMonths(1)
                };
                _memberService.AddMember(Member);
                MessageBox.Show($"\'{Member.FirstName} {Member.LastName}\' was successfully registered!", "New member added", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            else if (_formMode == FormMode.Update && Member != null)
            {
                Member.FirstName = FirstNameTbx.Text;
                Member.LastName = LastNameTbx.Text;
                Member.NationalCode = NationalCodeTbx.Text;
                Member.PhoneNumber = PhoneNumberTbx.Text;
                Member.Email = EmailTbx.Text;
                Member.Address = AddressTbx.Text;
                Member.Gender = GetSelectedGender();
                Member.BirthDate = DateTimePicker.Value;

                _memberService.UpdateMember(Member);
                MessageBox.Show($"\'{Member.FirstName} {Member.LastName}\' information was successfully updated!", "Member updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        #region Methods
        private Gender GetSelectedGender()
        {
            MaleRadioButton.Tag = Gender.Male;
            FemaleRadioButton.Tag = Gender.Female;

            if (MaleRadioButton.Checked)
                return (Gender)MaleRadioButton.Tag;
            else
                return (Gender)FemaleRadioButton.Tag;
        }
        #endregion
    }
}
