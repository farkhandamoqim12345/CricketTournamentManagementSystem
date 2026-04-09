using System;
using System.Data;
using System.Windows.Forms;
using CricketTournamentManagementSystem.Database;
using CricketTournamentManagementSystem.Views;

namespace CricketTournamentManagementSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "Cricket Tournament Manager - Dashboard";
            UpdateDashboardStats();
        }

        private void UpdateDashboardStats()
        {
            try
            {
                DbHelper db = new DbHelper();

                // Teams count
                DataTable dtTeams = db.GetData("SELECT COUNT(*) FROM Teams");
                if (dtTeams != null && dtTeams.Rows.Count > 0)
                    lblTotalTeams.Text = dtTeams.Rows[0][0].ToString();

                // Players count
                DataTable dtPlayers = db.GetData("SELECT COUNT(*) FROM Players");
                if (dtPlayers != null && dtPlayers.Rows.Count > 0)
                    lblTotalPlayers.Text = dtPlayers.Rows[0][0].ToString();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Stats Error: " + ex.Message);
            }
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            UpdateDashboardStats();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                ManageTeamsForm teamsForm = new ManageTeamsForm();
                teamsForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                ManagePlayersForm playersForm = new ManagePlayersForm();
                playersForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e) { }

        private void label2_Click(object sender, EventArgs e) { }
    }
}