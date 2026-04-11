using System;
using System.Data;
using System.Windows.Forms;
using CricketTournamentManagementSystem.Database;
using CricketTournamentManagementSystem.Views;

namespace CricketTournamentManagementSystem.Views
{
    public partial class ManagePlayersForm : Form
    {
        public ManagePlayersForm()
        {
            InitializeComponent();
        }

        private void ManagePlayersForm_Load(object sender, EventArgs e)
        {
            this.Text = "Manage Players";
            LoadTeamsDropdown();
            LoadPlayers();
        }

        private void LoadTeamsDropdown()
        {
            try
            {
                DbHelper db = new DbHelper();
                DataTable dt = db.GetData("SELECT TeamId, TeamName FROM Teams ORDER BY TeamName");
                cmbTeam.DataSource = dt;
                cmbTeam.DisplayMember = "TeamName";
                cmbTeam.ValueMember = "TeamId";
                cmbTeam.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Dropdown error: " + ex.Message);
            }
        }

        private void LoadPlayers()
        {
            try
            {
                DbHelper db = new DbHelper();
                DataTable dt = db.GetData(@"
                    SELECT
                        p.PlayerId,
                        p.PlayerName                                       AS [Player Name],
                        p.Role,
                        p.BattingStyle                                     AS [Batting],
                        p.BowlingStyle                                     AS [Bowling],
                        CASE WHEN p.IsCaptain=1      THEN '👑' ELSE '' END AS [Captain],
                        CASE WHEN p.IsWicketKeeper=1 THEN '🧤' ELSE '' END AS [W.Keeper],
                        t.TeamName                                         AS [Team]
                    FROM Players p
                    LEFT JOIN Teams t ON p.TeamId = t.TeamId
                    ORDER BY p.PlayerId DESC");

                dataGridPlayers.DataSource = dt;

                if (dataGridPlayers.Columns.Contains("PlayerId"))
                    dataGridPlayers.Columns["PlayerId"].Visible = false;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Load error: " + ex.Message);
            }
        }

        private void btnSavePlayer_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtPlayerName.Text.Trim();
                string role = cmbRole.Text.Trim();
                string batting = cmbBatting.Text.Trim();
                string bowling = cmbBowling.Text.Trim();
                int captain = chkCaptain.Checked ? 1 : 0;
                int wk = chkWicketKeeper.Checked ? 1 : 0;

                if (string.IsNullOrEmpty(name) || cmbTeam.SelectedIndex == -1)
                {
                    MessageBox.Show("Player Name aur Team zaroori hain!", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int teamId = Convert.ToInt32(cmbTeam.SelectedValue);

                // Ek team mein sirf ek captain
                if (captain == 1)
                {
                    DbHelper db2 = new DbHelper();
                    DataTable chk = db2.GetData(
                        $"SELECT COUNT(*) FROM Players WHERE TeamId={teamId} AND IsCaptain=1");
                    if (Convert.ToInt32(chk.Rows[0][0]) > 0)
                    {
                        MessageBox.Show("Is team ka captain pehle se exist karta hai!",
                            "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // Ek team mein sirf ek wicket keeper
                if (wk == 1)
                {
                    DbHelper db2 = new DbHelper();
                    DataTable chk = db2.GetData(
                        $"SELECT COUNT(*) FROM Players WHERE TeamId={teamId} AND IsWicketKeeper=1");
                    if (Convert.ToInt32(chk.Rows[0][0]) > 0)
                    {
                        MessageBox.Show("Is team ka Wicket Keeper pehle se exist karta hai!",
                            "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                string query = $@"
                    INSERT INTO Players
                        (PlayerName, Role, BattingStyle, BowlingStyle, TeamId, IsCaptain, IsWicketKeeper)
                    VALUES
                        ('{name}', '{role}', '{batting}', '{bowling}',
                          {teamId}, {captain}, {wk})";

                DbHelper db = new DbHelper();
                db.ExecuteQuery(query);

                MessageBox.Show($"✅ {name} save ho gaye!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearForm();
                LoadPlayers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemovePlayer_Click(object sender, EventArgs e)
        {
            if (dataGridPlayers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pehle koi player select karein!", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string playerName = dataGridPlayers.SelectedRows[0].Cells["Player Name"].Value.ToString();
            int playerId = Convert.ToInt32(dataGridPlayers.SelectedRows[0].Cells["PlayerId"].Value);

            var confirm = MessageBox.Show(
                $"'{playerName}' ko delete karna chahte hain?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                DbHelper db = new DbHelper();
                db.ExecuteQuery($"DELETE FROM PlayerStats WHERE PlayerId = {playerId}");
                db.ExecuteQuery($"DELETE FROM Players    WHERE PlayerId = {playerId}");

                MessageBox.Show($"✅ '{playerName}' delete ho gaya!", "Deleted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPlayers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStats_Click(object sender, EventArgs e)
        {
            if (dataGridPlayers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pehle koi player select karein!", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int playerId = Convert.ToInt32(dataGridPlayers.SelectedRows[0].Cells["PlayerId"].Value);
            string playerName = dataGridPlayers.SelectedRows[0].Cells["Player Name"].Value.ToString();

            PlayerStatsForm statsForm = new PlayerStatsForm(playerId, playerName);
            statsForm.Show();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            txtPlayerName.Clear();
            cmbTeam.SelectedIndex = -1;
            cmbRole.SelectedIndex = -1;
            cmbBatting.SelectedIndex = -1;
            cmbBowling.SelectedIndex = -1;
            chkCaptain.Checked = false;
            chkWicketKeeper.Checked = false;
            txtPlayerName.Focus();
        }

        private void txtCoach_TextChanged(object sender, EventArgs e) { }
    }
}