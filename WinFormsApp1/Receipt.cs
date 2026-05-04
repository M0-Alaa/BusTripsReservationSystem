using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Receipt : Form
    {
        int customer_id; int Trip_id;
        public Receipt(int customer_id, int Trip_id)
        {
            InitializeComponent();
            num_seats_IN.TextChanged += seats_num_change;

            this.customer_id = customer_id;
            this.Trip_id = Trip_id;

        }

        private void Receipt_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void num_seats_IN_TextChanged(object sender, EventArgs e)
        {



        }

        private void seats_num_change(object sender, EventArgs e)
        {
           
            try
            {
                int number;
                if (!int.TryParse(num_seats_IN.Text, out number))
                {
                    MessageBox.Show("Please enter a valid number of seats.");
                }

                using (SqlConnection con = Db.GetConnection())
                {
                    con.Open();
                    string lp = "select Loyalty_points from Client where Client_ID = @client_ID";
                    SqlCommand cmd = new SqlCommand(lp, con);
                    cmd.Parameters.Add("@client_ID", SqlDbType.Int).Value = this.customer_id;
                    int loyalty_points = (int)cmd.ExecuteScalar();

                    string trip_price = "select Base_Fare from Trip where Trip_ID = @tripid";
                    SqlCommand cmd2 = new SqlCommand(trip_price, con);
                    cmd2.Parameters.Add("@tripid", SqlDbType.Int).Value = this.Trip_id;
                    decimal price = (decimal)cmd2.ExecuteScalar();
                    decimal total_price = price * number;
                    decimal discount_amount = loyalty_points / 10;
                    if (discount_amount > total_price) { 
                        discount_amount = total_price;
                    }
                    toal_amount.Text = (total_price).ToString();
                    discount.Text = (discount_amount).ToString();
                    final_pay.Text = (total_price - discount_amount).ToString();

                }
            }
            catch (Exception ex) { MessageBox.Show("Error" + ex.ToString()); }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try {
                using (SqlConnection con = Db.GetConnection())
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("select count(*) from Reserve_Trip where Trip_ID = @trpid", con);
                    cmd.Parameters.Add("@trpid", SqlDbType.Int).Value = this.Trip_id;
                    int c = (int)cmd.ExecuteScalar();
                    string totCapQuery = @"select b.Total_Capacity
                                        from Bus b, Trip t
                                        where b.Bus_ID =t.Bus_ID 
                                        and t.Trip_ID = @tripid";

                    SqlCommand totCap = new SqlCommand(totCapQuery,con);
                    totCap.Parameters.Add("@tripid", SqlDbType.Int).Value = this.Trip_id;
                    int total_capacity = (int)totCap.ExecuteScalar();
                    if (total_capacity >= c+ int.Parse(num_seats_IN.Text)) {
                        SqlCommand seatnumber = new SqlCommand("select max(Seat_Number) from Reserve_Trip where Trip_ID = @trpid", con);
                        seatnumber.Parameters.Add("@trpid", SqlDbType.Int).Value = this.Trip_id;
                        object n = seatnumber.ExecuteScalar();
                        int sn;
                        if (n == DBNull.Value || n == null) sn= 0;
                        else sn = (int)n;

                            
                        for (int i = 0; i < int.Parse(num_seats_IN.Text); i++)
                        {
                            string insertQuery = @"insert into Reserve_Trip values (@client_id, @trip_id , @seatNumber)";
                            SqlCommand insertCmd = new SqlCommand(insertQuery, con);
                            insertCmd.Parameters.Add("@client_id", SqlDbType.Int).Value = this.customer_id;
                            insertCmd.Parameters.Add("@trip_id", SqlDbType.Int).Value = this.Trip_id;
                            insertCmd.Parameters.Add("@seatNumber", SqlDbType.Int).Value = ++sn;
                           
                            insertCmd.ExecuteNonQuery();
                        }
                        SqlCommand ULP = new SqlCommand("update Client set Loyalty_points =  Loyalty_points - @discount  where Client_ID = @client", con);
                        ULP.Parameters.Add("@discount", SqlDbType.Decimal).Value = 10 * decimal.Parse(discount.Text) - 50 * int.Parse(num_seats_IN.Text);
                        ULP.Parameters.Add("@client", SqlDbType.Int).Value = this.customer_id;
                        ULP.ExecuteNonQuery();

                        this.Close();
                    }
                    else{
                        MessageBox.Show("number of seats isn't available");
                    }
                }
            }catch (Exception ex) {
                    MessageBox.Show("Error" + ex.ToString()) ;
                    Console.WriteLine(ex.Message);
               }


        }

        private void toal_amount_TextChanged(object sender, EventArgs e)
        {

        }
    }
}


