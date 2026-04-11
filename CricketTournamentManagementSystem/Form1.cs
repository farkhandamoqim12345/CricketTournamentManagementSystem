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
            this.Text = "Cricket Tournament Manager v1.0";
            lblWelcome.Text = $"Welcome, {SessionManager.FullName}  |  Administrator";
            lblTime.Text = DateTime.Now.ToString("hh:mm tt");
            timerClock.Start();
            UpdateStats();
            LoadRecentTeams();
            LoadRecentPlayers();
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            UpdateStats();
            LoadRecentTeams();
            LoadRecentPlayers();
        }

        private void timerClock_Tick(object sender, EventArgs e)
        {
            lblTime.Text = DateTime.Now.ToString("hh:mm tt");
        }

        private void UpdateStats()
        {
            try
            {
                DbHelper db = new DbHelper();
                lblTotalTeams.Text = db.GetData("SELECT COUNT(*) FROM Teams").Rows[0][0].ToString();
                lblTotalPlayers.Text = db.GetData("SELECT COUNT(*) FROM Players").Rows[0][0].ToString();
                lblTotalMatches.Text = db.GetData("SELECT COUNT(*) FROM Matches").Rows[0][0].ToString();
                lblLiveMatches.Text = db.GetData("SELECT COUNT(*) FROM Matches WHERE Status='Live'").Rows[0][0].ToString();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Stats error: " + ex.Message);
            }
        }

        private void LoadRecentTeams()
        {
            try
            {
                DbHelper db = new DbHelper();
                DataTable dt = db.GetData(
                    "SELECT TOP 5 TeamName AS Team, Coach FROM Teams ORDER BY TeamId DESC");
                gridRecentTeams.DataSource = dt;
            }
            catch { }
        }

        private void LoadRecentPlayers()
        {
            try
            {
                DbHelper db = new DbHelper();
                DataTable dt = db.GetData(@"
                    SELECT TOP 5 p.PlayerName AS Player, p.Role, t.TeamName AS Team
                    FROM Players p
                    LEFT JOIN Teams t ON p.TeamId = t.TeamId
                    ORDER BY p.PlayerId DESC");
                gridRecentPlayers.DataSource = dt;
            }
            catch { }
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            UpdateStats();
            LoadRecentTeams();
            LoadRecentPlayers();
        }

        private void btnTeams_Click(object sender, EventArgs e)
        {
            new ManageTeamsForm().Show();
        }

        private void btnPlayers_Click(object sender, EventArgs e)
        {
            new ManagePlayersForm().Show();
        }

        private void btnMatches_Click(object sender, EventArgs e)
        {
            new ManageMatchesForm().Show();
        }

        private void btnSchedule_Click(object sender, EventArgs e)
        {
            new ScheduleForm().Show();
        }

        private void btnStandings_Click(object sender, EventArgs e)
        {
            new StandingsForm().Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            SessionManager.Clear();
            new LoginForm().Show();
            this.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e) { }
    }
}