using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WinFormBL.Models;

namespace WinFormBL
{
    public partial class FormAuthor : Form
    {
        private readonly Author author;
        public FormAuthor(Author author)
        {
            InitializeComponent();
            this.author = author;
            txtBoxFirstname.Text = author.Firstname;
            txtBoxSurname.Text = author.Surname;
            if(author.DateOfBirth>DateTimePicker.MinimumDateTime&& author.DateOfBirth<DateTimePicker.MaximumDateTime)
            {
                dateTPDateOfBIrth.Value = author.DateOfBirth;
            }
            else
            {
                dateTPDateOfBIrth.Value = DateTime.Now;

            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            author.Firstname = txtBoxFirstname.Text;
            author.Surname = txtBoxSurname.Text;
            author.DateOfBirth = dateTPDateOfBIrth.Value;
            DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
