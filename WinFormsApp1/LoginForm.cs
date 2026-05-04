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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

            txtPassword.UseSystemPasswordChar = true;

            lblMessage.Text = "";
        }

        private void ShowMessage(string message, Color color)
        {
            lblMessage.Text = message;
            lblMessage.ForeColor = color;
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Clear old message and old session
            ShowMessage("", Color.Red);
            UserSession.Clear();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ShowMessage("Please enter both username/email and password.", Color.Red);
                return;
            }

            btnLogin.Enabled = false;
            btnLogin.Text = "Logging in...";

            string query = @"
        SELECT a.Role, a.Client_ID
        FROM AppUser a
        LEFT JOIN Client c ON a.Client_ID = c.Client_ID
        WHERE (a.Username = @username OR c.Email = @username)
          AND a.PasswordHash = @password;
            ";

            try
            {
                using SqlConnection conn = Db.GetConnection();
                using SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);

                await conn.OpenAsync();

                using SqlDataReader reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    string role = reader["Role"].ToString() ?? "Unknown";

                    if (role == "Client")
                    {
                        if (reader["Client_ID"] == DBNull.Value)
                        {
                            ShowMessage("Login failed: this client account is not linked to a client profile.", Color.Red);
                            return;
                        }

                        UserSession.CurrentClientId = Convert.ToInt32(reader["Client_ID"]);

                        ShowMessage(
                            $"Login successful. Current Client ID: {UserSession.CurrentClientId}",
                            Color.Green
                        );

                        // Later you can open your client dashboard here
                        // ClientDashboard dashboard = new ClientDashboard();
                        // dashboard.Show();
                        // this.Hide();
                    }
                    else if (role == "Admin")
                    {
                        UserSession.Clear();

                        ShowMessage(
                            "Admin login successful.",
                            Color.Green
                        );

                        AdminDashboard dashboard = new AdminDashboard(this);
                        dashboard.Show();
                        this.Hide();
                    }
                    else
                    {
                        ShowMessage("Login failed: unknown user role.", Color.Red);
                    }
                }
                else
                {
                    UserSession.Clear();
                    ShowMessage("Invalid username/email or password.", Color.Red);
                }
            }
            catch (SqlException ex)
            {
                UserSession.Clear();
                ShowMessage("Database error: " + ex.Message, Color.Red);
            }
            catch (Exception ex)
            {
                UserSession.Clear();
                ShowMessage("Unexpected error: " + ex.Message, Color.Red);
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "Login";
                txtUsername.Clear();
                txtPassword.Clear();

            }
        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            CreateAccountForm createAccountForm = new CreateAccountForm();
            createAccountForm.ShowDialog();
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}