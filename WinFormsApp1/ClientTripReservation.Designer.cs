namespace WinFormsApp1
{
    partial class ClientTripReservation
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
            SearchBTN = new Button();
            FromCityCB = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            ToCityCB = new ComboBox();
            tripSeachDp = new DateTimePicker();
            label3 = new Label();
            label4 = new Label();
            AvailableTripsTable = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)AvailableTripsTable).BeginInit();
            SuspendLayout();
            // 
            // SearchBTN
            // 
            SearchBTN.Location = new Point(659, 114);
            SearchBTN.Name = "SearchBTN";
            SearchBTN.Size = new Size(94, 29);
            SearchBTN.TabIndex = 0;
            SearchBTN.Text = "Search";
            SearchBTN.UseVisualStyleBackColor = true;
            SearchBTN.Click += SearchBTN_Click;
            // 
            // FromCityCB
            // 
            FromCityCB.FormattingEnabled = true;
            FromCityCB.Location = new Point(116, 69);
            FromCityCB.Name = "FromCityCB";
            FromCityCB.Size = new Size(151, 28);
            FromCityCB.TabIndex = 1;
            FromCityCB.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 72);
            label1.Name = "label1";
            label1.Size = new Size(79, 20);
            label1.TabIndex = 2;
            label1.Text = "From City :";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(357, 72);
            label2.Name = "label2";
            label2.Size = new Size(61, 20);
            label2.TabIndex = 4;
            label2.Text = "To City :";
            label2.Click += label2_Click;
            // 
            // ToCityCB
            // 
            ToCityCB.FormattingEnabled = true;
            ToCityCB.Location = new Point(442, 69);
            ToCityCB.Name = "ToCityCB";
            ToCityCB.Size = new Size(151, 28);
            ToCityCB.TabIndex = 3;
            // 
            // tripSeachDp
            // 
            tripSeachDp.Location = new Point(17, 113);
            tripSeachDp.Name = "tripSeachDp";
            tripSeachDp.Size = new Size(250, 27);
            tripSeachDp.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(17, 9);
            label3.Name = "label3";
            label3.Size = new Size(129, 32);
            label3.TabIndex = 6;
            label3.Text = "Srech Trips";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(17, 186);
            label4.Name = "label4";
            label4.Size = new Size(166, 32);
            label4.TabIndex = 7;
            label4.Text = "Available Trips";
            // 
            // AvailableTripsTable
            // 
            AvailableTripsTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            AvailableTripsTable.Location = new Point(36, 239);
            AvailableTripsTable.Name = "AvailableTripsTable";
            AvailableTripsTable.RowHeadersWidth = 51;
            AvailableTripsTable.RowTemplate.Height = 29;
            AvailableTripsTable.Size = new Size(717, 188);
            AvailableTripsTable.TabIndex = 8;
            AvailableTripsTable.CellContentClick += AvailableTripsTable_CellContentClick;
            // 
            // ClientTripReservation
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(AvailableTripsTable);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(tripSeachDp);
            Controls.Add(label2);
            Controls.Add(ToCityCB);
            Controls.Add(label1);
            Controls.Add(FromCityCB);
            Controls.Add(SearchBTN);
            Name = "ClientTripReservation";
            Text = "ClientTripReservation";
            Load += ClientTripReservation_Load;
            ((System.ComponentModel.ISupportInitialize)AvailableTripsTable).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button SearchBTN;
        private ComboBox FromCityCB;
        private Label label1;
        private Label label2;
        private ComboBox ToCityCB;
        private DateTimePicker tripSeachDp;
        private Label label3;
        private Label label4;
        private DataGridView AvailableTripsTable;
    }
}