namespace WinFormsApp1
{
    partial class AdminFeedback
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
            dataGridView_AdminFeedback = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView_AdminFeedback).BeginInit();
            SuspendLayout();
            // 
            // dataGridView_AdminFeedback
            // 
            dataGridView_AdminFeedback.AllowUserToAddRows = false;
            dataGridView_AdminFeedback.AllowUserToOrderColumns = true;
            dataGridView_AdminFeedback.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView_AdminFeedback.Location = new Point(42, 11);
            dataGridView_AdminFeedback.Margin = new Padding(3, 2, 3, 2);
            dataGridView_AdminFeedback.Name = "dataGridView_AdminFeedback";
            dataGridView_AdminFeedback.ReadOnly = true;
            dataGridView_AdminFeedback.RowHeadersWidth = 51;
            dataGridView_AdminFeedback.RowTemplate.Height = 29;
            dataGridView_AdminFeedback.Size = new Size(705, 400);
            dataGridView_AdminFeedback.TabIndex = 2;
            dataGridView_AdminFeedback.CellContentClick += dataGridView_Feedback_CellContentClick;
            // 
            // AdminFeedback
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView_AdminFeedback);
            Name = "AdminFeedback";
            Text = "FeedBack Report";
            Load += AdminFeedback_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView_AdminFeedback).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView_AdminFeedback;
    }
}