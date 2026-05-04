using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace WinFormsApp1
{
    public partial class AdminDashboard : Form
    {
        private readonly LoginForm _loginForm;
        private bool isLoggingOut = false;

        public AdminDashboard(LoginForm loginForm)
        {
            InitializeComponent();
            _loginForm = loginForm;
            this.FormClosed += (s, args) =>
            {
                if (!isLoggingOut)
                {
                    Application.Exit();
                }
            };
        }

        // To load counts
        private void AdminDashboard_Load(object sender, EventArgs e)
        {
            LoadCounts();
        }

        // open Reservations tab
        private void btnReservations_Click(object sender, EventArgs e)
        {
            ReservationForm form = new ReservationForm();
            form.FormClosed += (s, args) => LoadCounts();
            form.Show();
        }

        // open Clients tab
        private void btnClients_Click(object sender, EventArgs e)
        {
            ClientForm form = new ClientForm();
            form.FormClosed += (s, args) => LoadCounts();
            form.Show();
        }

        // open Trips tab
        private void btnTrips_Click(object sender, EventArgs e)
        {
            TripForm form = new TripForm();
            form.FormClosed += (s, args) => LoadCounts();
            form.Show();
        }

        // open Feedback tab
        private void btnFeedback_Click(object sender, EventArgs e)
        {
            AdminFeedback form = new AdminFeedback();
            // This ensures the counts update automatically when you close the Feedback form
            form.FormClosed += (s, args) => LoadCounts();
            form.Show();
        }

        // returns to login page
        private void btnLogout_Click(object sender, EventArgs e)
        {
            isLoggingOut = true;
            _loginForm.Show();
            this.Close();
        }

        // returns the total numbers
        void LoadCounts()
        {
            try
            {
                using (SqlConnection con = Db.GetConnection())
                {
                    con.Open();

                    // Clients Count
                    SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM Client", con);
                    int clients = (int)cmd1.ExecuteScalar();
                    lblClientsCount.Text = "Total Clients: " + clients;

                    // Trips Count
                    SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) FROM Trip", con);
                    int trips = (int)cmd2.ExecuteScalar();
                    lblTripsCount.Text = "Total Trips: " + trips;

                    // Reservations Count
                    SqlCommand cmd3 = new SqlCommand("SELECT COUNT(*) FROM Reserve_Trip", con);
                    int reservations = (int)cmd3.ExecuteScalar();
                    lblReservationsCount.Text = "Total Reservations: " + reservations;

                    if (this.Controls.ContainsKey("lblFeedbackCount") || this.Controls.Find("lblFeedbackCount", true).Length > 0)
                    {
                        SqlCommand cmd4 = new SqlCommand("SELECT COUNT(*) FROM Feedback", con);
                        int feedback = (int)cmd4.ExecuteScalar();

                        // Find the label safely and update it
                        var feedbackLabel = this.Controls.Find("lblFeedbackCount", true).FirstOrDefault() as Label;
                        if (feedbackLabel != null)
                        {
                            feedbackLabel.Text = "Total Feedback: " + feedback;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading counts: " + ex.Message);
            }
        }
    }
}