using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class ReservationForm : Form
    {
        // Store both IDs to act as our composite key tracker
        decimal selectedClientId = 0;
        decimal selectedTripId = 0;

        public ReservationForm()
        {
            InitializeComponent();
        }

        private void ReservationForm_Load(object sender, EventArgs e)
        {
            LoadReservations();
        }

        void LoadReservations()
        {
            try
            {
                using (SqlConnection con = Db.GetConnection())
                {
                    con.Open();

                    // Removed Reservation_ID from the query
                    string query = @"SELECT Client_ID, Trip_ID, Seat_Number 
                                     FROM Reserve_Trip";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView_Reservation.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        private void dataGridView_Reservation_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !dataGridView_Reservation.Rows[e.RowIndex].IsNewRow)
            {
                // Save the IDs of the row we clicked so we can update/delete it later
                selectedClientId = Convert.ToDecimal(dataGridView_Reservation.CurrentRow.Cells["Client_ID"].Value);
                selectedTripId = Convert.ToDecimal(dataGridView_Reservation.CurrentRow.Cells["Trip_ID"].Value);

                nud_ClientId.Value = selectedClientId;
                nud_TripId.Value = selectedTripId;
                nud_SeatNumber.Value = Convert.ToDecimal(dataGridView_Reservation.CurrentRow.Cells["Seat_Number"].Value);
            }
        }

        void ClearFields()
        {
            nud_ClientId.Value = 0;
            nud_TripId.Value = 0;
            nud_SeatNumber.Value = 0;

            // Reset our tracking variables
            selectedClientId = 0;
            selectedTripId = 0;
        }

        private void btn_AddReservation_Click(object sender, EventArgs e)
        {
            if (nud_ClientId.Value <= 0 || nud_TripId.Value <= 0 || nud_SeatNumber.Value <= 0)
            {
                MessageBox.Show("Please provide valid values for Client ID, Trip ID, and Seat Number!");
                return;
            }

            try
            {
                using (SqlConnection con = Db.GetConnection())
                {
                    con.Open();

                    string query = @"INSERT INTO Reserve_Trip (Client_ID, Trip_ID, Seat_Number)
                                     VALUES (@clientId, @tripId, @seat)";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@clientId", nud_ClientId.Value);
                    cmd.Parameters.AddWithValue("@tripId", nud_TripId.Value);
                    cmd.Parameters.AddWithValue("@seat", nud_SeatNumber.Value);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Reservation Added Successfully!");

                    LoadReservations();
                    ClearFields();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error (You might be trying to add a duplicate reservation): " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btn_Update_Click(object sender, EventArgs e)
        {
            if (selectedClientId == 0 || selectedTripId == 0)
            {
                MessageBox.Show("Select a reservation from the list first!");
                return;
            }

            if (nud_ClientId.Value <= 0 || nud_TripId.Value <= 0 || nud_SeatNumber.Value <= 0)
            {
                MessageBox.Show("Please provide valid values!");
                return;
            }

            try
            {
                using (SqlConnection con = Db.GetConnection())
                {
                    con.Open();

                    // We update the row where both the old Client_ID and old Trip_ID match our stored selection.
                    // This allows you to change the Seat_Number, or even move the reservation to a new Client or Trip.
                    string query = @"UPDATE Reserve_Trip 
                                     SET Client_ID=@newClientId, Trip_ID=@newTripId, Seat_Number=@seat
                                     WHERE Client_ID=@oldClientId AND Trip_ID=@oldTripId";

                    SqlCommand cmd = new SqlCommand(query, con);

                    // New values from the inputs
                    cmd.Parameters.AddWithValue("@newClientId", nud_ClientId.Value);
                    cmd.Parameters.AddWithValue("@newTripId", nud_TripId.Value);
                    cmd.Parameters.AddWithValue("@seat", nud_SeatNumber.Value);

                    // Old values used to find the correct row
                    cmd.Parameters.AddWithValue("@oldClientId", selectedClientId);
                    cmd.Parameters.AddWithValue("@oldTripId", selectedTripId);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Reservation Updated!");
                        LoadReservations();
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
            if (selectedClientId == 0 || selectedTripId == 0)
            {
                MessageBox.Show("Select a reservation from the list first!");
                return;
            }

            DialogResult dialogResult = MessageBox.Show("Are you sure you want to delete this reservation?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dialogResult == DialogResult.No)
            {
                return;
            }

            try
            {
                using (SqlConnection con = Db.GetConnection())
                {
                    con.Open();

                    // Delete using the composite key
                    string query = "DELETE FROM Reserve_Trip WHERE Client_ID=@clientId AND Trip_ID=@tripId";
                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@clientId", selectedClientId);
                    cmd.Parameters.AddWithValue("@tripId", selectedTripId);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Reservation Deleted!");

                    LoadReservations();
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

        private void dataGridView_Reservation_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
        }
    }
}