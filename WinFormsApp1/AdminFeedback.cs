using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class AdminFeedback : Form
    {
        public AdminFeedback()
        {
            InitializeComponent();
        }

        // Renamed this to match the class name so it triggers correctly
        private void AdminFeedback_Load(object sender, EventArgs e)
        {
            LoadFeedback();
        }
        private void dataGridView_Feedback_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Leave this empty
        }

        void LoadFeedback()
        {
            try
            {
                using (SqlConnection con = Db.GetConnection())
                {
                    con.Open();

                    // JOINing with the Client table to get Fname and Lname
                    string query = @"SELECT f.Driver_ID, 
                                            f.Client_ID, 
                                            (c.Fname + ' ' + c.Lname) AS Client_Name, 
                                            f.Trip_ID, 
                                            f.Rate 
                                     FROM Feedback f
                                     INNER JOIN Client c ON f.Client_ID = c.Client_ID";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView_AdminFeedback.DataSource = dt;

                    // Optional: Clean up header text
                    if (dataGridView_AdminFeedback.Columns["Client_Name"] != null)
                        dataGridView_AdminFeedback.Columns["Client_Name"].HeaderText = "Full Name";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }

        }
    }
}