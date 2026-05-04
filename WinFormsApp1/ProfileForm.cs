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
    public partial class ProfileForm : Form
    {
        public ProfileForm()
        {
            InitializeComponent();
            UserSession.CurrentClientId = 1; // fake user for testing
            LoadProfile();
        }

        private void ProfileForm_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void labLoyaltyStatus_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
        private void LoadProfile()
        {
            string query = @"
        SELECT Fname, Lname, Email, Loyalty_points
        FROM Client
        WHERE Client_ID = @id";

            using SqlConnection conn = Db.GetConnection();
            using SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@id", UserSession.CurrentClientId);

            conn.Open();

            using SqlDataReader reader = cmd.ExecuteReader();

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
