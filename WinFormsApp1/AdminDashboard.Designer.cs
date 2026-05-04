namespace WinFormsApp1
{
    partial class AdminDashboard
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
            lblClientsCount = new Label();
            lblTripsCount = new Label();
            lblReservationsCount = new Label();
            btnClients = new Button();
            btnTrips = new Button();
            btnReservations = new Button();
            btnFeedback = new Button(); 
            btnLogout = new Button();
            SuspendLayout();
            // 
            // lblClientsCount
            // 
            lblClientsCount.AutoSize = true;
            lblClientsCount.BackColor = SystemColors.ActiveCaption;
            lblClientsCount.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point);
            lblClientsCount.Location = new Point(12, 117);
            lblClientsCount.Name = "lblClientsCount";
            lblClientsCount.Size = new Size(208, 46);
            lblClientsCount.TabIndex = 0;
            lblClientsCount.Text = "Total Clients:";
            // 
            // lblTripsCount
            // 
            lblTripsCount.AutoSize = true;
            lblTripsCount.BackColor = SystemColors.ActiveCaption;
            lblTripsCount.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point);
            lblTripsCount.Location = new Point(12, 211);
            lblTripsCount.Name = "lblTripsCount";
            lblTripsCount.Size = new Size(177, 46);
            lblTripsCount.TabIndex = 1;
            lblTripsCount.Text = "Total Trips:";
            // 
            // lblReservationsCount
            // 
            lblReservationsCount.AutoSize = true;
            lblReservationsCount.BackColor = SystemColors.ActiveCaption;
            lblReservationsCount.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point);
            lblReservationsCount.Location = new Point(12, 304);
            lblReservationsCount.Name = "lblReservationsCount";
            lblReservationsCount.Size = new Size(295, 46);
            lblReservationsCount.TabIndex = 2;
            lblReservationsCount.Text = "Total Reservations:";
            // 
            // btnClients
            // 
            btnClients.Location = new Point(12, 12);
            btnClients.Name = "btnClients";
            btnClients.Size = new Size(94, 29);
            btnClients.TabIndex = 3;
            btnClients.Text = "Clients";
            btnClients.UseVisualStyleBackColor = true;
            btnClients.Click += btnClients_Click;
            // 
            // btnTrips
            // 
            btnTrips.Location = new Point(112, 12);
            btnTrips.Name = "btnTrips";
            btnTrips.Size = new Size(94, 29);
            btnTrips.TabIndex = 4;
            btnTrips.Text = "Trips";
            btnTrips.UseVisualStyleBackColor = true;
            btnTrips.Click += btnTrips_Click;
            // 
            // btnReservations
            // 
            btnReservations.Location = new Point(213, 12);
            btnReservations.Name = "btnReservations";
            btnReservations.Size = new Size(100, 29);
            btnReservations.TabIndex = 5;
            btnReservations.Text = "Reservations";
            btnReservations.UseVisualStyleBackColor = true;
            btnReservations.Click += btnReservations_Click;
            // 
            // btnFeedback
            // 
            btnFeedback.Location = new Point(320, 12);
            btnFeedback.Name = "btnFeedback";
            btnFeedback.Size = new Size(94, 29);
            btnFeedback.TabIndex = 7;
            btnFeedback.Text = "Feedback";
            btnFeedback.UseVisualStyleBackColor = true;
            btnFeedback.Click += btnFeedback_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(694, 409);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(94, 29);
            btnLogout.TabIndex = 6;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // AdminDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLogout);
            Controls.Add(btnFeedback); 
            Controls.Add(btnReservations);
            Controls.Add(btnTrips);
            Controls.Add(btnClients);
            Controls.Add(lblReservationsCount);
            Controls.Add(lblTripsCount);
            Controls.Add(lblClientsCount);
            Name = "AdminDashboard";
            Text = "AdminDashboard";
            Load += AdminDashboard_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblClientsCount;
        private Label lblTripsCount;
        private Label lblReservationsCount;
        private Button btnClients;
        private Button btnTrips;
        private Button btnReservations;
        private Button btnFeedback; 
        private Button btnLogout;
    }
}