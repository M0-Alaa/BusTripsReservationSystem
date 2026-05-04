using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace WinFormsApp1
{
    partial class ClientFeedbackForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            dataGridView_ClientFeedback = new DataGridView();
            panel1 = new Panel();
            nud_Rate = new NumericUpDown();
            nud_TripId = new NumericUpDown();
            nud_ClientId = new NumericUpDown();
            nud_DriverId = new NumericUpDown();
            btn_Delete = new Button();
            btn_Update = new Button();
            btn_AddFeedback = new Button();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView_ClientFeedback).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nud_Rate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nud_TripId).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nud_ClientId).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nud_DriverId).BeginInit();
            SuspendLayout();
            // 
            // dataGridView_ClientFeedback
            // 
            dataGridView_ClientFeedback.AllowUserToAddRows = false;
            dataGridView_ClientFeedback.AllowUserToOrderColumns = true;
            dataGridView_ClientFeedback.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView_ClientFeedback.Location = new Point(11, 129);
            dataGridView_ClientFeedback.Margin = new Padding(3, 2, 3, 2);
            dataGridView_ClientFeedback.Name = "dataGridView_ClientFeedback";
            dataGridView_ClientFeedback.ReadOnly = true;
            dataGridView_ClientFeedback.RowHeadersWidth = 51;
            dataGridView_ClientFeedback.RowTemplate.Height = 29;
            dataGridView_ClientFeedback.Size = new Size(705, 189);
            dataGridView_ClientFeedback.TabIndex = 1;
            dataGridView_ClientFeedback.CellClick += dataGridView_Feedback_CellContentClick;
            dataGridView_ClientFeedback.CellContentClick += dataGridView_Feedback_CellContentClick;
            // 
            // panel1
            // 
            panel1.Controls.Add(nud_Rate);
            panel1.Controls.Add(nud_TripId);
            panel1.Controls.Add(nud_ClientId);
            panel1.Controls.Add(nud_DriverId);
            panel1.Controls.Add(btn_Delete);
            panel1.Controls.Add(btn_Update);
            panel1.Controls.Add(btn_AddFeedback);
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
            // nud_Rate
            // 
            nud_Rate.Location = new Point(416, 38);
            nud_Rate.Margin = new Padding(3, 2, 3, 2);
            nud_Rate.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            nud_Rate.Name = "nud_Rate";
            nud_Rate.Size = new Size(109, 23);
            nud_Rate.TabIndex = 16;
            // 
            // nud_TripId
            // 
            nud_TripId.Location = new Point(285, 38);
            nud_TripId.Margin = new Padding(3, 2, 3, 2);
            nud_TripId.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nud_TripId.Name = "nud_TripId";
            nud_TripId.Size = new Size(109, 23);
            nud_TripId.TabIndex = 15;
            // 
            // nud_ClientId
            // 
            nud_ClientId.Location = new Point(151, 38);
            nud_ClientId.Margin = new Padding(3, 2, 3, 2);
            nud_ClientId.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nud_ClientId.Name = "nud_ClientId";
            nud_ClientId.Size = new Size(109, 23);
            nud_ClientId.TabIndex = 14;
            // 
            // nud_DriverId
            // 
            nud_DriverId.Location = new Point(23, 38);
            nud_DriverId.Margin = new Padding(3, 2, 3, 2);
            nud_DriverId.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nud_DriverId.Name = "nud_DriverId";
            nud_DriverId.Size = new Size(109, 23);
            nud_DriverId.TabIndex = 13;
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
            // btn_AddFeedback
            // 
            btn_AddFeedback.Location = new Point(394, 91);
            btn_AddFeedback.Margin = new Padding(3, 2, 3, 2);
            btn_AddFeedback.Name = "btn_AddFeedback";
            btn_AddFeedback.Size = new Size(116, 22);
            btn_AddFeedback.TabIndex = 10;
            btn_AddFeedback.Text = "Add Feedback";
            btn_AddFeedback.UseVisualStyleBackColor = true;
            btn_AddFeedback.Click += btn_AddFeedback_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(416, 20);
            label4.Name = "label4";
            label4.Size = new Size(30, 15);
            label4.TabIndex = 3;
            label4.Text = "Rate";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(285, 20);
            label3.Name = "label3";
            label3.Size = new Size(40, 15);
            label3.TabIndex = 2;
            label3.Text = "Trip ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(151, 20);
            label2.Name = "label2";
            label2.Size = new Size(52, 15);
            label2.TabIndex = 1;
            label2.Text = "Client ID";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 20);
            label1.Name = "label1";
            label1.Size = new Size(52, 15);
            label1.TabIndex = 0;
            label1.Text = "Driver ID";
            // 
            // ClientFeedbackForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(727, 338);
            Controls.Add(panel1);
            Controls.Add(dataGridView_ClientFeedback);
            Margin = new Padding(3, 2, 3, 2);
            Name = "ClientFeedbackForm";
            Text = "Feedback Form";
            Load += ClientFeedbackForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView_ClientFeedback).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nud_Rate).EndInit();
            ((System.ComponentModel.ISupportInitialize)nud_TripId).EndInit();
            ((System.ComponentModel.ISupportInitialize)nud_ClientId).EndInit();
            ((System.ComponentModel.ISupportInitialize)nud_DriverId).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView_ClientFeedback;
        private Panel panel1;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private NumericUpDown nud_Rate;
        private NumericUpDown nud_TripId;
        private NumericUpDown nud_ClientId;
        private NumericUpDown nud_DriverId;
        private Button btn_Delete;
        private Button btn_Update;
        private Button btn_AddFeedback;
    }
}