namespace WinFormsApp1
{
    partial class ProfileForm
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
            labFname = new Label();
            labLastName = new Label();
            labEmail = new Label();
            labPhoneNumber = new Label();
            labMyProfile = new Label();
            labPersonalInformation = new Label();
            textFname = new TextBox();
            textLname = new TextBox();
            textEmail = new TextBox();
            textPhoneNumber = new TextBox();
            labLoyaltyStatus = new Label();
            textPoints = new TextBox();
            labPts = new Label();
            butBook = new Button();
            butMyReservations = new Button();
            button1 = new Button();
            SuspendLayout();
            // 
            // labFname
            // 
            labFname.AutoSize = true;
            labFname.Location = new Point(219, 93);
            labFname.Name = "labFname";
            labFname.Size = new Size(64, 15);
            labFname.TabIndex = 0;
            labFname.Text = "First Name";
            // 
            // labLastName
            // 
            labLastName.AutoSize = true;
            labLastName.Location = new Point(366, 93);
            labLastName.Name = "labLastName";
            labLastName.Size = new Size(63, 15);
            labLastName.TabIndex = 1;
            labLastName.Text = "Last Name";
            // 
            // labEmail
            // 
            labEmail.AutoSize = true;
            labEmail.Location = new Point(219, 174);
            labEmail.Name = "labEmail";
            labEmail.Size = new Size(81, 15);
            labEmail.TabIndex = 2;
            labEmail.Text = "Email Address";
            labEmail.Click += label3_Click;
            // 
            // labPhoneNumber
            // 
            labPhoneNumber.AutoSize = true;
            labPhoneNumber.Location = new Point(366, 174);
            labPhoneNumber.Name = "labPhoneNumber";
            labPhoneNumber.Size = new Size(91, 15);
            labPhoneNumber.TabIndex = 3;
            labPhoneNumber.Text = "Phone Number ";
            labPhoneNumber.Click += label4_Click;
            // 
            // labMyProfile
            // 
            labMyProfile.AutoSize = true;
            labMyProfile.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
            labMyProfile.Location = new Point(219, 9);
            labMyProfile.Name = "labMyProfile";
            labMyProfile.Size = new Size(151, 37);
            labMyProfile.TabIndex = 4;
            labMyProfile.Text = "My Profile";
            // 
            // labPersonalInformation
            // 
            labPersonalInformation.AutoSize = true;
            labPersonalInformation.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            labPersonalInformation.Location = new Point(219, 57);
            labPersonalInformation.Name = "labPersonalInformation";
            labPersonalInformation.Size = new Size(176, 21);
            labPersonalInformation.TabIndex = 5;
            labPersonalInformation.Text = "Personal Information ";
            labPersonalInformation.Click += label6_Click;
            // 
            // textFname
            // 
            textFname.Location = new Point(219, 124);
            textFname.Name = "textFname";
            textFname.Size = new Size(100, 23);
            textFname.TabIndex = 6;
            // 
            // textLname
            // 
            textLname.Location = new Point(366, 124);
            textLname.Name = "textLname";
            textLname.Size = new Size(100, 23);
            textLname.TabIndex = 7;
            // 
            // textEmail
            // 
            textEmail.Location = new Point(219, 214);
            textEmail.Name = "textEmail";
            textEmail.Size = new Size(141, 23);
            textEmail.TabIndex = 8;
            // 
            // textPhoneNumber
            // 
            textPhoneNumber.Location = new Point(366, 214);
            textPhoneNumber.Name = "textPhoneNumber";
            textPhoneNumber.Size = new Size(120, 23);
            textPhoneNumber.TabIndex = 9;
            // 
            // labLoyaltyStatus
            // 
            labLoyaltyStatus.AutoSize = true;
            labLoyaltyStatus.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            labLoyaltyStatus.Location = new Point(604, 68);
            labLoyaltyStatus.Name = "labLoyaltyStatus";
            labLoyaltyStatus.Size = new Size(117, 21);
            labLoyaltyStatus.TabIndex = 10;
            labLoyaltyStatus.Text = "Loyalty Status";
            labLoyaltyStatus.Click += labLoyaltyStatus_Click;
            // 
            // textPoints
            // 
            textPoints.Location = new Point(604, 124);
            textPoints.Name = "textPoints";
            textPoints.Size = new Size(100, 23);
            textPoints.TabIndex = 12;
            // 
            // labPts
            // 
            labPts.AutoSize = true;
            labPts.Location = new Point(710, 132);
            labPts.Name = "labPts";
            labPts.Size = new Size(23, 15);
            labPts.TabIndex = 13;
            labPts.Text = "Pts";
            // 
            // butBook
            // 
            butBook.Location = new Point(0, 55);
            butBook.Name = "butBook";
            butBook.Size = new Size(123, 23);
            butBook.TabIndex = 14;
            butBook.Text = "Book A Trip ";
            butBook.UseVisualStyleBackColor = true;
            butBook.Click += button1_Click;
            // 
            // butMyReservations
            // 
            butMyReservations.Location = new Point(0, 84);
            butMyReservations.Name = "butMyReservations";
            butMyReservations.Size = new Size(123, 23);
            butMyReservations.TabIndex = 15;
            butMyReservations.Text = "My Reservations";
            butMyReservations.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(0, 113);
            button1.Name = "button1";
            button1.Size = new Size(123, 23);
            button1.TabIndex = 16;
            button1.Text = "Feedback";
            button1.UseVisualStyleBackColor = true;
            // 
            // ProfileForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(butMyReservations);
            Controls.Add(butBook);
            Controls.Add(labPts);
            Controls.Add(textPoints);
            Controls.Add(labLoyaltyStatus);
            Controls.Add(textPhoneNumber);
            Controls.Add(textEmail);
            Controls.Add(textLname);
            Controls.Add(textFname);
            Controls.Add(labPersonalInformation);
            Controls.Add(labMyProfile);
            Controls.Add(labPhoneNumber);
            Controls.Add(labEmail);
            Controls.Add(labLastName);
            Controls.Add(labFname);
            Name = "ProfileForm";
            Text = "ProfileForm";
            Load += ProfileForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labFname;
        private Label labLastName;
        private Label labEmail;
        private Label labPhoneNumber;
        private Label labMyProfile;
        private Label labPersonalInformation;
        private TextBox textFname;
        private TextBox textLname;
        private TextBox textEmail;
        private TextBox textPhoneNumber;
        private Label labLoyaltyStatus;
        private TextBox textPoints;
        private Label labPts;
        private Button butBook;
        private Button butMyReservations;
        private Button button1;
    }
}