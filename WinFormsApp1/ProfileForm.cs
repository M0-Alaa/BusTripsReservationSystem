using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class ProfileForm : Form
    {
        private bool isLoggingOut = false;
        public ProfileForm()
        {
            InitializeComponent();
            // We set these to ReadOnly here so the user can't type in them
            SetFieldsReadOnly();
        }

        private void ProfileForm_Load(object sender, EventArgs e)
        {
            // This now loads whichever user ID is currently in the UserSession
            LoadProfile();
        }

        private void SetFieldsReadOnly()
        {
            textFname.ReadOnly = true;
            textLname.ReadOnly = true;
            textEmail.ReadOnly = true;
            textPoints.ReadOnly = true;

            // Optional: Makes them look "locked" by giving them a grey background
            textFname.BackColor = SystemColors.Control;
            textLname.BackColor = SystemColors.Control;
            textEmail.BackColor = SystemColors.Control;
            textPoints.BackColor = SystemColors.Control;
        }

        private void LoadProfile()
        {
            // Safety check: if no one is logged in, don't run the query
            if (UserSession.CurrentClientId == 0) return;

            string query = @"
                SELECT Fname, Lname, Email, Loyalty_points
                FROM Client
                WHERE Client_ID = @id";

            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", UserSession.CurrentClientId);
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                textFname.Text = reader["Fname"].ToString();
                                textLname.Text = reader["Lname"].ToString();
                                textEmail.Text = reader["Email"].ToString();
                                textPoints.Text = reader["Loyalty_points"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading profile data: " + ex.Message);
            }
        }

        // --- DO NOT DELETE THESE EMPTY METHODS MANUALLY ---
        // If you delete these lines here, your Designer window will break (Error CS0103).
        // If you don't want them, leave them empty like they are now.
        private void label3_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void labLoyaltyStatus_Click(object sender, EventArgs e) { }
        private void button1_Click(object sender, EventArgs e) {
            try
            {
                int client_id = UserSession.CurrentClientId;
                ClientTripReservation form = new ClientTripReservation(client_id);

                form.Show();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }
        private void button1_Click_1(object sender, EventArgs e) {
            try
            {
                int client_id = UserSession.CurrentClientId;
                ClientFeedbackForm form = new ClientFeedbackForm(client_id);

                form.Show();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }
        private void labLastName_Click(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // 1. Clear the session data so the next user doesn't see your info
            UserSession.Clear();

            // 2. Show the Login form
            // Note: If you don't have a variable for the original login form, 
            // it's safer to create a new instance here.
            LoginForm login = new LoginForm();
            login.Show();

            // 3. Close this form
            isLoggingOut = true;
            this.Close();
        }

        private void butMyReservations_Click(object sender, EventArgs e)
        {
            int client_id = UserSession.CurrentClientId;
            ClientReservation clientReservation = new ClientReservation(client_id);
            clientReservation.Show();


        }
    
    }
}