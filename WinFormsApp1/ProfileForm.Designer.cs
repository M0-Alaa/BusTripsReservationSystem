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
            labMyProfile = new Label();
            labPersonalInformation = new Label();
            textFname = new TextBox();
            textLname = new TextBox();
            textEmail = new TextBox();
            textPoints = new TextBox();
            labPts = new Label();
            butBook = new Button();
            butMyReservations = new Button();
            button1 = new Button();
            label1 = new Label();
            btnLogout = new Button();
            SuspendLayout();
            // 
            // labFname
            // 
            labFname.AutoSize = true;
            labFname.Location = new Point(250, 124);
            labFname.Name = "labFname";
            labFname.Size = new Size(80, 20);
            labFname.TabIndex = 0;
            labFname.Text = "First Name";
            // 
            // labLastName
            // 
            labLastName.AutoSize = true;
            labLastName.Location = new Point(418, 124);
            labLastName.Name = "labLastName";
            labLastName.Size = new Size(79, 20);
            labLastName.TabIndex = 1;
            labLastName.Text = "Last Name";
            labLastName.Click += labLastName_Click;
            // 
            // labEmail
            // 
            labEmail.AutoSize = true;
            labEmail.Location = new Point(250, 232);
            labEmail.Name = "labEmail";
            labEmail.Size = new Size(103, 20);
            labEmail.TabIndex = 2;
            labEmail.Text = "Email Address";
            labEmail.Click += label3_Click;
            // 
            // labMyProfile
            // 
            labMyProfile.AutoSize = true;
            labMyProfile.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
            labMyProfile.Location = new Point(250, 12);
            labMyProfile.Name = "labMyProfile";
            labMyProfile.Size = new Size(186, 46);
            labMyProfile.TabIndex = 4;
            labMyProfile.Text = "My Profile";
            // 
            // labPersonalInformation
            // 
            labPersonalInformation.AutoSize = true;
            labPersonalInformation.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            labPersonalInformation.Location = new Point(250, 76);
            labPersonalInformation.Name = "labPersonalInformation";
            labPersonalInformation.Size = new Size(217, 28);
            labPersonalInformation.TabIndex = 5;
            labPersonalInformation.Text = "Personal Information ";
            labPersonalInformation.Click += label6_Click;
            // 
            // textFname
            // 
            textFname.Location = new Point(250, 165);
            textFname.Margin = new Padding(3, 4, 3, 4);
            textFname.Name = "textFname";
            textFname.Size = new Size(114, 27);
            textFname.TabIndex = 6;
            // 
            // textLname
            // 
            textLname.Location = new Point(418, 165);
            textLname.Margin = new Padding(3, 4, 3, 4);
            textLname.Name = "textLname";
            textLname.Size = new Size(114, 27);
            textLname.TabIndex = 7;
            // 
            // textEmail
            // 
            textEmail.Location = new Point(250, 285);
            textEmail.Margin = new Padding(3, 4, 3, 4);
            textEmail.Name = "textEmail";
            textEmail.Size = new Size(161, 27);
            textEmail.TabIndex = 8;
            // 
            // textPoints
            // 
            textPoints.Location = new Point(418, 285);
            textPoints.Margin = new Padding(3, 4, 3, 4);
            textPoints.Name = "textPoints";
            textPoints.Size = new Size(114, 27);
            textPoints.TabIndex = 12;
            // 
            // labPts
            // 
            labPts.AutoSize = true;
            labPts.Location = new Point(539, 289);
            labPts.Name = "labPts";
            labPts.Size = new Size(28, 20);
            labPts.TabIndex = 13;
            labPts.Text = "Pts";
            // 
            // butBook
            // 
            butBook.Location = new Point(0, 73);
            butBook.Margin = new Padding(3, 4, 3, 4);
            butBook.Name = "butBook";
            butBook.Size = new Size(141, 31);
            butBook.TabIndex = 14;
            butBook.Text = "Book A Trip ";
            butBook.UseVisualStyleBackColor = true;
            butBook.Click += button1_Click;
            // 
            // butMyReservations
            // 
            butMyReservations.Location = new Point(0, 112);
            butMyReservations.Margin = new Padding(3, 4, 3, 4);
            butMyReservations.Name = "butMyReservations";
            butMyReservations.Size = new Size(141, 31);
            butMyReservations.TabIndex = 15;
            butMyReservations.Text = "My Reservations";
            butMyReservations.UseVisualStyleBackColor = true;
            butMyReservations.Click += butMyReservations_Click;
            // 
            // button1
            // 
            button1.Location = new Point(0, 151);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(141, 31);
            button1.TabIndex = 16;
            button1.Text = "Feedback";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(418, 232);
            label1.Name = "label1";
            label1.Size = new Size(100, 20);
            label1.TabIndex = 17;
            label1.Text = "Loyalty Status";
            label1.Click += label1_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(807, 556);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(94, 29);
            btnLogout.TabIndex = 18;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // ProfileForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(btnLogout);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(butMyReservations);
            Controls.Add(butBook);
            Controls.Add(labPts);
            Controls.Add(textPoints);
            Controls.Add(textEmail);
            Controls.Add(textLname);
            Controls.Add(textFname);
            Controls.Add(labPersonalInformation);
            Controls.Add(labMyProfile);
            Controls.Add(labEmail);
            Controls.Add(labLastName);
            Controls.Add(labFname);
            Margin = new Padding(3, 4, 3, 4);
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
        private Label labMyProfile;
        private Label labPersonalInformation;
        private TextBox textFname;
        private TextBox textLname;
        private TextBox textEmail;
        private TextBox textPoints;
        private Label labPts;
        private Button butBook;
        private Button butMyReservations;
        private Button button1;
        private Label label1;
        private Button btnLogout;
    }
}