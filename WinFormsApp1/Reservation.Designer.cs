using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace WinFormsApp1
{
    partial class ReservationForm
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
            dataGridView_Reservation = new DataGridView();
            panel1 = new Panel();
            nud_SeatNumber = new NumericUpDown();
            nud_TripId = new NumericUpDown();
            nud_ClientId = new NumericUpDown();
            btn_Delete = new Button();
            btn_Update = new Button();
            btn_AddReservation = new Button();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView_Reservation).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nud_SeatNumber).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nud_TripId).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nud_ClientId).BeginInit();
            SuspendLayout();
            // 
            // dataGridView_Reservation
            // 
            dataGridView_Reservation.AllowUserToAddRows = false;
            dataGridView_Reservation.AllowUserToOrderColumns = true;
            dataGridView_Reservation.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView_Reservation.Location = new Point(11, 129);
            dataGridView_Reservation.Margin = new Padding(3, 2, 3, 2);
            dataGridView_Reservation.Name = "dataGridView_Reservation";
            dataGridView_Reservation.ReadOnly = true;
            dataGridView_Reservation.RowHeadersWidth = 51;
            dataGridView_Reservation.RowTemplate.Height = 29;
            dataGridView_Reservation.ShowCellToolTips = false;
            dataGridView_Reservation.ShowEditingIcon = false;
            dataGridView_Reservation.Size = new Size(705, 189);
            dataGridView_Reservation.TabIndex = 1;
            dataGridView_Reservation.CellClick += dataGridView_Reservation_CellContentClick;
            dataGridView_Reservation.CellContentClick += dataGridView_Reservation_CellContentClick;
            dataGridView_Reservation.CellMouseClick += dataGridView_Reservation_CellMouseClick;
            // 
            // panel1
            // 
            panel1.Controls.Add(nud_SeatNumber);
            panel1.Controls.Add(nud_TripId);
            panel1.Controls.Add(nud_ClientId);
            panel1.Controls.Add(btn_Delete);
            panel1.Controls.Add(btn_Update);
            panel1.Controls.Add(btn_AddReservation);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(11, 8);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(705, 115);
            panel1.TabIndex = 2;
            // 
            // nud_SeatNumber
            // 
            nud_SeatNumber.Location = new Point(285, 38);
            nud_SeatNumber.Margin = new Padding(3, 2, 3, 2);
            nud_SeatNumber.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nud_SeatNumber.Name = "nud_SeatNumber";
            nud_SeatNumber.Size = new Size(109, 23);
            nud_SeatNumber.TabIndex = 15;
            // 
            // nud_TripId
            // 
            nud_TripId.Location = new Point(151, 38);
            nud_TripId.Margin = new Padding(3, 2, 3, 2);
            nud_TripId.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nud_TripId.Name = "nud_TripId";
            nud_TripId.Size = new Size(109, 23);
            nud_TripId.TabIndex = 14;
            // 
            // nud_ClientId
            // 
            nud_ClientId.Location = new Point(23, 38);
            nud_ClientId.Margin = new Padding(3, 2, 3, 2);
            nud_ClientId.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nud_ClientId.Name = "nud_ClientId";
            nud_ClientId.Size = new Size(109, 23);
            nud_ClientId.TabIndex = 13;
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
            // btn_AddReservation
            // 
            btn_AddReservation.Location = new Point(394, 91);
            btn_AddReservation.Margin = new Padding(3, 2, 3, 2);
            btn_AddReservation.Name = "btn_AddReservation";
            btn_AddReservation.Size = new Size(116, 22);
            btn_AddReservation.TabIndex = 10;
            btn_AddReservation.Text = "Add Reservation";
            btn_AddReservation.UseVisualStyleBackColor = true;
            btn_AddReservation.Click += btn_AddReservation_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(285, 20);
            label3.Name = "label3";
            label3.Size = new Size(76, 15);
            label3.TabIndex = 2;
            label3.Text = "Seat Number";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(151, 20);
            label2.Name = "label2";
            label2.Size = new Size(40, 15);
            label2.TabIndex = 1;
            label2.Text = "Trip ID";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 20);
            label1.Name = "label1";
            label1.Size = new Size(52, 15);
            label1.TabIndex = 0;
            label1.Text = "Client ID";
            // 
            // ReservationForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(727, 338);
            Controls.Add(panel1);
            Controls.Add(dataGridView_Reservation);
            Margin = new Padding(3, 2, 3, 2);
            Name = "ReservationForm";
            Text = "Reservation Form";
            Load += ReservationForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView_Reservation).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nud_SeatNumber).EndInit();
            ((System.ComponentModel.ISupportInitialize)nud_TripId).EndInit();
            ((System.ComponentModel.ISupportInitialize)nud_ClientId).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView_Reservation;
        private Panel panel1;
        private Label label3;
        private Label label2;
        private Label label1;
        private NumericUpDown nud_SeatNumber;
        private NumericUpDown nud_TripId;
        private NumericUpDown nud_ClientId;
        private Button btn_Delete;
        private Button btn_Update;
        private Button btn_AddReservation;
    }
}