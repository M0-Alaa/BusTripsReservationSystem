using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Transactions;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class CreateAccountForm : Form
    {
        public CreateAccountForm()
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

        private async void btnCreateAccount_Click(object sender, EventArgs e)
        {
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhoneNumber.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            ShowMessage("", Color.Red);

            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ShowMessage("Please fill in all fields.", Color.Red);
                return;
            }

            if (!IsValidPhone(phone))
            {
                ShowMessage("Please enter a valid phone number.", Color.Red);
                return;
            }

            btnCreateAccount.Enabled = false;
            using SqlConnection conn = Db.GetConnection();
            await conn.OpenAsync();

            SqlTransaction transaction = conn.BeginTransaction();
            try 
            { 
                SqlCommand checkUsername = new SqlCommand("SELECT COUNT(*) FROM AppUser WHERE Username = @Username", conn, transaction);
                checkUsername.Parameters.AddWithValue("@Username", username);

                int userCount = (int)await checkUsername.ExecuteScalarAsync();

                if (userCount > 0)
                {
                    transaction.Rollback();
                    ShowMessage("Username already exists. Please choose a different username.", Color.Red);
                    return;
                }

                SqlCommand checkEmail = new SqlCommand("SELECT COUNT(*) FROM Client WHERE Email = @Email", conn, transaction);
                checkEmail.Parameters.AddWithValue("@Email", email);

                int emailCount = (int)await checkEmail.ExecuteScalarAsync();

                if (emailCount > 0)
                {
                    transaction.Rollback();
                    ShowMessage("Email already exists. Please use a different email.", Color.Red);
                    return;
                }

                SqlCommand insertClient = new SqlCommand(
                    "INSERT INTO Client (Fname, Lname, Email) OUTPUT INSERTED.Client_ID VALUES (@FirstName, @LastName, @Email)", conn, transaction);
                insertClient.Parameters.AddWithValue("@FirstName", firstName);
                insertClient.Parameters.AddWithValue("@LastName", lastName);
                insertClient.Parameters.AddWithValue("@Email", email);

                int clientId = (int)await insertClient.ExecuteScalarAsync();

                SqlCommand insertPhone = new SqlCommand(
                    "INSERT INTO Client_phone_numbers (Client_ID, Phone_number) VALUES (@ClientID, @PhoneNumber)", conn, transaction);
                insertPhone.Parameters.AddWithValue("@ClientID", clientId);
                insertPhone.Parameters.AddWithValue("@PhoneNumber", phone);

                await insertPhone.ExecuteNonQueryAsync();

                SqlCommand insertUser = new SqlCommand(
                    "INSERT INTO AppUser (Username, PasswordHash, Role, Client_ID) VALUES (@Username, @PasswordHash, 'Client', @Client_ID)", conn, transaction);
                insertUser.Parameters.AddWithValue("@Username", username);
                insertUser.Parameters.AddWithValue("@PasswordHash", password);
                insertUser.Parameters.AddWithValue("@Client_ID", clientId);

                await insertUser.ExecuteNonQueryAsync();

                transaction.Commit();

                MessageBox.Show("Account created successfully!");
                this.Close();
            }
            catch (DbException ex)
            {
                transaction.Rollback();
                ShowMessage("An error occurred while creating the account. Please try again.", Color.Red);
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                ShowMessage("An unexpected error occurred. Please try again.", Color.Red);
                Console.WriteLine(ex.Message);
            }
            finally
            {
                btnCreateAccount.Enabled = true;
            }
        }
        private bool IsValidPhone(string phone)
        {
            // Allows digits, spaces, +, -, and parentheses
            if (!Regex.IsMatch(phone, @"^\+?[0-9\s\-\(\)]{7,20}$"))
                return false;
            int digitCount = phone.Count(char.IsDigit);
            return digitCount >= 7 && digitCount <= 15;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
