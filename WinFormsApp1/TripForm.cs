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
    public partial class TripForm : Form
    {
        private int selectedTripId = -1;
        private bool isClearing = false;
        public TripForm()
        {
            InitializeComponent();

            lblMessage.Text = "";

            cmbStatus.Items.AddRange(new object[]
            {
                "Scheduled",
                "Completed",
                "Delayed",
                "Cancelled"
            });

            cmbStatus.SelectedIndex = 0;

            // We can remove them later
            dtpDate.Format = DateTimePickerFormat.Short;

            dtpDeparture.Format = DateTimePickerFormat.Time;
            dtpDeparture.ShowUpDown = true;

            dtpArrival.Format = DateTimePickerFormat.Time;
            dtpArrival.ShowUpDown = true;

            this.Load += TripForm_Load;
            dgvTrips.SelectionChanged += dgvTrips_SelectionChanged;
        }

        private void TripForm_Load(object sender, EventArgs e)
        {
            LoadCombos();
            LoadTrips();
            ClearForm();
        }

        private void ShowMessage(string message, Color color)
        {
            lblMessage.Text = message;
            lblMessage.ForeColor = color;
        }

        private void LoadCombos()
        {
            using (SqlConnection con = Db.GetConnection())
            {
                con.Open();

                LoadCombo(
                    con,
                    cmbBus,
                    "SELECT Bus_ID, CONCAT('Bus ', Bus_ID, ' - ', Bus_Type) AS DisplayText FROM Bus",
                    "DisplayText",
                    "Bus_ID"
                );

                LoadCombo(
                    con,
                    cmbDriver,
                    "SELECT Driver_ID, CONCAT('Driver ', Driver_ID, ' - ', License_Number) AS DisplayText FROM Driver",
                    "DisplayText",
                    "Driver_ID"
                );

                LoadCombo(
                    con,
                    cmbRoute,
                    "SELECT Route_ID, CONCAT('Route ', Route_ID, ' - ', Total_Distance) AS DisplayText FROM Route",
                    "DisplayText",
                    "Route_ID"
                );
            }
        }

        private void LoadCombo(SqlConnection con, ComboBox combo, string query, string displayMember, string valueMember)
        {
            SqlDataAdapter adapter = new SqlDataAdapter(query, con);
            DataTable table = new DataTable();
            adapter.Fill(table);

            combo.DataSource = table;
            combo.DisplayMember = displayMember;
            combo.ValueMember = valueMember;
        }

        private void LoadTrips()
        {
            using (SqlConnection con = Db.GetConnection())
            {
                con.Open();

                SqlDataAdapter adapter = new SqlDataAdapter(
                    @"SELECT Trip_ID, Trip_Status, Base_Fare, Arrival, Departure, [Date], Bus_ID, Driver_ID, Route_ID
                      FROM Trip
                      ORDER BY [Date], Departure",
                    con
                );

                DataTable table = new DataTable();
                adapter.Fill(table);

                dgvTrips.DataSource = table;
            }
        }

        private void AddTripParameters(SqlCommand cmd, decimal baseFare)
        {
            cmd.Parameters.AddWithValue("@Trip_Status", cmbStatus.Text);
            cmd.Parameters.AddWithValue("@Base_Fare", baseFare);
            cmd.Parameters.AddWithValue("@Arrival", dtpArrival.Value.TimeOfDay);
            cmd.Parameters.AddWithValue("@Departure", dtpDeparture.Value.TimeOfDay);
            cmd.Parameters.AddWithValue("@Date", dtpDate.Value.Date);
            cmd.Parameters.AddWithValue("@Bus_ID", Convert.ToInt32(cmbBus.SelectedValue));
            cmd.Parameters.AddWithValue("@Driver_ID", Convert.ToInt32(cmbDriver.SelectedValue));
            cmd.Parameters.AddWithValue("@Route_ID", Convert.ToInt32(cmbRoute.SelectedValue));
        }

        private bool ValidateTripInput(out decimal baseFare)
        {
            baseFare = 0;

            if (cmbStatus.SelectedItem == null || cmbBus.SelectedValue == null || cmbDriver.SelectedValue == null || cmbRoute.SelectedValue == null || string.IsNullOrWhiteSpace(txtBaseFare.Text))
            {
                ShowMessage("Please fill in all fields.", Color.Red);
                return false;
            }

            if (!decimal.TryParse(txtBaseFare.Text.Trim(), out baseFare))
            {
                ShowMessage("Base fare must be a valid number.", Color.Red);
                return false;
            }

            if (baseFare <= 0)
            {
                ShowMessage("Base fare must be greater than 0.", Color.Red);
                return false;
            }
            if (dtpArrival.Value.TimeOfDay <= dtpDeparture.Value.TimeOfDay)
            {
                ShowMessage("Arrival time must be after departure time.", Color.Red);
                return false;
            }

            return true;
        }

        private async Task<bool> IsBusOrDriverBusy(SqlConnection conn, int tripIdToIgnore)
        {
            SqlCommand cmd = new SqlCommand(
             @"SELECT COUNT(*)
             FROM Trip
             WHERE [Date] = @Date
             AND Trip_ID <> @Trip_ID
             AND (Bus_ID = @Bus_ID OR Driver_ID = @Driver_ID),
             AND Trip_Status <> 'Cancelled'
             AND @Departure < Arrival
             AND @Arrival > Departure",
                conn);

            cmd.Parameters.AddWithValue("@Date", dtpDate.Value.Date);
            cmd.Parameters.AddWithValue("@Departure", dtpDeparture.Value.TimeOfDay);
            cmd.Parameters.AddWithValue("@Arrival", dtpArrival.Value.TimeOfDay);
            cmd.Parameters.AddWithValue("@Bus_ID", Convert.ToInt32(cmbBus.SelectedValue));
            cmd.Parameters.AddWithValue("@Driver_ID", Convert.ToInt32(cmbDriver.SelectedValue));
            cmd.Parameters.AddWithValue("@Trip_ID", tripIdToIgnore);

            int count = Convert.ToInt32(await cmd.ExecuteScalarAsync());

            return count > 0;
        }

        private async void btnAddTrip_Click(object sender, EventArgs e)
        {
            if (!ValidateTripInput(out decimal baseFare))
            {
                return;
            }

            using SqlConnection conn = Db.GetConnection();
            await conn.OpenAsync();

            try
            {
                if (await IsBusOrDriverBusy(conn, -1))
                {
                    ShowMessage("This bus or driver is already assigned to another trip at this time.", Color.Red);
                    return;
                }

                SqlCommand addTrip = new SqlCommand(
                    @"INSERT INTO Trip (Trip_Status, Base_Fare, Arrival, Departure, [Date], Bus_ID, Driver_ID, Route_ID)
                      VALUES (@Trip_Status, @Base_Fare, @Arrival, @Departure, @Date, @Bus_ID, @Driver_ID, @Route_ID)", conn);
                AddTripParameters(addTrip, baseFare);
                await addTrip.ExecuteNonQueryAsync();

                ShowMessage("Trip added successfully!", Color.Green);
                LoadTrips();
                ClearForm();
            }
            catch (Exception ex)
            {
                ShowMessage("Error adding trip: " + ex.Message, Color.Red);
            }
        }


        private async void btnUpdateTrip_Click(object sender, EventArgs e)
        {
            if (selectedTripId == -1)
            {
                ShowMessage("Please select a trip to update.", Color.Red);
                return;
            }
            if (!ValidateTripInput(out decimal baseFare))
            {
                return;
            }
            using SqlConnection conn = Db.GetConnection();
            await conn.OpenAsync();

            try
            {
                if (await IsBusOrDriverBusy(conn, selectedTripId))
                {
                    ShowMessage("This bus or driver is already assigned to another trip at this time.", Color.Red);
                    return;
                }

                SqlCommand updTrip = new SqlCommand(
                    @"UPDATE Trip
                          SET 
                              Trip_Status = @Trip_Status,
                              Base_Fare = @Base_Fare,
                              Arrival = @Arrival,
                              Departure = @Departure,
                              [Date] = @Date,
                              Bus_ID = @Bus_ID,
                              Driver_ID = @Driver_ID,
                              Route_ID = @Route_ID
                          WHERE Trip_ID = @Trip_ID", conn);

                AddTripParameters(updTrip, baseFare);
                updTrip.Parameters.AddWithValue("@Trip_ID", selectedTripId);

                await updTrip.ExecuteNonQueryAsync();

                ShowMessage("Trip updated successfully!", Color.Green);
                LoadTrips();
                ClearForm();
            }
            catch (Exception ex)
            {
                ShowMessage("Error updating trip: " + ex.Message, Color.Red);
            }
        }


        private async void btnDeleteTrip_Click(object sender, EventArgs e)
        {
            if (selectedTripId == -1)
            {
                ShowMessage("Please select a trip to delete.", Color.Red);
                return;
            }

            using SqlConnection conn = Db.GetConnection();
            await conn.OpenAsync();

            try
            {
                SqlCommand deleteTrip = new SqlCommand(
                    "DELETE FROM Trip WHERE Trip_ID = @Trip_ID",
                    conn
                );

                deleteTrip.Parameters.AddWithValue("@Trip_ID", selectedTripId);

                await deleteTrip.ExecuteNonQueryAsync();

                ShowMessage("Trip deleted successfully!", Color.Green);

                LoadTrips();
                ClearForm();
            }
            catch (SqlException ex)
            {
                ShowMessage("Cannot delete this trip because it may have reservations connected to it.", Color.Red);
            }
            catch (Exception ex)
            {
                ShowMessage("Error deleting trip: " + ex.Message, Color.Red);
            }
        }

        private void dgvTrips_SelectionChanged(object sender, EventArgs e)
        {
            if (isClearing)
            {
                return;
            }
            if (dgvTrips.CurrentRow == null)
            {
                return;
            }

            if (dgvTrips.CurrentRow.IsNewRow)
            {
                return;
            }

            DataGridViewRow row = dgvTrips.CurrentRow;

            selectedTripId = Convert.ToInt32(row.Cells["Trip_ID"].Value);

            cmbStatus.Text = row.Cells["Trip_Status"].Value.ToString();
            txtBaseFare.Text = row.Cells["Base_Fare"].Value.ToString();

            dtpArrival.Value = DateTime.Today.Add(ToTime(row.Cells["Arrival"].Value));
            dtpDeparture.Value = DateTime.Today.Add(ToTime(row.Cells["Departure"].Value));
            dtpDate.Value = Convert.ToDateTime(row.Cells["Date"].Value);

            cmbBus.SelectedValue = Convert.ToInt32(row.Cells["Bus_ID"].Value);
            cmbDriver.SelectedValue = Convert.ToInt32(row.Cells["Driver_ID"].Value);
            cmbRoute.SelectedValue = Convert.ToInt32(row.Cells["Route_ID"].Value);
        }

        private TimeSpan ToTime(object value)
        {
            if (value is TimeSpan time)
            {
                return time;
            }

            return TimeSpan.Parse(value.ToString());
        }


        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            isClearing = true;
            selectedTripId = -1;

            cmbStatus.SelectedIndex = 0;
            txtBaseFare.Clear();

            dtpDate.Value = DateTime.Today;
            dtpDeparture.Value = DateTime.Now;
            dtpArrival.Value = DateTime.Now;

            if (cmbBus.Items.Count > 0)
                cmbBus.SelectedIndex = 0;

            if (cmbDriver.Items.Count > 0)
                cmbDriver.SelectedIndex = 0;

            if (cmbRoute.Items.Count > 0)
                cmbRoute.SelectedIndex = 0;

            dgvTrips.ClearSelection();

            isClearing = false;

            ShowMessage("", Color.Red);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
