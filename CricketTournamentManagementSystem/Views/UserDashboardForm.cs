using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CricketTournamentManagementSystem.Database;

namespace CricketTournamentManagementSystem
{
    public partial class UserDashboardForm : Form
    {
        private Image _bgImage;

        public UserDashboardForm()
        {
            InitializeComponent();
        }

        private void UserDashboardForm_Load(object sender, EventArgs e)
        {
            this.Text = "Cricket Tournament Manager — Viewer";
            try
            {
                string imgPath = @"C:\Users\fm\Downloads\pitch.jpeg";
                if (System.IO.File.Exists(imgPath))
                    _bgImage = Image.FromFile(imgPath);
            }
            catch { }
            LoadStats();
            LoadTeams();
            LoadPlayers();
            LoadSchedule();
            LoadStandings();
        }

        private void LoadStats()
        {
            try
            {
                DbHelper db = new DbHelper();
                lblTeamCount.Text = db.GetData("SELECT COUNT(*) FROM Teams").Rows[0][0].ToString();
                lblPlayerCount.Text = db.GetData("SELECT COUNT(*) FROM Players").Rows[0][0].ToString();
                lblMatchCount.Text = db.GetData("SELECT COUNT(*) FROM Matches").Rows[0][0].ToString();
            }
            catch { }
        }

        private void LoadTeams()
        {
            try
            {
                DbHelper db = new DbHelper();
                DataTable dt = db.GetData(@"
                    SELECT
                        t.TeamName        AS [Team Name],
                        t.Coach,
                        COUNT(p.PlayerId) AS [Total Players]
                    FROM Teams t
                    LEFT JOIN Players p ON p.TeamId = t.TeamId
                    GROUP BY t.TeamName, t.Coach
                    ORDER BY t.TeamName");
                gridTeams.DataSource = dt;
            }
            catch { }
        }

        private void LoadPlayers()
        {
            try
            {
                DbHelper db = new DbHelper();
                DataTable dt = db.GetData(@"
                    SELECT
                        p.PlayerName       AS [Player Name],
                        p.Role,
                        p.BattingStyle     AS [Batting Style],
                        p.BowlingStyle     AS [Bowling Style],
                        CASE WHEN p.IsCaptain=1      THEN 'Captain' ELSE '' END AS [Captain],
                        CASE WHEN p.IsWicketKeeper=1 THEN 'Yes'     ELSE '' END AS [Wicket Keeper],
                        t.TeamName         AS [Team]
                    FROM Players p
                    LEFT JOIN Teams t ON p.TeamId = t.TeamId
                    ORDER BY t.TeamName, p.PlayerName");
                gridPlayers.DataSource = dt;
            }
            catch { }
        }

        private void LoadSchedule()
        {
            try
            {
                DbHelper db = new DbHelper();
                DataTable dt = db.GetData(@"
                    SELECT
                        CONVERT(NVARCHAR, m.MatchDate, 106) AS [Date],
                        DATENAME(WEEKDAY, m.MatchDate)      AS [Day],
                        t1.TeamName                         AS [Team 1],
                        t2.TeamName                         AS [Team 2],
                        m.Venue,
                        m.Status,
                        ISNULL(m.Team1Score, 'Not Played')  AS [Score 1],
                        ISNULL(m.Team2Score, 'Not Played')  AS [Score 2]
                    FROM Matches m
                    JOIN Teams t1 ON m.Team1Id = t1.TeamId
                    JOIN Teams t2 ON m.Team2Id = t2.TeamId
                    ORDER BY m.MatchDate DESC");
                gridSchedule.DataSource = dt;

                foreach (DataGridViewRow row in gridSchedule.Rows)
                {
                    string status = row.Cells["Status"].Value?.ToString() ?? "";
                    if (status == "Completed")
                        row.DefaultCellStyle.BackColor = Color.FromArgb(210, 245, 220);
                    else if (status == "Live")
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 205);
                }
            }
            catch { }
        }

        private void LoadStandings()
        {
            try
            {
                DbHelper db = new DbHelper();
                DataTable dt = db.GetData(@"
                    SELECT
                        ROW_NUMBER() OVER (ORDER BY s.Points DESC, s.Won DESC) AS [Position],
                        t.TeamName AS [Team],
                        s.Played   AS [Played],
                        s.Won      AS [Won],
                        s.Lost     AS [Lost],
                        s.Points   AS [Points]
                    FROM Standings s
                    JOIN Teams t ON s.TeamId = t.TeamId
                    ORDER BY s.Points DESC, s.Won DESC");
                gridStandings.DataSource = dt;
            }
            catch { }
        }

        private void LoadPlayerStats(int playerId, string playerName)
        {
            try
            {
                DbHelper db = new DbHelper();
                DataTable dt = db.GetData(
                    $"SELECT * FROM PlayerStats WHERE PlayerId = {playerId}");

                lblStatsName.Text = playerName + " — Career Statistics";

                if (dt.Rows.Count > 0)
                {
                    lblStatsMatches.Text = dt.Rows[0]["Matches"].ToString();
                    lblStatsRuns.Text = dt.Rows[0]["Runs"].ToString();
                    lblStatsWickets.Text = dt.Rows[0]["Wickets"].ToString();
                    lblStatsCatches.Text = dt.Rows[0]["Catches"].ToString();
                    lblStatsHS.Text = dt.Rows[0]["HighScore"].ToString();
                    lblStatsBB.Text = dt.Rows[0]["BestBowling"].ToString();
                }
                else
                {
                    lblStatsMatches.Text = "0";
                    lblStatsRuns.Text = "0";
                    lblStatsWickets.Text = "0";
                    lblStatsCatches.Text = "0";
                    lblStatsHS.Text = "0";
                    lblStatsBB.Text = "0/0";
                }
                tabMain.SelectedTab = tabStats;
            }
            catch { }
        }

        private void gridPlayers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            try
            {
                string playerName =
                    gridPlayers.Rows[e.RowIndex].Cells["Player Name"].Value.ToString();
                DbHelper db = new DbHelper();
                DataTable dt = db.GetData(
                    $"SELECT PlayerId FROM Players WHERE PlayerName = '{playerName}'");
                if (dt.Rows.Count > 0)
                {
                    int playerId = Convert.ToInt32(dt.Rows[0]["PlayerId"]);
                    LoadPlayerStats(playerId, playerName);
                }
            }
            catch { }
        }

        private void panelBg_Paint(object sender, PaintEventArgs e)
        {
            if (_bgImage != null)
                e.Graphics.DrawImage(_bgImage, 0, 0, panelBg.Width, panelBg.Height);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new WelcomeForm().Show();
            this.Close();
        }
    }
}