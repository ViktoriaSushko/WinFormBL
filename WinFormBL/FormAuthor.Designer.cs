namespace WinFormBL
{
    partial class FormAuthor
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
            btnOk = new Button();
            btnCancel = new Button();
            txtBoxFirstname = new TextBox();
            txtBoxSurname = new TextBox();
            dateTPDateOfBIrth = new DateTimePicker();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // btnOk
            // 
            btnOk.Location = new Point(48, 391);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(94, 29);
            btnOk.TabIndex = 0;
            btnOk.Text = "OK";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(252, 391);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 29);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // txtBoxFirstname
            // 
            txtBoxFirstname.Location = new Point(45, 64);
            txtBoxFirstname.Name = "txtBoxFirstname";
            txtBoxFirstname.Size = new Size(254, 27);
            txtBoxFirstname.TabIndex = 2;
            // 
            // txtBoxSurname
            // 
            txtBoxSurname.Location = new Point(45, 144);
            txtBoxSurname.Name = "txtBoxSurname";
            txtBoxSurname.Size = new Size(254, 27);
            txtBoxSurname.TabIndex = 3;
            // 
            // dateTPDateOfBIrth
            // 
            dateTPDateOfBIrth.Location = new Point(45, 228);
            dateTPDateOfBIrth.Name = "dateTPDateOfBIrth";
            dateTPDateOfBIrth.Size = new Size(250, 27);
            dateTPDateOfBIrth.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(45, 28);
            label1.Name = "label1";
            label1.Size = new Size(73, 20);
            label1.TabIndex = 5;
            label1.Text = "Firstname";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(48, 114);
            label2.Name = "label2";
            label2.Size = new Size(67, 20);
            label2.TabIndex = 6;
            label2.Text = "Surname";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(48, 194);
            label3.Name = "label3";
            label3.Size = new Size(118, 20);
            label3.TabIndex = 7;
            label3.Text = "Date of Birthday";
            // 
            // FormAuthor
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(370, 450);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dateTPDateOfBIrth);
            Controls.Add(txtBoxSurname);
            Controls.Add(txtBoxFirstname);
            Controls.Add(btnCancel);
            Controls.Add(btnOk);
            Name = "FormAuthor";
            Text = "FormAuthor";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnOk;
        private Button btnCancel;
        private TextBox txtBoxFirstname;
        private TextBox txtBoxSurname;
        private DateTimePicker dateTPDateOfBIrth;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}