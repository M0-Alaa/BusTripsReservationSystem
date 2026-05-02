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
        public AdminDashboard()
        {
            InitializeComponent();
        }

        // To load counts
        private void AdminDashboard_Load(object sender, EventArgs e)
        {
            LoadCounts();
        }

        //open Reservations tap
        private void btnReservations_Click(object sender, EventArgs e)
        {
            // fill it like btnClients_Click() for when you finish reservation
        }

        //open clints tap
        private void btnClients_Click(object sender, EventArgs e)
        {
            ClientForm form = new ClientForm();
            form.Show();

            form.FormClosed += (s, args) => LoadCounts();

        }

        //open trips tap
        private void btnTrips_Click(object sender, EventArgs e)
        {
            // fill it like btnClients_Click() when you finish trip
        }

        //returns to login page
        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();

            LoginForm login = new LoginForm();
            login.Show();
        }

        //retuns the total number
        void LoadCounts()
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
            }
        }
    }
}
