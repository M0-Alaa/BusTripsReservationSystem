using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class ClientFeedbackForm : Form
    {
        // Tracking variables for the composite keys
        decimal selectedDriverId = 0;
        decimal selectedClientId = 0;
        decimal selectedTripId = 0;

        public ClientFeedbackForm()
        {
            InitializeComponent();
        }

        private void ClientFeedbackForm_Load(object sender, EventArgs e)
        {
            LoadFeedback();
        }

        void LoadFeedback()
        {
            try
            {
                using (SqlConnection con = Db.GetConnection())
                {
                    con.Open();

                    string query = @"SELECT Driver_ID, Client_ID, Trip_ID, Rate 
                                     FROM Feedback";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView_ClientFeedback.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        private void dataGridView_Feedback_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // The new safety check to prevent the DBNull crash
            if (e.RowIndex >= 0 && !dataGridView_ClientFeedback.Rows[e.RowIndex].IsNewRow)
            {
                DataGridViewRow row = dataGridView_ClientFeedback.Rows[e.RowIndex];

                if (row.Cells["Driver_ID"].Value != DBNull.Value && row.Cells["Driver_ID"].Value != null)
                {
                    // Save the composite keys
                    selectedDriverId = Convert.ToDecimal(row.Cells["Driver_ID"].Value);
                    selectedClientId = Convert.ToDecimal(row.Cells["Client_ID"].Value);
                    selectedTripId = Convert.ToDecimal(row.Cells["Trip_ID"].Value);

                    // Populate the text boxes
                    nud_DriverId.Value = selectedDriverId;
                    nud_ClientId.Value = selectedClientId;
                    nud_TripId.Value = selectedTripId;
                    nud_Rate.Value = Convert.ToDecimal(row.Cells["Rate"].Value);
                }
            }
        }

        void ClearFields()
        {
            nud_DriverId.Value = 0;
            nud_ClientId.Value = 0;
            nud_TripId.Value = 0;
            nud_Rate.Value = 0;

            selectedDriverId = 0;
            selectedClientId = 0;
            selectedTripId = 0;
        }

        private void btn_AddFeedback_Click(object sender, EventArgs e)
        {
            if (nud_DriverId.Value <= 0 || nud_ClientId.Value <= 0 || nud_TripId.Value <= 0)
            {
                MessageBox.Show("Please provide valid IDs!");
                return;
            }

            try
            {
                using (SqlConnection con = Db.GetConnection())
                {
                    con.Open();

                    string query = @"INSERT INTO Feedback (Driver_ID, Client_ID, Trip_ID, Rate)
                                     VALUES (@driverId, @clientId, @tripId, @rate)";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@driverId", nud_DriverId.Value);
                    cmd.Parameters.AddWithValue("@clientId", nud_ClientId.Value);
                    cmd.Parameters.AddWithValue("@tripId", nud_TripId.Value);
                    cmd.Parameters.AddWithValue("@rate", nud_Rate.Value);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Feedback Added Successfully!");

                    LoadFeedback();
                    ClearFields();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btn_Update_Click(object sender, EventArgs e)
        {
            if (selectedDriverId == 0 || selectedClientId == 0 || selectedTripId == 0)
            {
                MessageBox.Show("Select feedback from the list first!");
                return;
            }

            try
            {
                using (SqlConnection con = Db.GetConnection())
                {
                    con.Open();

                    string query = @"UPDATE Feedback 
                                     SET Driver_ID=@newDriverId, Client_ID=@newClientId, Trip_ID=@newTripId, Rate=@rate
                                     WHERE Driver_ID=@oldDriverId AND Client_ID=@oldClientId AND Trip_ID=@oldTripId";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@newDriverId", nud_DriverId.Value);
                    cmd.Parameters.AddWithValue("@newClientId", nud_ClientId.Value);
                    cmd.Parameters.AddWithValue("@newTripId", nud_TripId.Value);
                    cmd.Parameters.AddWithValue("@rate", nud_Rate.Value);

                    cmd.Parameters.AddWithValue("@oldDriverId", selectedDriverId);
                    cmd.Parameters.AddWithValue("@oldClientId", selectedClientId);
                    cmd.Parameters.AddWithValue("@oldTripId", selectedTripId);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Feedback Updated!");
                        LoadFeedback();
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Update failed. Could not find the original record.");
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (selectedDriverId == 0 || selectedClientId == 0 || selectedTripId == 0)
            {
                MessageBox.Show("Select feedback from the list first!");
                return;
            }

            DialogResult dialogResult = MessageBox.Show("Are you sure you want to delete this feedback?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dialogResult == DialogResult.No)
            {
                return;
            }

            try
            {
                using (SqlConnection con = Db.GetConnection())
                {
                    con.Open();

                    string query = "DELETE FROM Feedback WHERE Driver_ID=@driverId AND Client_ID=@clientId AND Trip_ID=@tripId";
                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@driverId", selectedDriverId);
                    cmd.Parameters.AddWithValue("@clientId", selectedClientId);
                    cmd.Parameters.AddWithValue("@tripId", selectedTripId);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Feedback Deleted!");

                    LoadFeedback();
                    ClearFields();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}