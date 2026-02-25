using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using WinFormBL.Models;
namespace WinFormBL
{
    public partial class Form1 : Form
    {
        //підключення 1
        //string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=BookLibrary;Integrated Security=True";
        string connectionString;
        DataTable? dataTable = null;
        public Form1()
        {
            InitializeComponent();
            Text = "Book Library!";
            this.BackColor = Color.LightGreen;
            //this.Width = 1020;
            //this.Height = 650;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            tabPage2.Text = "Книги";
            connectionString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
            UploadDB("SELECT * FROM Authors", dataGridAuthor);
            UploadDB("select B.Id,B.Title,B.AuthorId, A.Firstname+' '+A.Surname as Fullname, B.Price,B.YearOfPublication, B.Pages from Books B\r\njoin Authors A on B.AuthorId = A.Id", dataGridViewBook);
            dataGridViewBook.Columns["AuthorId"].Visible = false;
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            //UploadDB("SELECT * FROM Authors", dataGridAuthor);
            UploadDB("select B.Id,B.Title,B.AuthorId, A.Firstname+' '+A.Surname as Fullname, B.Price,B.YearOfPublication, B.Pages from Books B\r\njoin Authors A on B.AuthorId = A.Id", dataGridViewBook);
            dataGridViewBook.Columns["AuthorId"].Visible = false;
        }
        private void UploadDB(string query, DataGridView dataGrid)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlDataReader reader = null;
                connection.Open();
                dataTable = new DataTable();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    reader = command.ExecuteReader();
                    int line = 0;
                    while (reader.Read())
                    {
                        if (line == 0)
                        {
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                dataTable.Columns.Add(reader.GetName(i));
                            }
                        }
                        DataRow dataRow = dataTable.NewRow();
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            dataRow[i] = reader[i];
                        }
                        dataTable.Rows.Add(dataRow);
                        line++;
                    }
                    dataGrid.DataSource = dataTable;

                }



            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab == tabPage1)
            {
                Author author = new Author();
                FormAuthor formAuthor = new FormAuthor(author);
                if (formAuthor.ShowDialog() == DialogResult.OK)
                {
                    AddAuthorToDB(author);
                    UploadDB("SELECT * FROM Authors", dataGridAuthor);
                }
            }
            else if (tabControl1.SelectedTab == tabPage2)
            {
                Book book = new Book();
                FormBook formBook = new FormBook(book);
                if (formBook.ShowDialog() == DialogResult.OK)
                {
                    AddBookToDb(book);
                    UploadDB("select B.Id,B.Title,B.AuthorId, A.Firstname+' '+A.Surname as Fullname, B.Price,B.YearOfPublication, B.Pages from Books B\r\njoin Authors A on B.AuthorId = A.Id", dataGridViewBook);
                    dataGridViewBook.Columns["AuthorId"].Visible = false;
                }
            }
        }

        private void AddBookToDb(Book book)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "INSERT INTO Books (Title, AuthorId, Price, YearOfPublication, Pages) VALUES (@Title, @AuthorId, @Price, @YearOfPublication, @Pages)";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Title", book.Title);
                    command.Parameters.AddWithValue("@AuthorId", book.AuthorId);
                    command.Parameters.AddWithValue("@Price", book.Price);
                    command.Parameters.AddWithValue("@YearOfPublication", book.YearOfPublication);
                    command.Parameters.AddWithValue("@Pages", book.Pages);
                    int count = command.ExecuteNonQuery();
                    MessageBox.Show($"Додано{count}рядків. Книга додана до бази даних!");
                }
            }
        }

        private void AddAuthorToDB(Author author)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "INSERT INTO Authors (Firstname, Surname, DateOfBirth) VALUES (@Firstname, @Surname, @DateOfBirth)";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Firstname", author.Firstname);
                    command.Parameters.AddWithValue("@Surname", author.Surname);
                    command.Parameters.AddWithValue("@DateOfBirth", author.DateOfBirth);
                    command.ExecuteNonQuery();
                    MessageBox.Show("Автор доданий до бази даних!");
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab == tabPage1)
            {

                if (dataGridAuthor.Rows.Count == 0)
                {
                    MessageBox.Show("Виберіть автора для редагування!");
                    return;
                }
                DataGridViewRow selectedRow = dataGridAuthor.SelectedRows[0];
                Author author = new Author();
                author.Id = Convert.ToInt32(selectedRow.Cells["Id"].Value);
                author.Firstname = selectedRow.Cells["Firstname"].Value.ToString();
                author.Surname = selectedRow.Cells["Surname"].Value.ToString();
                author.DateOfBirth = Convert.ToDateTime(selectedRow.Cells["DateOfBirth"].Value);
                FormAuthor formAuthor = new FormAuthor(author);
                if (formAuthor.ShowDialog() == DialogResult.OK)
                {
                    UpdateAuthorInDB(author);
                    UploadDB("SELECT * FROM Authors", dataGridAuthor);
                }
            }
            else if (tabControl1.SelectedTab == tabPage2)
            {
                if (dataGridViewBook.Rows.Count == 0)
                {
                    MessageBox.Show("Виберіть книгу для редагування!");
                    return;
                }
                DataGridViewRow selectedRow = dataGridViewBook.SelectedRows[0];
                Book book = new Book();
                book.Id = Convert.ToInt32(selectedRow.Cells["Id"].Value);
                book.Title = selectedRow.Cells["Title"].Value.ToString();
                book.AuthorId = Convert.ToInt32(selectedRow.Cells["AuthorId"].Value);
                book.Price = Convert.ToDecimal(selectedRow.Cells["Price"].Value);
                book.YearOfPublication = Convert.ToInt32(selectedRow.Cells["YearOfPublication"].Value);
                book.Pages = Convert.ToInt32(selectedRow.Cells["Pages"].Value);
                FormBook formBook = new FormBook(book);
                if (formBook.ShowDialog() == DialogResult.OK)
                {
                    UpdateBookInDB(book);
                    UploadDB("select B.Id,B.Title,B.AuthorId, A.Firstname+' '+A.Surname as Fullname, B.Price,B.YearOfPublication, B.Pages from Books B\r\njoin Authors A on B.AuthorId = A.Id", dataGridViewBook);
                    dataGridViewBook.Columns["AuthorId"].Visible = false;
                }
            }
        }

        private void UpdateBookInDB(Book book)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "UPDATE Books SET Title = @Title, AuthorId = @AuthorId, Price = @Price, YearOfPublication = @YearOfPublication, Pages = @Pages WHERE Id = @Id";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Title", book.Title);
                    command.Parameters.AddWithValue("@AuthorId", book.AuthorId);
                    command.Parameters.AddWithValue("@Price", book.Price);
                    command.Parameters.AddWithValue("@YearOfPublication", book.YearOfPublication);
                    command.Parameters.AddWithValue("@Pages", book.Pages);
                    command.Parameters.AddWithValue("@Id", book.Id);
                    int count = command.ExecuteNonQuery();
                    MessageBox.Show($"Оновлено {count} рядків.Книга оновлена у базі даних!");
                }
            }
        }

        private void UpdateAuthorInDB(Author author)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "UPDATE Authors SET Firstname = @Firstname, Surname = @Surname, DateOfBirth = @DateOfBirth WHERE Id = @Id";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Firstname", author.Firstname);
                    command.Parameters.AddWithValue("@Surname", author.Surname);
                    command.Parameters.AddWithValue("@DateOfBirth", author.DateOfBirth);
                    command.Parameters.AddWithValue("@Id", author.Id);
                    int count = command.ExecuteNonQuery();
                    MessageBox.Show($"Оновлено {count} рядків.Автор оновлений у базі даних!");
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab == tabPage1)
            {
                if (dataGridAuthor.Rows.Count == 0)
                {
                    MessageBox.Show("Виберіть автора для видалення!");
                    return;
                }
                DataGridViewRow selectedRow = dataGridAuthor.SelectedRows[0];
                int authorId = Convert.ToInt32(selectedRow.Cells["Id"].Value);
                var result = MessageBox.Show("Ви впевнені, що хочете видалити цього автора?", "Підтвердження видалення", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    DeleteAuthorFromDB(authorId);
                    UploadDB("SELECT * FROM Authors", dataGridAuthor);
                    UploadDB("select B.Id,B.Title,B.AuthorId, A.Firstname+' '+A.Surname as Fullname, B.Price,B.YearOfPublication, B.Pages from Books B\r\njoin Authors A on B.AuthorId = A.Id", dataGridViewBook);
                }
            }
            else if (tabControl1.SelectedTab == tabPage2)
            {
                if (dataGridViewBook.Rows.Count == 0)
                {
                    MessageBox.Show("Виберіть книгу для видалення!");
                    return;
                }
                DataGridViewRow selectedRow = dataGridViewBook.SelectedRows[0];
                int bookId = Convert.ToInt32(selectedRow.Cells["Id"].Value);
                var result = MessageBox.Show("Ви впевнені, що хочете видалити цю книгу?", "Підтвердження видалення", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    DeleteBookFromDB(bookId);
                    UploadDB("select B.Id,B.Title,B.AuthorId, A.Firstname+' '+A.Surname as Fullname, B.Price,B.YearOfPublication, B.Pages from Books B\r\njoin Authors A on B.AuthorId = A.Id", dataGridViewBook);
                    dataGridViewBook.Columns["AuthorId"].Visible = false;
                }
            }
        }

        private void DeleteBookFromDB(int bookId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "DELETE FROM Books WHERE Id = @Id";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", bookId);
                    int count = command.ExecuteNonQuery();
                    MessageBox.Show($"Видалено {count} рядків.Книга видалена з бази даних!");
                }
            }
        }

        private void DeleteAuthorFromDB(int authorId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "DELETE FROM Authors WHERE Id = @Id";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", authorId);
                    int count = command.ExecuteNonQuery();
                    MessageBox.Show($"Видалено {count} рядків.Автор видалений з бази даних!");
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(searchTerm))
            {
                MessageBox.Show("Введіть текст для пошуку!");
                return;
            }
            string query = $"SELECT * FROM Authors WHERE Surname LIKE @searchTerm";
            SearchAuthorToListView(query, searchTerm);

        }

        private void SearchAuthorToListView(string query, string searchTerm)
        {
            listView1.Items.Clear();
            listView1.Columns.Clear();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlDataReader reader = null;
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@searchTerm", $"%{searchTerm}%");
                    reader = command.ExecuteReader();
                    int count = 0;
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        if (reader.GetName(i) == "Id")
                        {
                            listView1.Columns.Add(reader.GetName(i), 40);
                        }
                        else
                            listView1.Columns.Add(reader.GetName(i), 100);
                    }
                    while (reader.Read())
                    {

                        ListViewItem item = new ListViewItem(reader[0].ToString());
                        for (int i = 1; i < reader.FieldCount; i++)
                        {
                            item.SubItems.Add(reader[i].ToString());
                        }
                        listView1.Items.Add(item);
                        count++;
                    }
                    if (listView1.Items.Count == 0)
                    {
                        MessageBox.Show("Нічого не знайдено!");
                    }
                }
            }
        }

        private void btnAddProc_Click(object sender, EventArgs e)
        {
            string proc = @"CREATE PROCEDURE sp_GetBooksByAuthor
 @AuthorId int,
 @BooksCount int OUTPUT
as begin
set nocount on;
select @BooksCount = count(B.Id) from Books B 
join Authors A on A.Id=B.AuthorId where AuthorId = @AuthorId;
end;";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(proc, connection))
                {
                    try
                    {
                        command.ExecuteNonQuery();
                        MessageBox.Show("Процедура успішно створена!");
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show($"Помилка при створенні процедури: {ex.Message}");
                    }
                }
            }
        }

        private void btnShowproc_Click(object sender, EventArgs e)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                //string query = "EXEC GetBooksByAuthor @AuthorId, @BooksCount OUTPUT";
                using (SqlCommand command = new SqlCommand("sp_GetBooksByAuthor", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@AuthorId", 2);//(int)comboBox1.SelectedValue.ToString());
                    SqlParameter outputParam = new SqlParameter("@BooksCount", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(outputParam);
                    try
                    {
                        command.ExecuteNonQuery();
                        int booksCount = (int)outputParam.Value;
                        MessageBox.Show($"Кількість книг автора з Id=1: {booksCount}");
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show($"Помилка при виконанні процедури: {ex.Message}");
                    }

                }
            }
        }
    }
    }
