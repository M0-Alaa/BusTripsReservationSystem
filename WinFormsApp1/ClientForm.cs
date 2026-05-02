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
    public partial class ClientForm : Form
    {
        int selectedId = 0;
        public ClientForm()
        {
            InitializeComponent();
        }
        // creating grid for filling data
        private void dataGridView_Clint_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            selectedId = Convert.ToInt32(dataGridView_Clint.CurrentRow.Cells["Client_ID"].Value);

            txt_FirstName.Text = dataGridView_Clint.CurrentRow.Cells["Fname"].Value.ToString();
            txt_LastName.Text = dataGridView_Clint.CurrentRow.Cells["Lname"].Value.ToString();
            txt_Email.Text = dataGridView_Clint.CurrentRow.Cells["Email"].Value.ToString();
            txt_phoneNumber.Text = dataGridView_Clint.CurrentRow.Cells["Phone_number"].Value.ToString();
            nud_LoyaltyPoints.Text = dataGridView_Clint.CurrentRow.Cells["Loyalty_points"].Value.ToString();
        }

        // Load Data to grid
        void LoadClients()
        {
            using (SqlConnection con = Db.GetConnection())
            {
                con.Open();

                string query = @"SELECT c.Client_ID, c.Fname, c.Lname, c.Email, 
                                        c.Loyalty_points, p.Phone_number
                                 FROM Client c
                                 LEFT JOIN Client_phone_numbers p
                                 ON c.Client_ID = p.Client_ID";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView_Clint.DataSource = dt;
            }
        }

        //Load clints to grid
        private void ClientForm_Load(object sender, EventArgs e)
        {
            LoadClients();
        }

        // to clear data written
        void ClearFields()
        {
            txt_FirstName.Clear();
            txt_LastName.Clear();
            txt_Email.Clear();
            txt_phoneNumber.Clear();

            selectedId = 0;
        }

        // add client when Add button clicked
        private void btn_AddClint_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = Db.GetConnection())
            {
                con.Open();

                // 1- add the clint and return of the id
                string query = @"INSERT INTO Client (Fname, Lname, Email, Loyalty_points)
                         VALUES (@fname, @lname, @email, @points);
                         SELECT SCOPE_IDENTITY();";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@fname", txt_FirstName.Text);
                cmd.Parameters.AddWithValue("@lname", txt_LastName.Text);
                cmd.Parameters.AddWithValue("@email", txt_Email.Text);
                cmd.Parameters.AddWithValue("@points", nud_LoyaltyPoints.Text);

                int clientId = Convert.ToInt32(cmd.ExecuteScalar());

                // 2. add phone number  
                string phoneQuery = "INSERT INTO Client_phone_numbers (Client_ID, Phone_number) VALUES (@id, @phone)";

                SqlCommand phoneCmd = new SqlCommand(phoneQuery, con);
                phoneCmd.Parameters.AddWithValue("@id", clientId);
                phoneCmd.Parameters.AddWithValue("@phone", txt_phoneNumber.Text);

                phoneCmd.ExecuteNonQuery();

                MessageBox.Show("Client Added Successfully!");

                LoadClients();
                ClearFields();
            }

        }
        // Update data 
        private void btn_Update_Click(object sender, EventArgs e)
        {
            // must chose a row
            if (selectedId == 0)
            {
                MessageBox.Show("Select a client first!");
                return;
            }
            //must fill them
            if (txt_FirstName.Text == "" || txt_Email.Text == "")
            {
                MessageBox.Show("Please fill required fields!");
                return;
            }
            //updating
            using (SqlConnection con = Db.GetConnection())
            {
                con.Open();

                string query = @"UPDATE Client 
                                 SET Fname=@fname, Lname=@lname, Email=@email, Loyalty_points=@points
                                 WHERE Client_ID=@id";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@fname", txt_FirstName.Text);
                cmd.Parameters.AddWithValue("@lname", txt_LastName.Text);
                cmd.Parameters.AddWithValue("@email", txt_Email.Text);
                cmd.Parameters.AddWithValue("@points", nud_LoyaltyPoints.Text);
                cmd.Parameters.AddWithValue("@id", selectedId);

                cmd.ExecuteNonQuery();

                string phoneQuery = @"UPDATE Client_phone_numbers 
                                      SET Phone_number=@phone 
                                      WHERE Client_ID=@id";

                SqlCommand phoneCmd = new SqlCommand(phoneQuery, con);
                phoneCmd.Parameters.AddWithValue("@phone", txt_phoneNumber.Text);
                phoneCmd.Parameters.AddWithValue("@id", selectedId);

                phoneCmd.ExecuteNonQuery();

                MessageBox.Show("Updated!");

                LoadClients();
                ClearFields();
            }
        }

        // Delete
        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Select a client first!");
                return;
            }
            // box appeares to confirm detetion
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete?",
                "Confirm",
                MessageBoxButtons.YesNo
            );

            if (result != DialogResult.Yes)
                return;

            //deleting
            using (SqlConnection con = Db.GetConnection())
            {
                con.Open();

                string phoneQuery = "DELETE FROM Client_phone_numbers WHERE Client_ID=@id";
                SqlCommand phoneCmd = new SqlCommand(phoneQuery, con);
                phoneCmd.Parameters.AddWithValue("@id", selectedId);
                phoneCmd.ExecuteNonQuery();

                string query = "DELETE FROM Client WHERE Client_ID=@id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", selectedId);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Deleted!");

                LoadClients();
                ClearFields();
            }
        }
    }
}
