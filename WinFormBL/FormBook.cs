using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WinFormBL.Models;

namespace WinFormBL
{
    public partial class FormBook : Form
    {
        private readonly Book book;
        string connectionString;
        public FormBook(Book book)
        {
            InitializeComponent();
            this.book = book;
            txtBoxTitle.Text = book.Title;
            txtBoxPrice.Text = book.Price.ToString();
            txtBoxYearOfPublish.Text = book.YearOfPublication.ToString();
            txtPage.Text = book.Pages.ToString();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if(comboBox1.SelectedIndex!=-1)
            {
                book.Title = txtBoxTitle.Text;
                book.Price = decimal.Parse(txtBoxPrice.Text);
                book.YearOfPublication = int.Parse(txtBoxYearOfPublish.Text);
                book.Pages = int.Parse(txtPage.Text);
                book.AuthorId= (int)comboBox1.SelectedValue;
                DialogResult = DialogResult.OK;
            }
            else {                 
                MessageBox.Show("Виберіть автора");
                return;
            }

        }

        private void FormBook_Load(object sender, EventArgs e)
        {
            connectionString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                List<Author> authors = new List<Author>();
                connection.Open();
                string query = "SELECT * FROM Authors";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Author author = new Author();

                            author.Id = reader.GetInt32(0);
                            author.Firstname = reader.GetString(1);
                            author.Surname = reader.GetString(2);
                            author.DateOfBirth = reader.GetDateTime(3);
                            authors.Add(author);

                        }
                        comboBox1.DataSource = null;
                        comboBox1.DisplayMember = "Fullname";
                        comboBox1.ValueMember = "Id";
                        comboBox1.DataSource = authors;
                    }
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
