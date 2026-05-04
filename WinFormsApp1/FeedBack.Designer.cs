using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace WinFormsApp1
{
    partial class FeedbackForm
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
            dataGridView_Feedback = new DataGridView();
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
            ((System.ComponentModel.ISupportInitialize)dataGridView_Feedback).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nud_Rate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nud_TripId).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nud_ClientId).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nud_DriverId).BeginInit();
            SuspendLayout();
            // 
            // dataGridView_Feedback
            // 
            dataGridView_Feedback.AllowUserToAddRows = false; // Added this safety feature here!
            dataGridView_Feedback.AllowUserToOrderColumns = true;
            dataGridView_Feedback.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView_Feedback.Location = new Point(13, 172);
            dataGridView_Feedback.Name = "dataGridView_Feedback";
            dataGridView_Feedback.ReadOnly = true;
            dataGridView_Feedback.RowHeadersWidth = 51;
            dataGridView_Feedback.RowTemplate.Height = 29;
            dataGridView_Feedback.Size = new Size(806, 252);
            dataGridView_Feedback.TabIndex = 1;
            dataGridView_Feedback.CellClick += dataGridView_Feedback_CellContentClick;
            dataGridView_Feedback.CellContentClick += dataGridView_Feedback_CellContentClick;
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
            panel1.Location = new Point(13, 11);
            panel1.Name = "panel1";
            panel1.Size = new Size(806, 153);
            panel1.TabIndex = 2;
            // 
            // nud_Rate
            // 
            nud_Rate.Location = new Point(476, 50);
            nud_Rate.Maximum = new decimal(new int[] { 5, 0, 0, 0 }); // Max rate of 5
            nud_Rate.Name = "nud_Rate";
            nud_Rate.Size = new Size(125, 27);
            nud_Rate.TabIndex = 16;
            // 
            // nud_TripId
            // 
            nud_TripId.Location = new Point(326, 50);
            nud_TripId.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nud_TripId.Name = "nud_TripId";
            nud_TripId.Size = new Size(125, 27);
            nud_TripId.TabIndex = 15;
            // 
            // nud_ClientId
            // 
            nud_ClientId.Location = new Point(173, 50);
            nud_ClientId.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nud_ClientId.Name = "nud_ClientId";
            nud_ClientId.Size = new Size(125, 27);
            nud_ClientId.TabIndex = 14;
            // 
            // nud_DriverId
            // 
            nud_DriverId.Location = new Point(26, 50);
            nud_DriverId.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nud_DriverId.Name = "nud_DriverId";
            nud_DriverId.Size = new Size(125, 27);
            nud_DriverId.TabIndex = 13;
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
            // btn_AddFeedback
            // 
            btn_AddFeedback.Location = new Point(450, 121);
            btn_AddFeedback.Name = "btn_AddFeedback";
            btn_AddFeedback.Size = new Size(132, 29);
            btn_AddFeedback.TabIndex = 10;
            btn_AddFeedback.Text = "Add Feedback";
            btn_AddFeedback.UseVisualStyleBackColor = true;
            btn_AddFeedback.Click += btn_AddFeedback_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(476, 27);
            label4.Name = "label4";
            label4.Size = new Size(39, 20);
            label4.TabIndex = 3;
            label4.Text = "Rate";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(326, 27);
            label3.Name = "label3";
            label3.Size = new Size(54, 20);
            label3.TabIndex = 2;
            label3.Text = "Trip ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(173, 27);
            label2.Name = "label2";
            label2.Size = new Size(66, 20);
            label2.TabIndex = 1;
            label2.Text = "Client ID";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 27);
            label1.Name = "label1";
            label1.Size = new Size(68, 20);
            label1.TabIndex = 0;
            label1.Text = "Driver ID";
            // 
            // FeedbackForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(831, 450);
            Controls.Add(panel1);
            Controls.Add(dataGridView_Feedback);
            Name = "FeedbackForm";
            Text = "Feedback Form";
            Load += FeedbackForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView_Feedback).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nud_Rate).EndInit();
            ((System.ComponentModel.ISupportInitialize)nud_TripId).EndInit();
            ((System.ComponentModel.ISupportInitialize)nud_ClientId).EndInit();
            ((System.ComponentModel.ISupportInitialize)nud_DriverId).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView_Feedback;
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