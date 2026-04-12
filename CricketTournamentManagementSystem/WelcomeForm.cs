using System;
using System.Drawing;
using System.Windows.Forms;

namespace CricketTournamentManagementSystem
{
    public partial class WelcomeForm : Form
    {
        public WelcomeForm()
        {
            InitializeComponent();
        }

        private void WelcomeForm_Load(object sender, EventArgs e)
        {
            this.Text = "Cricket Tournament Manager";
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

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            new LoginForm().Show();
            this.Hide();
        }

        private void btnUser_Click(object sender, EventArgs e)
        {
            new UserDashboardForm().Show();
            this.Hide();
        }
    }
}