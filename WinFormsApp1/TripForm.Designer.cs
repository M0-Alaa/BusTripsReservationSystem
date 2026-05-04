namespace WinFormsApp1
{
    partial class TripForm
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
            dgvTrips = new DataGridView();
            cmbDriver = new ComboBox();
            cmbBus = new ComboBox();
            cmbRoute = new ComboBox();
            cmbStatus = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            txtBaseFare = new TextBox();
            dtpDate = new DateTimePicker();
            dtpArrival = new DateTimePicker();
            dtpDeparture = new DateTimePicker();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            lblMessage = new Label();
            btnUpdateTrip = new Button();
            btnClose = new Button();
            btnClear = new Button();
            btnAddTrip = new Button();
            btnDeleteTrip = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTrips).BeginInit();
            SuspendLayout();
            // 
            // dgvTrips
            // 
            dgvTrips.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTrips.Location = new Point(101, 205);
            dgvTrips.Name = "dgvTrips";
            dgvTrips.RowTemplate.Height = 25;
            dgvTrips.Size = new Size(849, 150);
            dgvTrips.TabIndex = 0;
            // 
            // cmbDriver
            // 
            cmbDriver.FormattingEnabled = true;
            cmbDriver.Location = new Point(225, 108);
            cmbDriver.Name = "cmbDriver";
            cmbDriver.Size = new Size(121, 23);
            cmbDriver.TabIndex = 1;
            // 
            // cmbBus
            // 
            cmbBus.FormattingEnabled = true;
            cmbBus.Location = new Point(66, 108);
            cmbBus.Name = "cmbBus";
            cmbBus.Size = new Size(121, 23);
            cmbBus.TabIndex = 2;
            // 
            // cmbRoute
            // 
            cmbRoute.FormattingEnabled = true;
            cmbRoute.Location = new Point(384, 108);
            cmbRoute.Name = "cmbRoute";
            cmbRoute.Size = new Size(121, 23);
            cmbRoute.TabIndex = 3;
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(66, 48);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(121, 23);
            cmbStatus.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(66, 30);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 5;
            label1.Text = "Status";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(225, 30);
            label2.Name = "label2";
            label2.Size = new Size(56, 15);
            label2.TabIndex = 6;
            label2.Text = "Base Fare";
            // 
            // txtBaseFare
            // 
            txtBaseFare.Location = new Point(225, 48);
            txtBaseFare.Name = "txtBaseFare";
            txtBaseFare.Size = new Size(121, 23);
            txtBaseFare.TabIndex = 7;
            // 
            // dtpDate
            // 
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(384, 48);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(121, 23);
            dtpDate.TabIndex = 8;
            // 
            // dtpArrival
            // 
            dtpArrival.Format = DateTimePickerFormat.Time;
            dtpArrival.Location = new Point(542, 108);
            dtpArrival.Name = "dtpArrival";
            dtpArrival.ShowUpDown = true;
            dtpArrival.Size = new Size(121, 23);
            dtpArrival.TabIndex = 9;
            // 
            // dtpDeparture
            // 
            dtpDeparture.Format = DateTimePickerFormat.Time;
            dtpDeparture.Location = new Point(542, 48);
            dtpDeparture.Name = "dtpDeparture";
            dtpDeparture.ShowUpDown = true;
            dtpDeparture.Size = new Size(121, 23);
            dtpDeparture.TabIndex = 10;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(384, 30);
            label3.Name = "label3";
            label3.Size = new Size(31, 15);
            label3.TabIndex = 11;
            label3.Text = "Date";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(542, 30);
            label4.Name = "label4";
            label4.Size = new Size(59, 15);
            label4.TabIndex = 12;
            label4.Text = "Departure";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(542, 90);
            label5.Name = "label5";
            label5.Size = new Size(41, 15);
            label5.TabIndex = 13;
            label5.Text = "Arrival";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(66, 90);
            label6.Name = "label6";
            label6.Size = new Size(37, 15);
            label6.TabIndex = 14;
            label6.Text = "BusID";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(225, 90);
            label7.Name = "label7";
            label7.Size = new Size(49, 15);
            label7.TabIndex = 15;
            label7.Text = "DriverID";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(384, 90);
            label8.Name = "label8";
            label8.Size = new Size(49, 15);
            label8.TabIndex = 16;
            label8.Text = "RouteID";
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.Location = new Point(384, 169);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(20, 15);
            lblMessage.TabIndex = 17;
            lblMessage.Text = "LB";
            // 
            // btnUpdateTrip
            // 
            btnUpdateTrip.Location = new Point(946, 50);
            btnUpdateTrip.Name = "btnUpdateTrip";
            btnUpdateTrip.Size = new Size(75, 23);
            btnUpdateTrip.TabIndex = 18;
            btnUpdateTrip.Text = "Update";
            btnUpdateTrip.UseVisualStyleBackColor = true;
            btnUpdateTrip.Click += btnUpdateTrip_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(946, 415);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(75, 23);
            btnClose.TabIndex = 19;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(946, 108);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 23);
            btnClear.TabIndex = 20;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnAddTrip
            // 
            btnAddTrip.Location = new Point(828, 50);
            btnAddTrip.Name = "btnAddTrip";
            btnAddTrip.Size = new Size(75, 23);
            btnAddTrip.TabIndex = 21;
            btnAddTrip.Text = "Add";
            btnAddTrip.UseVisualStyleBackColor = true;
            btnAddTrip.Click += btnAddTrip_Click;
            // 
            // btnDeleteTrip
            // 
            btnDeleteTrip.Location = new Point(828, 110);
            btnDeleteTrip.Name = "btnDeleteTrip";
            btnDeleteTrip.Size = new Size(75, 23);
            btnDeleteTrip.TabIndex = 22;
            btnDeleteTrip.Text = "Delete";
            btnDeleteTrip.UseVisualStyleBackColor = true;
            btnDeleteTrip.Click += btnDeleteTrip_Click;
            // 
            // TripForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1047, 450);
            Controls.Add(btnDeleteTrip);
            Controls.Add(btnAddTrip);
            Controls.Add(btnClear);
            Controls.Add(btnClose);
            Controls.Add(btnUpdateTrip);
            Controls.Add(lblMessage);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(dtpDeparture);
            Controls.Add(dtpArrival);
            Controls.Add(dtpDate);
            Controls.Add(txtBaseFare);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cmbStatus);
            Controls.Add(cmbRoute);
            Controls.Add(cmbBus);
            Controls.Add(cmbDriver);
            Controls.Add(dgvTrips);
            Name = "TripForm";
            Text = "Trips Managment";
            ((System.ComponentModel.ISupportInitialize)dgvTrips).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvTrips;
        private ComboBox cmbDriver;
        private ComboBox cmbBus;
        private ComboBox cmbRoute;
        private ComboBox cmbStatus;
        private Label label1;
        private Label label2;
        private TextBox txtBaseFare;
        private DateTimePicker dtpDate;
        private DateTimePicker dtpArrival;
        private DateTimePicker dtpDeparture;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label lblMessage;
        private Button btnUpdateTrip;
        private Button btnClose;
        private Button btnClear;
        private Button btnAddTrip;
        private Button btnDeleteTrip;
    }
}