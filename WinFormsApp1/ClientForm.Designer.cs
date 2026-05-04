namespace WinFormsApp1
{
    partial class ClientForm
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
            dataGridView_Clint = new DataGridView();
            panel1 = new Panel();
            nud_LoyaltyPoints = new NumericUpDown();
            btn_Delete = new Button();
            btn_Update = new Button();
            btn_AddClint = new Button();
            txt_phoneNumber = new TextBox();
            txt_LastName = new TextBox();
            txt_Email = new TextBox();
            txt_FirstName = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView_Clint).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nud_LoyaltyPoints).BeginInit();
            SuspendLayout();
            // 
            // dataGridView_Clint
            // 
            dataGridView_Clint.AllowUserToOrderColumns = true;
            dataGridView_Clint.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView_Clint.Location = new Point(11, 129);
            dataGridView_Clint.Margin = new Padding(3, 2, 3, 2);
            dataGridView_Clint.Name = "dataGridView_Clint";
            dataGridView_Clint.ReadOnly = true;
            dataGridView_Clint.RowHeadersWidth = 51;
            dataGridView_Clint.RowTemplate.Height = 29;
            dataGridView_Clint.ShowCellToolTips = false;
            dataGridView_Clint.ShowEditingIcon = false;
            dataGridView_Clint.Size = new Size(705, 189);
            dataGridView_Clint.TabIndex = 1;
            dataGridView_Clint.CellClick += dataGridView_Clint_CellContentClick;
            dataGridView_Clint.CellContentClick += dataGridView_Clint_CellContentClick;
            dataGridView_Clint.CellMouseClick += dataGridView_Clint_CellMouseClick;
            // 
            // panel1
            // 
            panel1.Controls.Add(nud_LoyaltyPoints);
            panel1.Controls.Add(btn_Delete);
            panel1.Controls.Add(btn_Update);
            panel1.Controls.Add(btn_AddClint);
            panel1.Controls.Add(txt_phoneNumber);
            panel1.Controls.Add(txt_LastName);
            panel1.Controls.Add(txt_Email);
            panel1.Controls.Add(txt_FirstName);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(11, 8);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(705, 115);
            panel1.TabIndex = 2;
            // 
            // nud_LoyaltyPoints
            // 
            nud_LoyaltyPoints.Location = new Point(575, 38);
            nud_LoyaltyPoints.Margin = new Padding(3, 2, 3, 2);
            nud_LoyaltyPoints.Name = "nud_LoyaltyPoints";
            nud_LoyaltyPoints.Size = new Size(109, 23);
            nud_LoyaltyPoints.TabIndex = 13;
            // 
            // btn_Delete
            // 
            btn_Delete.Location = new Point(602, 91);
            btn_Delete.Margin = new Padding(3, 2, 3, 2);
            btn_Delete.Name = "btn_Delete";
            btn_Delete.Size = new Size(82, 22);
            btn_Delete.TabIndex = 12;
            btn_Delete.Text = "Delete";
            btn_Delete.UseVisualStyleBackColor = true;
            btn_Delete.Click += btn_Delete_Click;
            // 
            // btn_Update
            // 
            btn_Update.Location = new Point(514, 91);
            btn_Update.Margin = new Padding(3, 2, 3, 2);
            btn_Update.Name = "btn_Update";
            btn_Update.Size = new Size(82, 22);
            btn_Update.TabIndex = 11;
            btn_Update.Text = "Update";
            btn_Update.UseVisualStyleBackColor = true;
            btn_Update.Click += btn_Update_Click;
            // 
            // btn_AddClint
            // 
            btn_AddClint.Location = new Point(427, 91);
            btn_AddClint.Margin = new Padding(3, 2, 3, 2);
            btn_AddClint.Name = "btn_AddClint";
            btn_AddClint.Size = new Size(82, 22);
            btn_AddClint.TabIndex = 10;
            btn_AddClint.Text = "Add Client";
            btn_AddClint.UseVisualStyleBackColor = true;
            btn_AddClint.Click += btn_AddClint_Click;
            // 
            // txt_phoneNumber
            // 
            txt_phoneNumber.Location = new Point(449, 38);
            txt_phoneNumber.Margin = new Padding(3, 2, 3, 2);
            txt_phoneNumber.Name = "txt_phoneNumber";
            txt_phoneNumber.Size = new Size(110, 23);
            txt_phoneNumber.TabIndex = 8;
            // 
            // txt_LastName
            // 
            txt_LastName.Location = new Point(151, 38);
            txt_LastName.Margin = new Padding(3, 2, 3, 2);
            txt_LastName.Name = "txt_LastName";
            txt_LastName.Size = new Size(110, 23);
            txt_LastName.TabIndex = 7;
            // 
            // txt_Email
            // 
            txt_Email.Location = new Point(285, 38);
            txt_Email.Margin = new Padding(3, 2, 3, 2);
            txt_Email.Name = "txt_Email";
            txt_Email.Size = new Size(152, 23);
            txt_Email.TabIndex = 6;
            // 
            // txt_FirstName
            // 
            txt_FirstName.AccessibleDescription = "";
            txt_FirstName.Location = new Point(23, 38);
            txt_FirstName.Margin = new Padding(3, 2, 3, 2);
            txt_FirstName.Name = "txt_FirstName";
            txt_FirstName.Size = new Size(104, 23);
            txt_FirstName.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(575, 20);
            label5.Name = "label5";
            label5.Size = new Size(81, 15);
            label5.TabIndex = 4;
            label5.Text = "Loyalty Points";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(449, 20);
            label4.Name = "label4";
            label4.Size = new Size(88, 15);
            label4.TabIndex = 3;
            label4.Text = "Phone Number";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(285, 20);
            label3.Name = "label3";
            label3.Size = new Size(36, 15);
            label3.TabIndex = 2;
            label3.Text = "Email";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(151, 20);
            label2.Name = "label2";
            label2.Size = new Size(63, 15);
            label2.TabIndex = 1;
            label2.Text = "Last Name";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 20);
            label1.Name = "label1";
            label1.Size = new Size(64, 15);
            label1.TabIndex = 0;
            label1.Text = "First Name";
            // 
            // ClientForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(727, 338);
            Controls.Add(panel1);
            Controls.Add(dataGridView_Clint);
            Margin = new Padding(3, 2, 3, 2);
            Name = "ClientForm";
            Text = "Clients Management";
            Load += ClientForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView_Clint).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nud_LoyaltyPoints).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private DataGridView dataGridView_Clint;
        private Panel panel1;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txt_phoneNumber;
        private TextBox txt_LastName;
        private TextBox txt_Email;
        private TextBox txt_FirstName;
        private Button btn_Delete;
        private Button btn_Update;
        private Button btn_AddClint;
        private NumericUpDown nud_LoyaltyPoints;
    }
}
