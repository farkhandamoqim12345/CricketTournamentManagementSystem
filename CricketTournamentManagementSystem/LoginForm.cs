using System;
using System.Drawing;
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
            this.Text = "Admin Login — Cricket Tournament Manager";
            try
            {
                string imgPath = @"C:\Users\fm\Downloads\stadium.jpeg";
                if (System.IO.File.Exists(imgPath))
                {
                    this.BackgroundImage = Image.FromFile(imgPath);
                    this.BackgroundImageLayout = ImageLayout.Stretch;
                }
            }
            catch { }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "⚠  Please enter Username and Password!";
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
                        new Form1().Show();
                    else
                        new UserDashboardForm().Show();

                    this.Hide();
                }
                else
                {
                    lblError.Text = "✗  Invalid Username or Password!";
                    lblError.Visible = true;
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "✗  Database connection failed!";
                lblError.Visible = true;
                Console.WriteLine(ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new WelcomeForm().Show();
            this.Close();
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
                btnLogin_Click(sender, e);
        }
    }
}