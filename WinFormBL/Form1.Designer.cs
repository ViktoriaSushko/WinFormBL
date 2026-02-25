namespace WinFormBL
{
    partial class Form1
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
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            dataGridAuthor = new DataGridView();
            tabPage2 = new TabPage();
            dataGridViewBook = new DataGridView();
            btnLoad = new Button();
            txtSearch = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            listView1 = new ListView();
            btnAddProc = new Button();
            btnShowproc = new Button();
            comboBox1 = new ComboBox();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridAuthor).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewBook).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(24, 34);
            tabControl1.Margin = new Padding(3, 4, 3, 4);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(866, 417);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(dataGridAuthor);
            tabPage1.Location = new Point(4, 31);
            tabPage1.Margin = new Padding(3, 4, 3, 4);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3, 4, 3, 4);
            tabPage1.Size = new Size(858, 382);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Автори";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // dataGridAuthor
            // 
            dataGridAuthor.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dataGridAuthor.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridAuthor.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridAuthor.GridColor = SystemColors.HighlightText;
            dataGridAuthor.Location = new Point(9, 4);
            dataGridAuthor.Margin = new Padding(3, 4, 3, 4);
            dataGridAuthor.Name = "dataGridAuthor";
            dataGridAuthor.RowHeadersWidth = 51;
            dataGridAuthor.Size = new Size(836, 321);
            dataGridAuthor.TabIndex = 0;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(dataGridViewBook);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Margin = new Padding(3, 4, 3, 4);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3, 4, 3, 4);
            tabPage2.Size = new Size(858, 384);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "tabPage2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // dataGridViewBook
            // 
            dataGridViewBook.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dataGridViewBook.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridViewBook.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewBook.Location = new Point(6, 7);
            dataGridViewBook.Margin = new Padding(3, 4, 3, 4);
            dataGridViewBook.Name = "dataGridViewBook";
            dataGridViewBook.RowHeadersWidth = 51;
            dataGridViewBook.Size = new Size(996, 318);
            dataGridViewBook.TabIndex = 0;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(37, 458);
            btnLoad.Margin = new Padding(3, 4, 3, 4);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(103, 43);
            btnLoad.TabIndex = 1;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(252, 13);
            txtSearch.Margin = new Padding(3, 4, 3, 4);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(412, 30);
            txtSearch.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(182, 459);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 42);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(328, 458);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 43);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(452, 459);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 42);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(580, 459);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 42);
            btnSearch.TabIndex = 6;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // listView1
            // 
            listView1.FullRowSelect = true;
            listView1.Location = new Point(896, 65);
            listView1.Name = "listView1";
            listView1.Size = new Size(339, 382);
            listView1.TabIndex = 7;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // btnAddProc
            // 
            btnAddProc.Location = new Point(726, 461);
            btnAddProc.Name = "btnAddProc";
            btnAddProc.Size = new Size(94, 40);
            btnAddProc.TabIndex = 8;
            btnAddProc.Text = "add proc";
            btnAddProc.UseVisualStyleBackColor = true;
            btnAddProc.Click += btnAddProc_Click;
            // 
            // btnShowproc
            // 
            btnShowproc.Location = new Point(850, 461);
            btnShowproc.Name = "btnShowproc";
            btnShowproc.Size = new Size(94, 40);
            btnShowproc.TabIndex = 9;
            btnShowproc.Text = "show proc";
            btnShowproc.UseVisualStyleBackColor = true;
            btnShowproc.Click += btnShowproc_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(907, 13);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(280, 30);
            comboBox1.TabIndex = 10;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1247, 530);
            Controls.Add(comboBox1);
            Controls.Add(btnShowproc);
            Controls.Add(btnAddProc);
            Controls.Add(listView1);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(txtSearch);
            Controls.Add(btnLoad);
            Controls.Add(tabControl1);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.IndianRed;
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Book Library";
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridAuthor).EndInit();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewBook).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private DataGridView dataGridAuthor;
        private DataGridView dataGridViewBook;
        private Button btnLoad;
        private TextBox txtSearch;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private ListView listView1;
        private Button btnAddProc;
        private Button btnShowproc;
        private ComboBox comboBox1;
    }
}
