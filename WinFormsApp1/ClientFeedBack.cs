using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class ClientFeedbackForm : Form
    {
        private int _clientId;
        decimal selectedDriverId = 0;
        decimal selectedTripId = 0;

        // Constructor accepting the Client ID
        public ClientFeedbackForm(int clientId = 0)
        {
            InitializeComponent();
            // Use the passed ID; if 0, fallback to the session
            _clientId = (clientId > 0) ? clientId : UserSession.CurrentClientId;
        }

        private void ClientFeedbackForm_Load(object sender, EventArgs e)
        {
            LoadFeedback();
        }

        // --- VALIDATION HELPERS ---

        private bool HasReservation(decimal tripId)
        {
            using (SqlConnection con = Db.GetConnection())
            {
                con.Open();
                // Check if this client actually booked this trip
                string query = "SELECT COUNT(*) FROM Reserve_Trip WHERE Client_ID = @cId AND Trip_ID = @tId";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@cId", _clientId);
                    cmd.Parameters.AddWithValue("@tId", tripId);
                    return (int)cmd.ExecuteScalar() > 0;
                }
            }
        }

        private bool HasAlreadyRated(decimal tripId)
        {
            using (SqlConnection con = Db.GetConnection())
            {
                con.Open();
                string query = "SELECT COUNT(*) FROM Feedback WHERE Client_ID = @cId AND Trip_ID = @tId";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@cId", _clientId);
                    cmd.Parameters.AddWithValue("@tId", tripId);
                    return (int)cmd.ExecuteScalar() > 0;
                }
            }
        }

        // --- CRUD OPERATIONS ---

        void LoadFeedback()
        {
            try
            {
                using (SqlConnection con = Db.GetConnection())
                {
                    con.Open();
                    // Filter specifically for this client
                    string query = @"SELECT Driver_ID, Trip_ID, Rate, Client_ID 
                                     FROM Feedback WHERE Client_ID = @cId";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    da.SelectCommand.Parameters.AddWithValue("@cId", _clientId);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView_ClientFeedback.DataSource = dt;

                    // Hide the Client ID column as requested
                    if (dataGridView_ClientFeedback.Columns["Client_ID"] != null)
                        dataGridView_ClientFeedback.Columns["Client_ID"].Visible = false;
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btn_AddFeedback_Click(object sender, EventArgs e)
        {
            if (nud_DriverId.Value <= 0 || nud_TripId.Value <= 0) return;

            if (!HasReservation(nud_TripId.Value))
            {
                MessageBox.Show("You can only rate trips you have reserved!");
                return;
            }

            if (HasAlreadyRated(nud_TripId.Value))
            {
                MessageBox.Show("You have already submitted feedback for this trip.");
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
                    cmd.Parameters.AddWithValue("@clientId", _clientId);
                    cmd.Parameters.AddWithValue("@tripId", nud_TripId.Value);
                    cmd.Parameters.AddWithValue("@rate", nud_Rate.Value);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Added!");
                    LoadFeedback();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void dataGridView_Feedback_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Keeping this here to satisfy the designer
        }
        // Add your Update and Delete logic here using _clientId for the WHERE clauses
        private void btn_Update_Click(object sender, EventArgs e)
        {
            // 1. Ensure a record is actually selected
            if (selectedDriverId == 0 || selectedTripId == 0)
            {
                MessageBox.Show("Please select a feedback record from the list first!");
                return;
            }

            // 2. If they changed the Trip ID, run our safety checks
            if (nud_TripId.Value != selectedTripId)
            {
                if (!HasReservation(nud_TripId.Value))
                {
                    MessageBox.Show("You cannot move feedback to a trip you haven't reserved!");
                    return;
                }

                if (HasAlreadyRated(nud_TripId.Value))
                {
                    MessageBox.Show("You already have feedback for that trip. Edit that one instead!");
                    return;
                }
            }

            try
            {
                using (SqlConnection con = Db.GetConnection())
                {
                    con.Open();
                    // We use _clientId from the constructor to ensure they only edit THEIR data
                    string query = @"UPDATE Feedback 
                             SET Driver_ID=@newDriver, Trip_ID=@newTrip, Rate=@rate
                             WHERE Client_ID=@cId AND Driver_ID=@oldDriver AND Trip_ID=@oldTrip";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@newDriver", nud_DriverId.Value);
                    cmd.Parameters.AddWithValue("@newTrip", nud_TripId.Value);
                    cmd.Parameters.AddWithValue("@rate", nud_Rate.Value);
                    cmd.Parameters.AddWithValue("@cId", _clientId);
                    cmd.Parameters.AddWithValue("@oldDriver", selectedDriverId);
                    cmd.Parameters.AddWithValue("@oldTrip", selectedTripId);

                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show("Feedback updated successfully!");
                        LoadFeedback();
                        ClearFields();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Update Error: " + ex.Message); }
        }
        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (selectedDriverId == 0 || selectedTripId == 0)
            {
                MessageBox.Show("Select a record to delete first!");
                return;
            }

            var confirm = MessageBox.Show("Delete this feedback?", "Confirm", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.No) return;

            try
            {
                using (SqlConnection con = Db.GetConnection())
                {
                    con.Open();
                    string query = "DELETE FROM Feedback WHERE Client_ID=@cId AND Driver_ID=@dId AND Trip_ID=@tId";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@cId", _clientId);
                    cmd.Parameters.AddWithValue("@dId", selectedDriverId);
                    cmd.Parameters.AddWithValue("@tId", selectedTripId);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Feedback deleted.");
                    LoadFeedback();
                    ClearFields();
                }
            }
            catch (Exception ex) { MessageBox.Show("Delete Error: " + ex.Message); }
            
        }
        void ClearFields()
        {
            // Resets the NumericUpDown controls to 0
            nud_DriverId.Value = 0;
            nud_TripId.Value = 0;
            nud_Rate.Value = 0;

            // Resets our tracking variables so no old record is "selected"
            selectedDriverId = 0;
            selectedTripId = 0;
        }
        private void dataGridView_ClientFeedback_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Check if the user clicked a valid row (not the header or empty space)
            if (e.RowIndex >= 0 && !dataGridView_ClientFeedback.Rows[e.RowIndex].IsNewRow)
            {
                DataGridViewRow row = dataGridView_ClientFeedback.Rows[e.RowIndex];

                // 1. Capture the IDs into our tracking variables for Update/Delete
                selectedDriverId = Convert.ToDecimal(row.Cells["Driver_ID"].Value);
                selectedTripId = Convert.ToDecimal(row.Cells["Trip_ID"].Value);

                // 2. Display the info in the NumericUpDown cells above
                nud_DriverId.Value = selectedDriverId;
                nud_TripId.Value = selectedTripId;

                // Note: Client_ID is hidden but we can still pull it if needed
                // nud_Rate is updated to show the current rating
                nud_Rate.Value = Convert.ToDecimal(row.Cells["Rate"].Value);
            }
        }
    }

    }
    