using CricketTournamentManagementSystem.Database;
using CricketTournamentManagementSystem.Views;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CricketTournamentManagementSystem
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            this.Text = "Cricket Tournament Manager - Login";
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "⚠  Username aur Password dono likhein!";
                lblError.Visible = true;
                return;
            }

            try
            {
                DbHelper db = new DbHelper();
                var (ok, role, fullName, userId) = db.CheckLogin(username, password);

                if (ok)
                {
                    SessionManager.UserId = userId;
                    SessionManager.Username = username;
                    SessionManager.FullName = fullName;
                    SessionManager.Role = role;

                    if (role == "admin")
                    {
                        Form1 dashboard = new Form1();
                        dashboard.Show();
                    }
                    else
                    {
                        UserDashboardForm userDash = new UserDashboardForm();
                        userDash.Show();
                    }
                    this.Hide();
                }
                else
                {
                    lblError.Text = "✗  Galat Username ya Password!";
                    lblError.Visible = true;
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "✗  Database se connect nahi ho saka!";
                lblError.Visible = true;
                Console.WriteLine(ex.Message);
            }
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
                btnLogin_Click(sender, e);
        }
    }
}


