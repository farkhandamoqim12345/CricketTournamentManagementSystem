using System;
using System.Data;
using System.Windows.Forms;
using CricketTournamentManagementSystem.Database;

namespace CricketTournamentManagementSystem
{
    public partial class ManageTeamsForm : Form
    {
        public ManageTeamsForm()
        {
            InitializeComponent();
        }

        private void ManageTeamsForm_Load(object sender, EventArgs e)
        {
            this.Text = "Manage Teams";
            LoadTeams();
        }

        private void LoadTeams()
        {
            try
            {
                DbHelper db = new DbHelper();
                DataTable dt = db.GetData(
                    "SELECT TeamId, TeamName AS [Team Name], Coach FROM Teams ORDER BY TeamId DESC");
                dataGridTeams.DataSource = dt;

                if (dataGridTeams.Columns.Contains("TeamId"))
                    dataGridTeams.Columns["TeamId"].Visible = false;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Load error: " + ex.Message);
            }
        }

        private void btnSaveTeam_Click(object sender, EventArgs e)
        {
            try
            {
                string teamName = txtTeamName.Text.Trim();
                string coachName = txtCoach.Text.Trim();

                if (string.IsNullOrEmpty(teamName) || string.IsNullOrEmpty(coachName))
                {
                    MessageBox.Show("Team Name aur Coach dono likhein!", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DbHelper db = new DbHelper();
                string query = $"INSERT INTO Teams (TeamName, Coach) VALUES ('{teamName}', '{coachName}')";
                db.ExecuteQuery(query);

                MessageBox.Show($"✅ {teamName} save ho gayi!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtTeamName.Clear();
                txtCoach.Clear();
                txtTeamName.Focus();
                LoadTeams();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemoveTeam_Click(object sender, EventArgs e)
        {
            if (dataGridTeams.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pehle koi team select karein!", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string teamName = dataGridTeams.SelectedRows[0].Cells["Team Name"].Value.ToString();
            int teamId = Convert.ToInt32(dataGridTeams.SelectedRows[0].Cells["TeamId"].Value);

            var confirm = MessageBox.Show(
                $"'{teamName}' ko delete karna chahte hain?\nIs team ke sare players bhi delete ho jayenge!",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                DbHelper db = new DbHelper();
                db.ExecuteQuery($"DELETE FROM Standings WHERE TeamId = {teamId}");
                db.ExecuteQuery($"DELETE FROM Players  WHERE TeamId = {teamId}");
                db.ExecuteQuery($"DELETE FROM Matches  WHERE Team1Id = {teamId} OR Team2Id = {teamId}");
                db.ExecuteQuery($"DELETE FROM Teams    WHERE TeamId = {teamId}");

                MessageBox.Show($"✅ '{teamName}' delete ho gayi!", "Deleted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadTeams();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtCoach_TextChanged(object sender, EventArgs e) { }
    }
}