using System;
using System.Windows.Forms;
using CricketTournamentManagementSystem.Database;
using CricketTournamentManagementSystem.Views;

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
                lblError.Text = "⚠  Username aur Password likhein!";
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
                        new Form1().Show();
                    }
                    else
                    {
                        new UserDashboardForm().Show();
                    }
                    this.Hide();
                }
                else
                {
                    lblError.Text = "✗  Galat Username ya Password!";
                    lblError.Visible = true;
                    txtPassword.Clear();
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "✗  DB Error: " + ex.Message;
                lblError.Visible = true;
            }
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
                btnLogin_Click(sender, e);
        }
    }
}