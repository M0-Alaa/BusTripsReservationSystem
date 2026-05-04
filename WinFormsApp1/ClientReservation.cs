using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class ClientReservation : Form
    {
        // Private field to store the ID passed from the constructor
        private int _clientId;
        private decimal selectedTripId = 0;

        // Constructor updated to accept the client_id
        public ClientReservation(int clientId)
        {
            InitializeComponent();
            _clientId = clientId;
        }

        private void ClientReservation_Load(object sender, EventArgs e)
        {
            LoadMyReservations();
        }

        private void LoadMyReservations()
        {
            try
            {
                using (SqlConnection con = Db.GetConnection())
                {
                    con.Open();
                    // This query finds the city name for the LAST stop in the route
                    string query = @"
                SELECT r.Trip_ID, 
                       s.City AS Destination, 
                       r.Seat_Number 
                FROM Reserve_Trip r
                JOIN Trip t ON r.Trip_ID = t.Trip_ID
                JOIN Route_Stop rs ON t.Route_ID = rs.Route_ID
                JOIN Stop s ON rs.Stop_ID = s.Stop_ID
                WHERE r.Client_ID = @cId
                AND rs.[order] = (
                    SELECT MAX([order]) 
                    FROM Route_Stop 
                    WHERE Route_ID = t.Route_ID
                )";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    da.SelectCommand.Parameters.AddWithValue("@cId", _clientId);

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Capture the Trip_ID from the selected row for deletion
            if (e.RowIndex >= 0 && !dataGridView1.Rows[e.RowIndex].IsNewRow)
            {
                selectedTripId = Convert.ToDecimal(dataGridView1.Rows[e.RowIndex].Cells["Trip_ID"].Value);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (selectedTripId == 0)
            {
                MessageBox.Show("Please select a trip from the list to cancel your reservation.");
                return;
            }

            var confirm = MessageBox.Show("Are you sure you want to cancel this reservation?",
                                        "Confirm Cancellation",
                                        MessageBoxButtons.YesNo,
                                        MessageBoxIcon.Warning);

            if (confirm == DialogResult.No) return;

            try
            {
                using (SqlConnection con = Db.GetConnection())
                {
                    con.Open();
                    // Deletion using the composite key ensures only this specific user's trip is removed
                    string query = "DELETE FROM Reserve_Trip WHERE Client_ID = @cId AND Trip_ID = @tId";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@cId", _clientId);
                    cmd.Parameters.AddWithValue("@tId", selectedTripId);

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Reservation cancelled successfully.");
                        LoadMyReservations(); // Refresh the grid
                        selectedTripId = 0;   // Reset tracker
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Operation failed: " + ex.Message);
            }
        }
    }
}