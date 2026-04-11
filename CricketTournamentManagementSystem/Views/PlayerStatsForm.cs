using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CricketTournamentManagementSystem.Database;

namespace CricketTournamentManagementSystem.Views
{
    public class PlayerStatsForm : Form
    {
        private int _playerId;
        private string _playerName;

        private System.Windows.Forms.NumericUpDown nudMatches;
        private System.Windows.Forms.NumericUpDown nudRuns;
        private System.Windows.Forms.NumericUpDown nudWickets;
        private System.Windows.Forms.NumericUpDown nudCatches;
        private System.Windows.Forms.NumericUpDown nudHighScore;
        private System.Windows.Forms.TextBox txtBestBowling;
        private System.Windows.Forms.Panel panelGraph;

        public PlayerStatsForm(int playerId, string playerName)
        {
            _playerId = playerId;
            _playerName = playerName;

            this.Text = $"Player Stats — {playerName}";
            this.Size = new Size(700, 560);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 250, 247);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            BuildUI();
            LoadStats();
        }

        private void BuildUI()
        {
            // Header
            var panelTop = new Panel
            {
                BackColor = Color.FromArgb(10, 50, 30),
                Dock = DockStyle.Top,
                Height = 50
            };
            var lblTitle = new Label
            {
                Text = $"📊  {_playerName} — Career Stats",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 12),
                AutoSize = true
            };
            panelTop.Controls.Add(lblTitle);
            Controls.Add(panelTop);

            // Input panel
            var panelInput = new Panel
            {
                Location = new Point(15, 65),
                Size = new Size(655, 155),
                BackColor = Color.White
            };

            Label MakeLbl(string t, int x, int y) => new Label
            {
                Text = t,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(10, 50, 30),
                Location = new Point(x, y),
                AutoSize = true
            };

            System.Windows.Forms.NumericUpDown MakeNud(int x, int y) =>
                new System.Windows.Forms.NumericUpDown
                {
                    Location = new Point(x, y),
                    Size = new Size(90, 28),
                    Font = new Font("Segoe UI", 10F),
                    Minimum = 0,
                    Maximum = 9999,
                    BorderStyle = BorderStyle.FixedSingle
                };

            panelInput.Controls.Add(MakeLbl("Matches :", 10, 15));
            nudMatches = MakeNud(120, 11); panelInput.Controls.Add(nudMatches);

            panelInput.Controls.Add(MakeLbl("Runs :", 240, 15));
            nudRuns = MakeNud(320, 11); panelInput.Controls.Add(nudRuns);

            panelInput.Controls.Add(MakeLbl("Wickets :", 455, 15));
            nudWickets = MakeNud(545, 11); panelInput.Controls.Add(nudWickets);

            panelInput.Controls.Add(MakeLbl("Catches :", 10, 62));
            nudCatches = MakeNud(120, 58); panelInput.Controls.Add(nudCatches);

            panelInput.Controls.Add(MakeLbl("High Score :", 240, 62));
            nudHighScore = MakeNud(360, 58); panelInput.Controls.Add(nudHighScore);

            panelInput.Controls.Add(MakeLbl("Best Bowling :", 10, 108));
            txtBestBowling = new TextBox
            {
                Location = new Point(150, 104),
                Size = new Size(100, 28),
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "e.g. 5/20"
            };
            panelInput.Controls.Add(txtBestBowling);

            Controls.Add(panelInput);

            // Save button
            var btnSave = new Button
            {
                Text = "💾  Save Stats",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.FromArgb(10, 50, 30),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(15, 232),
                Size = new Size(145, 38),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            Controls.Add(btnSave);

            // Graph heading
            var lblGraph = new Label
            {
                Text = "📈  Stats Graph",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(10, 50, 30),
                Location = new Point(15, 285),
                AutoSize = true
            };
            Controls.Add(lblGraph);

            // Graph panel
            panelGraph = new Panel
            {
                Location = new Point(15, 312),
                Size = new Size(655, 190),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            panelGraph.Paint += PanelGraph_Paint;
            Controls.Add(panelGraph);
        }

        private void LoadStats()
        {
            try
            {
                DbHelper db = new DbHelper();
                DataTable dt = db.GetData(
                    $"SELECT * FROM PlayerStats WHERE PlayerId = {_playerId}");

                if (dt.Rows.Count > 0)
                {
                    nudMatches.Value = Convert.ToDecimal(dt.Rows[0]["Matches"]);
                    nudRuns.Value = Convert.ToDecimal(dt.Rows[0]["Runs"]);
                    nudWickets.Value = Convert.ToDecimal(dt.Rows[0]["Wickets"]);
                    nudCatches.Value = Convert.ToDecimal(dt.Rows[0]["Catches"]);
                    nudHighScore.Value = Convert.ToDecimal(dt.Rows[0]["HighScore"]);
                    txtBestBowling.Text = dt.Rows[0]["BestBowling"].ToString();
                }

                panelGraph.Invalidate();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Load error: " + ex.Message);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                DbHelper db = new DbHelper();
                DataTable dt = db.GetData(
                    $"SELECT COUNT(*) FROM PlayerStats WHERE PlayerId = {_playerId}");
                bool exists = Convert.ToInt32(dt.Rows[0][0]) > 0;

                string bestBowling = txtBestBowling.Text.Trim();
                if (string.IsNullOrEmpty(bestBowling)) bestBowling = "0/0";

                if (exists)
                {
                    db.ExecuteQuery($@"
                        UPDATE PlayerStats SET
                            Matches     = {nudMatches.Value},
                            Runs        = {nudRuns.Value},
                            Wickets     = {nudWickets.Value},
                            Catches     = {nudCatches.Value},
                            HighScore   = {nudHighScore.Value},
                            BestBowling = '{bestBowling}',
                            UpdatedAt   = GETDATE()
                        WHERE PlayerId  = {_playerId}");
                }
                else
                {
                    db.ExecuteQuery($@"
                        INSERT INTO PlayerStats
                            (PlayerId, Matches, Runs, Wickets, Catches, HighScore, BestBowling)
                        VALUES
                            ({_playerId}, {nudMatches.Value}, {nudRuns.Value},
                             {nudWickets.Value}, {nudCatches.Value},
                             {nudHighScore.Value}, '{bestBowling}')");
                }

                MessageBox.Show("✅ Stats save ho gayi!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                panelGraph.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PanelGraph_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);

            int[] values = {
                (int)nudMatches.Value,
                (int)nudRuns.Value,
                (int)nudWickets.Value,
                (int)nudCatches.Value,
                (int)nudHighScore.Value
            };
            string[] labels = { "Matches", "Runs", "Wickets", "Catches", "High Score" };
            Color[] colors = {
                Color.FromArgb(10,  100, 60),
                Color.FromArgb(30,  150, 220),
                Color.FromArgb(220, 60,  60),
                Color.FromArgb(220, 160, 20),
                Color.FromArgb(100, 60,  180)
            };

            int maxVal = 1;
            foreach (int v in values)
                if (v > maxVal) maxVal = v;

            int barW = 85;
            int gap = 28;
            int startX = 30;
            int maxH = 130;
            int baseY = 155;
            Font fnt = new Font("Segoe UI", 8F, FontStyle.Bold);
            Font fntVal = new Font("Segoe UI", 9F, FontStyle.Bold);

            for (int i = 0; i < values.Length; i++)
            {
                int barH = maxVal > 0 ? (int)((double)values[i] / maxVal * maxH) : 2;
                int x = startX + i * (barW + gap);
                int y = baseY - barH;

                // Bar
                using (var brush = new SolidBrush(colors[i]))
                    g.FillRectangle(brush, x, y, barW, barH);

                // Value on top of bar
                g.DrawString(values[i].ToString(), fntVal,
                    Brushes.Black,
                    new RectangleF(x, y - 22, barW, 20),
                    new StringFormat { Alignment = StringAlignment.Center });

                // Label below bar
                g.DrawString(labels[i], fnt,
                    new SolidBrush(Color.FromArgb(80, 80, 80)),
                    new RectangleF(x, baseY + 6, barW, 25),
                    new StringFormat { Alignment = StringAlignment.Center });
            }

            // Base line
            using (var pen = new Pen(Color.FromArgb(180, 180, 180), 1.5f))
                g.DrawLine(pen, 20, baseY, 630, baseY);

            fnt.Dispose();
            fntVal.Dispose();
        }
    }
}