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
            dataGridView_Clint.Location = new Point(13, 172);
            dataGridView_Clint.Name = "dataGridView_Clint";
            dataGridView_Clint.ReadOnly = true;
            dataGridView_Clint.RowHeadersWidth = 51;
            dataGridView_Clint.RowTemplate.Height = 29;
            dataGridView_Clint.ShowCellToolTips = false;
            dataGridView_Clint.ShowEditingIcon = false;
            dataGridView_Clint.Size = new Size(806, 252);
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
            panel1.Location = new Point(13, 11);
            panel1.Name = "panel1";
            panel1.Size = new Size(806, 153);
            panel1.TabIndex = 2;
            // 
            // nud_LoyaltyPoints
            // 
            nud_LoyaltyPoints.Location = new Point(657, 50);
            nud_LoyaltyPoints.Name = "nud_LoyaltyPoints";
            nud_LoyaltyPoints.Size = new Size(125, 27);
            nud_LoyaltyPoints.TabIndex = 13;
            // 
            // btn_Delete
            // 
            btn_Delete.Location = new Point(688, 121);
            btn_Delete.Name = "btn_Delete";
            btn_Delete.Size = new Size(94, 29);
            btn_Delete.TabIndex = 12;
            btn_Delete.Text = "Delete";
            btn_Delete.UseVisualStyleBackColor = true;
            btn_Delete.Click += btn_Delete_Click;
            // 
            // btn_Update
            // 
            btn_Update.Location = new Point(588, 121);
            btn_Update.Name = "btn_Update";
            btn_Update.Size = new Size(94, 29);
            btn_Update.TabIndex = 11;
            btn_Update.Text = "Update";
            btn_Update.UseVisualStyleBackColor = true;
            btn_Update.Click += btn_Update_Click;
            // 
            // btn_AddClint
            // 
            btn_AddClint.Location = new Point(488, 121);
            btn_AddClint.Name = "btn_AddClint";
            btn_AddClint.Size = new Size(94, 29);
            btn_AddClint.TabIndex = 10;
            btn_AddClint.Text = "Add Client";
            btn_AddClint.UseVisualStyleBackColor = true;
            btn_AddClint.Click += btn_AddClint_Click;
            // 
            // txt_phoneNumber
            // 
            txt_phoneNumber.Location = new Point(513, 50);
            txt_phoneNumber.Name = "txt_phoneNumber";
            txt_phoneNumber.Size = new Size(125, 27);
            txt_phoneNumber.TabIndex = 8;
            // 
            // txt_LastName
            // 
            txt_LastName.Location = new Point(173, 50);
            txt_LastName.Name = "txt_LastName";
            txt_LastName.Size = new Size(125, 27);
            txt_LastName.TabIndex = 7;
            // 
            // txt_Email
            // 
            txt_Email.Location = new Point(326, 50);
            txt_Email.Name = "txt_Email";
            txt_Email.Size = new Size(173, 27);
            txt_Email.TabIndex = 6;
            // 
            // txt_FirstName
            // 
            txt_FirstName.AccessibleDescription = "";
            txt_FirstName.Location = new Point(26, 50);
            txt_FirstName.Name = "txt_FirstName";
            txt_FirstName.Size = new Size(118, 27);
            txt_FirstName.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(657, 27);
            label5.Name = "label5";
            label5.Size = new Size(99, 20);
            label5.TabIndex = 4;
            label5.Text = "Loyalty Points";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(513, 27);
            label4.Name = "label4";
            label4.Size = new Size(108, 20);
            label4.TabIndex = 3;
            label4.Text = "Phone Number";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(326, 27);
            label3.Name = "label3";
            label3.Size = new Size(46, 20);
            label3.TabIndex = 2;
            label3.Text = "Email";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(173, 27);
            label2.Name = "label2";
            label2.Size = new Size(79, 20);
            label2.TabIndex = 1;
            label2.Text = "Last Name";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 27);
            label1.Name = "label1";
            label1.Size = new Size(80, 20);
            label1.TabIndex = 0;
            label1.Text = "First Name";
            // 
            // ClientForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(831, 450);
            Controls.Add(panel1);
            Controls.Add(dataGridView_Clint);
            Name = "ClientForm";
            Text = "ClientForm";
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
