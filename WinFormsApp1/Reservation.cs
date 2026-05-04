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

                    // We JOIN with the Client table to get Fname and Lname
                    // We use + ' ' + to combine them into a 'Full_Name' column
                    string query = @"SELECT r.Client_ID, 
                                    (c.Fname + ' ' + c.Lname) AS Full_Name, 
                                    r.Trip_ID, 
                                    r.Seat_Number 
                             FROM Reserve_Trip r
                             INNER JOIN Client c ON r.Client_ID = c.Client_ID";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView_Reservation.DataSource = dt;

                    // Optional: Make the Full_Name column read-only since it's calculated
                    if (dataGridView_Reservation.Columns["Full_Name"] != null)
                    {
                        dataGridView_Reservation.Columns["Full_Name"].ReadOnly = true;
                        dataGridView_Reservation.Columns["Full_Name"].HeaderText = "Client Name";
                    }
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
            // 1. Seat Number Constraint
            if (nud_SeatNumber.Value > 30)
            {
                MessageBox.Show("Seat number cannot be higher than 30!");
                return;
            }
            

            // 2. Out of Range/Invalid ID Check
            if (!IsClientIdValid(nud_ClientId.Value))
            {
                MessageBox.Show("The Client ID does not exist in the system.");
                return;
            }
            if (!IsTripIdValid(nud_TripId.Value))
            {
                MessageBox.Show("The Trip ID does not exist in the system.");
                return;
            }

            // 3. Duplicate Reservation Check (Fixes the Primary Key error)
            if (ReservationExists(nud_ClientId.Value, nud_TripId.Value))
            {
                MessageBox.Show("This client is already reserved for this trip!");
                return;
            }
            // NEW: Check if the seat is already occupied for this specific trip
            if (IsSeatTaken(nud_TripId.Value, nud_SeatNumber.Value))
            {
                MessageBox.Show($"Seat {nud_SeatNumber.Value} is already reserved for Trip {nud_TripId.Value}. Please choose another seat.");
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
                MessageBox.Show("Database error: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btn_Update_Click(object sender, EventArgs e)
        {
            if (nud_ClientId.Value <= 0 || nud_TripId.Value <= 0 || nud_SeatNumber.Value <= 0)
            {
                MessageBox.Show("Please provide valid values!");
                return;
            }
            // 1. Seat Number Constraint
            if (nud_SeatNumber.Value > 30)
            {
                MessageBox.Show("Seat number cannot be higher than 30!");
                return;
            }

            // 2. Out of Range/Invalid ID Check
            if (!IsClientIdValid(nud_ClientId.Value))
            {
                MessageBox.Show("The Client ID does not exist in the system.");
                return;
            }
            if (!IsTripIdValid(nud_TripId.Value))
            {
                MessageBox.Show("The Trip ID does not exist in the system.");
                return;
            }
            // 3. Seat Availability Check (Is someone else in this seat?)
            if (IsSeatTakenForUpdate(nud_TripId.Value, nud_SeatNumber.Value, selectedClientId))
            {
                MessageBox.Show("This seat is already taken by another passenger on this trip.");
                return;
            }

            // 4. Primary Key Collision Check
            // If the user changed the Client or Trip, make sure that combo isn't already used
            if ((nud_ClientId.Value != selectedClientId || nud_TripId.Value != selectedTripId)
                 && ReservationExists(nud_ClientId.Value, nud_TripId.Value))
            {
                MessageBox.Show("This client already has a reservation for the new trip selected.");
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
        // Checks if the Client and Trip actually exist in the database
        private bool IsClientIdValid(decimal clientId)
        {
            using (SqlConnection con = Db.GetConnection())
            {
                con.Open();
                // Check Client existence
                string clientCheck = "SELECT COUNT(*) FROM Client WHERE Client_ID = @cId";
                SqlCommand cmd1 = new SqlCommand(clientCheck, con);
                cmd1.Parameters.AddWithValue("@cId", clientId);

                return ((int)cmd1.ExecuteScalar() > 0);
            }
        }
        private bool IsTripIdValid(decimal tripId)
        {
            using (SqlConnection con = Db.GetConnection())
            {
                con.Open();
                // Check Client existence

                // Check Trip existence (Assuming your trip table is named 'Trip')
                string tripCheck = "SELECT COUNT(*) FROM Trip WHERE Trip_ID = @tId";
                SqlCommand cmd2 = new SqlCommand(tripCheck, con);
                cmd2.Parameters.AddWithValue("@tId", tripId);

                return ((int)cmd2.ExecuteScalar() > 0);
            }
        }

        // Checks if this specific Client/Trip combo already exists
        private bool ReservationExists(decimal clientId, decimal tripId)
        {
            using (SqlConnection con = Db.GetConnection())
            {
                con.Open();
                string query = "SELECT COUNT(*) FROM Reserve_Trip WHERE Client_ID = @cId AND Trip_ID = @tId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@cId", clientId);
                cmd.Parameters.AddWithValue("@tId", tripId);
                return (int)cmd.ExecuteScalar() > 0;
            }
        }
        private bool IsSeatTaken(decimal tripId, decimal seatNumber)
        {
            using (SqlConnection con = Db.GetConnection())
            {
                con.Open();
                // We check if any record exists with this Trip_ID and Seat_Number
                string query = "SELECT COUNT(*) FROM Reserve_Trip WHERE Trip_ID = @tId AND Seat_Number = @seat";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@tId", tripId);
                    cmd.Parameters.AddWithValue("@seat", seatNumber);

                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }
        private bool IsSeatTakenForUpdate(decimal tripId, decimal seatNumber, decimal originalClientId)
        {
            using (SqlConnection con = Db.GetConnection())
            {
                con.Open();
                // Check if the seat is taken by someone ELSE on this trip
                string query = @"SELECT COUNT(*) FROM Reserve_Trip 
                         WHERE Trip_ID = @tId 
                         AND Seat_Number = @seat 
                         AND Client_ID != @originalId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@tId", tripId);
                    cmd.Parameters.AddWithValue("@seat", seatNumber);
                    cmd.Parameters.AddWithValue("@originalId", originalClientId);

                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }
    }
}