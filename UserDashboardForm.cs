using System;
using System.Data;
using System.Windows.Forms;
using CricketTournamentManagementSystem.Database;

namespace CricketTournamentManagementSystem
{
    public partial class UserDashboardForm : Form
    {
        public UserDashboardForm()
        {
            InitializeComponent();
        }

        private void UserDashboardForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = $"Welcome, {SessionManager.FullName}  |  Role: User";
            LoadStats();
            LoadTeams();
            LoadPlayers();
        }

        private void LoadStats()
        {
            try
            {
                DbHelper db = new DbHelper();
                lblTeamCount.Text = db.GetData("SELECT COUNT(*) FROM Teams").Rows[0][0].ToString();
                lblPlayerCount.Text = db.GetData("SELECT COUNT(*) FROM Players").Rows[0][0].ToString();
            }
            catch { }
        }

        private void LoadTeams()
        {
            try
            {
                DbHelper db = new DbHelper();
                DataTable dt = db.GetData("SELECT TeamName, Coach FROM Teams");
                gridTeams.DataSource = dt;
                gridTeams.Columns["TeamName"].HeaderText = "Team Name";
                gridTeams.Columns["Coach"].HeaderText = "Coach";
            }
            catch { }
        }

        private void LoadPlayers()
        {
            try
            {
                DbHelper db = new DbHelper();
                DataTable dt = db.GetData(
                    @"SELECT p.PlayerName, p.Role, p.BattingStyle, p.BowlingStyle, t.TeamName
                      FROM Players p LEFT JOIN Teams t ON p.TeamId = t.TeamId");
                gridPlayers.DataSource = dt;
                gridPlayers.Columns["PlayerName"].HeaderText = "Player";
                gridPlayers.Columns["Role"].HeaderText = "Role";
                gridPlayers.Columns["BattingStyle"].HeaderText = "Batting";
                gridPlayers.Columns["BowlingStyle"].HeaderText = "Bowling";
                gridPlayers.Columns["TeamName"].HeaderText = "Team";
            }
            catch { }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            SessionManager.Clear();
            LoginForm login = new LoginForm();
            login.Show();
            this.Close();
        }
    }
}