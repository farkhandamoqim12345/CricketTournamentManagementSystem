using System;
using System.Data;
using System.Windows.Forms;
using CricketTournamentManagementSystem.Database;
using CricketTournamentManagementSystem.Views;

namespace CricketTournamentManagementSystem
{
    public partial class ManageMatchesForm : Form
    {
        public ManageMatchesForm()
        {
            InitializeComponent();
        }

        private void ManageMatchesForm_Load(object sender, EventArgs e)
        {
            this.Text = "Manage Matches";
            LoadTeamsDropdown();
            LoadMatches();
        }

        private void LoadTeamsDropdown()
        {
            try
            {
                DbHelper db = new DbHelper();
                DataTable dt1 = db.GetData("SELECT TeamId, TeamName FROM Teams ORDER BY TeamName");
                cmbTeam1.DataSource = dt1;
                cmbTeam1.DisplayMember = "TeamName";
                cmbTeam1.ValueMember = "TeamId";
                cmbTeam1.SelectedIndex = -1;

                DataTable dt2 = db.GetData("SELECT TeamId, TeamName FROM Teams ORDER BY TeamName");
                cmbTeam2.DataSource = dt2;
                cmbTeam2.DisplayMember = "TeamName";
                cmbTeam2.ValueMember = "TeamId";
                cmbTeam2.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Teams load error: " + ex.Message);
            }
        }

        private void LoadMatches()
        {
            try
            {
                DbHelper db = new DbHelper();
                DataTable dt = db.GetData(@"
                    SELECT m.MatchId,
                           t1.TeamName                    AS [Team 1],
                           t2.TeamName                    AS [Team 2],
                           CONVERT(NVARCHAR,m.MatchDate,103) AS [Date],
                           m.Venue,
                           m.Status,
                           ISNULL(m.Team1Score,'—')       AS [Score 1],
                           ISNULL(m.Team2Score,'—')       AS [Score 2]
                    FROM Matches m
                    JOIN Teams t1 ON m.Team1Id = t1.TeamId
                    JOIN Teams t2 ON m.Team2Id = t2.TeamId
                    ORDER BY m.MatchDate DESC");

                gridMatches.DataSource = dt;

                if (gridMatches.Columns.Contains("MatchId"))
                    gridMatches.Columns["MatchId"].Visible = false;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Load error: " + ex.Message);
            }
        }

        private void btnSaveMatch_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbTeam1.SelectedIndex == -1 || cmbTeam2.SelectedIndex == -1)
                {
                    MessageBox.Show("Dono teams select karein!", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbTeam1.SelectedValue.ToString() == cmbTeam2.SelectedValue.ToString())
                {
                    MessageBox.Show("Aik hi team dono jagah nahi ho sakti!", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(txtVenue.Text.Trim()))
                {
                    MessageBox.Show("Venue likhein!", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int team1Id = Convert.ToInt32(cmbTeam1.SelectedValue);
                int team2Id = Convert.ToInt32(cmbTeam2.SelectedValue);
                string date = dtpMatchDate.Value.ToString("yyyy-MM-dd HH:mm");
                string venue = txtVenue.Text.Trim();

                DbHelper db = new DbHelper();

                db.ExecuteQuery($@"
                    INSERT INTO Matches (Team1Id, Team2Id, MatchDate, Venue, Status)
                    VALUES ({team1Id}, {team2Id}, '{date}', '{venue}', 'Scheduled')");

                db.ExecuteQuery($@"
                    IF NOT EXISTS (SELECT 1 FROM Standings WHERE TeamId = {team1Id})
                        INSERT INTO Standings (TeamId) VALUES ({team1Id})");

                db.ExecuteQuery($@"
                    IF NOT EXISTS (SELECT 1 FROM Standings WHERE TeamId = {team2Id})
                        INSERT INTO Standings (TeamId) VALUES ({team2Id})");

                MessageBox.Show("✅ Match schedule ho gaya!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtVenue.Clear();
                cmbTeam1.SelectedIndex = -1;
                cmbTeam2.SelectedIndex = -1;
                LoadMatches();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateResult_Click(object sender, EventArgs e)
        {
            if (gridMatches.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pehle match select karein!", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int matchId = Convert.ToInt32(gridMatches.SelectedRows[0].Cells["MatchId"].Value);

            UpdateResultForm resultForm = new UpdateResultForm(matchId);
            if (resultForm.ShowDialog() == DialogResult.OK)
                LoadMatches();
        }
    }
}