namespace WinFormBL
{
    partial class FormBook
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
            btnOK = new Button();
            btnCancel = new Button();
            txtBoxTitle = new TextBox();
            txtBoxPrice = new TextBox();
            txtBoxYearOfPublish = new TextBox();
            txtPage = new TextBox();
            comboBox1 = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // btnOK
            // 
            btnOK.Location = new Point(51, 391);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(94, 29);
            btnOK.TabIndex = 0;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(237, 391);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 29);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // txtBoxTitle
            // 
            txtBoxTitle.Location = new Point(37, 52);
            txtBoxTitle.Name = "txtBoxTitle";
            txtBoxTitle.Size = new Size(154, 27);
            txtBoxTitle.TabIndex = 2;
            // 
            // txtBoxPrice
            // 
            txtBoxPrice.Location = new Point(37, 115);
            txtBoxPrice.Name = "txtBoxPrice";
            txtBoxPrice.Size = new Size(151, 27);
            txtBoxPrice.TabIndex = 3;
            // 
            // txtBoxYearOfPublish
            // 
            txtBoxYearOfPublish.Location = new Point(38, 181);
            txtBoxYearOfPublish.Name = "txtBoxYearOfPublish";
            txtBoxYearOfPublish.Size = new Size(150, 27);
            txtBoxYearOfPublish.TabIndex = 4;
            // 
            // txtPage
            // 
            txtPage.Location = new Point(38, 250);
            txtPage.Name = "txtPage";
            txtPage.Size = new Size(150, 27);
            txtPage.TabIndex = 5;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(37, 305);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 28);
            comboBox1.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(41, 29);
            label1.Name = "label1";
            label1.Size = new Size(38, 20);
            label1.TabIndex = 7;
            label1.Text = "Title";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(41, 92);
            label2.Name = "label2";
            label2.Size = new Size(41, 20);
            label2.TabIndex = 8;
            label2.Text = "Price";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(38, 158);
            label3.Name = "label3";
            label3.Size = new Size(107, 20);
            label3.TabIndex = 9;
            label3.Text = "Year of publish";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(39, 227);
            label4.Name = "label4";
            label4.Size = new Size(47, 20);
            label4.TabIndex = 10;
            label4.Text = "Pages";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(38, 282);
            label5.Name = "label5";
            label5.Size = new Size(60, 20);
            label5.TabIndex = 11;
            label5.Text = "Authors";
            // 
            // FormBook
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(402, 450);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(comboBox1);
            Controls.Add(txtPage);
            Controls.Add(txtBoxYearOfPublish);
            Controls.Add(txtBoxPrice);
            Controls.Add(txtBoxTitle);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Name = "FormBook";
            Text = "FormBook";
            Load += FormBook_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnOK;
        private Button btnCancel;
        private TextBox txtBoxTitle;
        private TextBox txtBoxPrice;
        private TextBox txtBoxYearOfPublish;
        private TextBox txtPage;
        private ComboBox comboBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}