using System;
using System.Windows.Forms;
using CricketTournamentManagementSystem.Database;

namespace CricketTournamentManagementSystem
{
    public partial class UpdateResultForm : Form
    {
        private int _matchId;
        private System.Windows.Forms.TextBox txtScore1;
        private System.Windows.Forms.TextBox txtScore2;
        private System.Windows.Forms.ComboBox cmbWinner;
        private System.Windows.Forms.Button btnSave;

        public UpdateResultForm(int matchId)
        {
            _matchId = matchId;
            this.Text = "Update Match Result";
            this.Size = new System.Drawing.Size(420, 300);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.BackColor = System.Drawing.Color.FromArgb(245, 250, 247);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Controls.Add(new System.Windows.Forms.Label
            {
                Text = "Team 1 Score:",
                Location = new System.Drawing.Point(20, 28),
                AutoSize = true,
                Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(10, 50, 30)
            });

            Controls.Add(new System.Windows.Forms.Label
            {
                Text = "Team 2 Score:",
                Location = new System.Drawing.Point(20, 73),
                AutoSize = true,
                Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(10, 50, 30)
            });

            Controls.Add(new System.Windows.Forms.Label
            {
                Text = "Winner:",
                Location = new System.Drawing.Point(20, 118),
                AutoSize = true,
                Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(10, 50, 30)
            });

            txtScore1 = new System.Windows.Forms.TextBox
            {
                Location = new System.Drawing.Point(160, 24),
                Size = new System.Drawing.Size(220, 28),
                Font = new System.Drawing.Font("Segoe UI", 10F),
                BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle,
                PlaceholderText = "e.g. 145/6 (20 ov)"
            };
            Controls.Add(txtScore1);

            txtScore2 = new System.Windows.Forms.TextBox
            {
                Location = new System.Drawing.Point(160, 69),
                Size = new System.Drawing.Size(220, 28),
                Font = new System.Drawing.Font("Segoe UI", 10F),
                BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle,
                PlaceholderText = "e.g. 138/8 (20 ov)"
            };
            Controls.Add(txtScore2);

            cmbWinner = new System.Windows.Forms.ComboBox
            {
                Location = new System.Drawing.Point(160, 114),
                Size = new System.Drawing.Size(220, 28),
                Font = new System.Drawing.Font("Segoe UI", 10F),
                DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            };

            try
            {
                DbHelper db = new DbHelper();
                var dt = db.GetData($@"
                    SELECT t1.TeamId AS Id, t1.TeamName AS Name
                    FROM Teams t1
                    JOIN Matches m ON m.Team1Id = t1.TeamId
                    WHERE m.MatchId = {_matchId}
                    UNION
                    SELECT t2.TeamId, t2.TeamName
                    FROM Teams t2
                    JOIN Matches m ON m.Team2Id = t2.TeamId
                    WHERE m.MatchId = {_matchId}");

                cmbWinner.DataSource = dt;
                cmbWinner.DisplayMember = "Name";
                cmbWinner.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            Controls.Add(cmbWinner);

            btnSave = new System.Windows.Forms.Button
            {
                Text = "✅  Save Result",
                Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold),
                BackColor = System.Drawing.Color.FromArgb(10, 50, 30),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                Location = new System.Drawing.Point(160, 165),
                Size = new System.Drawing.Size(160, 42),
                Cursor = System.Windows.Forms.Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            Controls.Add(btnSave);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtScore1.Text.Trim()) ||
                    string.IsNullOrEmpty(txtScore2.Text.Trim()))
                {
                    MessageBox.Show("Dono scores likhein!", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbWinner.SelectedValue == null)
                {
                    MessageBox.Show("Winner select karein!", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string score1 = txtScore1.Text.Trim();
                string score2 = txtScore2.Text.Trim();
                int winnerId = Convert.ToInt32(cmbWinner.SelectedValue);

                DbHelper db = new DbHelper();

                db.ExecuteQuery($@"
                    UPDATE Matches SET
                        Team1Score = '{score1}',
                        Team2Score = '{score2}',
                        WinnerId   = {winnerId},
                        Status     = 'Completed'
                    WHERE MatchId  = {_matchId}");

                db.ExecuteQuery($@"
                    UPDATE Standings SET
                        Played = Played + 1,
                        Won    = Won    + 1,
                        Points = Points + 2
                    WHERE TeamId   = {winnerId}");

                db.ExecuteQuery($@"
                    UPDATE Standings SET
                        Played = Played + 1,
                        Lost   = Lost   + 1
                    WHERE TeamId IN (
                        SELECT Team1Id FROM Matches WHERE MatchId = {_matchId}
                        UNION
                        SELECT Team2Id FROM Matches WHERE MatchId = {_matchId}
                    ) AND TeamId != {winnerId}");

                MessageBox.Show("✅ Result save ho gaya!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = System.Windows.Forms.DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}