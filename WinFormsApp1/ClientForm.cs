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

        // to clear data written after performing an operation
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
            // validation
            if (txt_FirstName.Text == "" || txt_Email.Text == "")
            {
                MessageBox.Show("Please fill required fields!");
                return;
            }

            if (!txt_phoneNumber.Text.All(char.IsDigit))
            {
                MessageBox.Show("Phone must contain only numbers!");
                return;
            }
            // Check for unique email
            if (IsEmailExists(txt_Email.Text))
            {
                MessageBox.Show("This email is already registered to another client.");
                return;
            }

            try
            {
                using (SqlConnection con = Db.GetConnection())
                {
                    con.Open();

                    // 1. Insert Client
                    string query = @"INSERT INTO Client (Fname, Lname, Email, Loyalty_points)
                             VALUES (@fname, @lname, @email, @points);
                             SELECT SCOPE_IDENTITY();";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@fname", txt_FirstName.Text);
                    cmd.Parameters.AddWithValue("@lname", txt_LastName.Text);
                    cmd.Parameters.AddWithValue("@email", txt_Email.Text);
                    cmd.Parameters.AddWithValue("@points", nud_LoyaltyPoints.Value);

                    object result = cmd.ExecuteScalar();

                    if (result == null)
                        throw new Exception("Failed to get Client ID");

                    int clientId = Convert.ToInt32(result);

                    // 2. Insert Phone
                    string phoneQuery = @"INSERT INTO Client_phone_numbers (Client_ID, Phone_number) 
                                  VALUES (@id, @phone)";

                    SqlCommand phoneCmd = new SqlCommand(phoneQuery, con);
                    phoneCmd.Parameters.AddWithValue("@id", clientId);
                    phoneCmd.Parameters.AddWithValue("@phone", txt_phoneNumber.Text);

                    phoneCmd.ExecuteNonQuery();

                    MessageBox.Show("Client Added Successfully!");

                    LoadClients();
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
        // Update data 
        private void btn_Update_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Select a client first!");
                return;
            }

            if (txt_FirstName.Text == "" || txt_Email.Text == "")
            {
                MessageBox.Show("Please fill required fields!");
                return;
            }

            if (!txt_phoneNumber.Text.All(char.IsDigit))
            {
                MessageBox.Show("Phone must contain only numbers!");
                return;
            }

            try
            {
                using (SqlConnection con = Db.GetConnection())
                {
                    con.Open();
                    //transaction is needed for consistensy
                    SqlTransaction transaction = con.BeginTransaction();

                    try
                    {
                        string query = @"UPDATE Client 
                                 SET Fname=@fname, Lname=@lname, Email=@email, Loyalty_points=@points
                                 WHERE Client_ID=@id";

                        SqlCommand cmd = new SqlCommand(query, con, transaction);

                        cmd.Parameters.AddWithValue("@fname", txt_FirstName.Text);
                        cmd.Parameters.AddWithValue("@lname", txt_LastName.Text);
                        cmd.Parameters.AddWithValue("@email", txt_Email.Text);
                        cmd.Parameters.AddWithValue("@points", nud_LoyaltyPoints.Value);
                        cmd.Parameters.AddWithValue("@id", selectedId);

                        cmd.ExecuteNonQuery();

                        string phoneQuery = @"UPDATE Client_phone_numbers 
                                      SET Phone_number=@phone 
                                      WHERE Client_ID=@id";

                        SqlCommand phoneCmd = new SqlCommand(phoneQuery, con, transaction);
                        phoneCmd.Parameters.AddWithValue("@phone", txt_phoneNumber.Text);
                        phoneCmd.Parameters.AddWithValue("@id", selectedId);

                        phoneCmd.ExecuteNonQuery();

                        transaction.Commit();

                        MessageBox.Show("Updated!");

                        LoadClients();
                        ClearFields();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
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

        // Delete
        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Select a client first!");
                return;
            }
            try
            {
                using (SqlConnection con = Db.GetConnection())
                {
                    con.Open();

                    SqlTransaction transaction = con.BeginTransaction();

                    try
                    {
                        string phoneQuery = "DELETE FROM Client_phone_numbers WHERE Client_ID=@id";
                        SqlCommand phoneCmd = new SqlCommand(phoneQuery, con, transaction);
                        phoneCmd.Parameters.AddWithValue("@id", selectedId);
                        phoneCmd.ExecuteNonQuery();

                        string query = "DELETE FROM Client WHERE Client_ID=@id";
                        SqlCommand cmd = new SqlCommand(query, con, transaction);
                        cmd.Parameters.AddWithValue("@id", selectedId);
                        cmd.ExecuteNonQuery();

                        transaction.Commit();

                        MessageBox.Show("Deleted!");

                        LoadClients();
                        ClearFields();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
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

        private void dataGridView_Clint_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {

        }
        private bool IsEmailExists(string email, int currentClientId = 0)
        {
            using (SqlConnection con = Db.GetConnection())
            {
                con.Open();
                // If currentClientId > 0, we exclude the current user (used for Updates)
                string query = "SELECT COUNT(*) FROM Client WHERE Email = @email AND Client_ID != @id";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@id", currentClientId);
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }
    }

}

