using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class ClientTripReservation : Form
    {
        int customer_id;
        public ClientTripReservation(int customer_ID)
        {
            InitializeComponent();
            this.customer_id = customer_ID;
            using (SqlConnection con = Db.GetConnection())
            {
                con.Open();
                string query = "SELECT City FROM Stop";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader r = cmd.ExecuteReader();
                while (r.Read())
                {
                    FromCityCB.Items.Add((string)r["City"]);
                    ToCityCB.Items.Add((string)r["City"]);
                }

            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void ClientTripReservation_Load(object sender, EventArgs e)
        {

        }

        private void AvailableTripsTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void SearchBTN_Click(object sender, EventArgs e)
        {
            string fromCity = FromCityCB.SelectedItem.ToString();
            string toCity = ToCityCB.SelectedItem.ToString();
            string date = tripSeachDp.Value.ToString("yyyy-MM-dd");
            try
            {
                using (SqlConnection con = Db.GetConnection())
                {
                    con.Open();
                    string query =
                @"select  t.Trip_ID , t.Trip_Status ,t.[Date] , t.Base_Fare  
            from Trip t,Stop sto,Stop sfrom ,Route_Stop rsto,Route_Stop rsfrom
            where  sto.City = @to_city
            and sfrom.City = @from_city
            and rsto.Route_ID = t.Route_ID
            and rsfrom.Route_ID = t.Route_ID
            and sto.Stop_ID = rsto.Stop_ID
            and sfrom.Stop_ID = rsfrom.Stop_ID
            and rsfrom.[order] < rsto.[order]
            and t.[Date] = @date
            ";
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlParameter tocityparam = new SqlParameter("@to_city", toCity);
                    SqlParameter fromcityparam = new SqlParameter("@from_city", fromCity);
                    SqlParameter dateparam = new SqlParameter("@date", date);
                    cmd.Parameters.Add(tocityparam);
                    cmd.Parameters.Add(fromcityparam);
                    cmd.Parameters.Add(dateparam);
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Columns.Add("Trip_ID", typeof(int));
                    dt.Columns.Add("Trip_Status");
                    dt.Columns.Add("Date", typeof(DateTime));
                    dt.Columns.Add("tocity");
                    dt.Columns.Add("from city");
                    dt.Columns.Add("Base_Fare", typeof(decimal));

                    while (reader.Read())
                    {
                        int tripId = (int)reader["Trip_ID"];
                        string tripStatus = (string)reader["Trip_Status"];
                        DateTime tripDate = (DateTime)reader["Date"];
                        decimal baseFare = (decimal)reader["Base_Fare"];
                        dt.Rows.Add(tripId, tripStatus, tripDate, toCity, fromCity, baseFare);
                    }
                    AvailableTripsTable.DataSource = dt;
                    if (!AvailableTripsTable.Columns.Contains("Book"))
                    {
                        DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                        btn.HeaderText = "Action";
                        btn.Name = "Book";
                        btn.Text = "Book";
                        btn.UseColumnTextForButtonValue = true;

                        AvailableTripsTable.Columns.Add(btn);
                    }
                    AvailableTripsTable.CellClick += AvailableTripsTable_action;

                }


            }
            catch (Exception ex){MessageBox.Show("Error: " + ex.Message);}

            }

        private void AvailableTripsTable_action(object sender, DataGridViewCellEventArgs e)
        {
            // ignore header clicks
            if (e.RowIndex < 0) return;

            // check if button column
            if (AvailableTripsTable.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
            {
                // get row data
                try
                {
                    int tripId = Convert.ToInt32(AvailableTripsTable.Rows[e.RowIndex].Cells["Trip_ID"].Value);
                    Receipt form = new Receipt(customer_id, tripId);

                    form.Show();
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }

                }
        }


    }

}
