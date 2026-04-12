namespace CricketTournamentManagementSystem
{
    partial class UserDashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelTop = new System.Windows.Forms.Panel();
            panelStats = new System.Windows.Forms.Panel();
            tabMain = new System.Windows.Forms.TabControl();
            tabTeams = new System.Windows.Forms.TabPage();
            tabPlayers = new System.Windows.Forms.TabPage();
            tabSchedule = new System.Windows.Forms.TabPage();
            tabStats = new System.Windows.Forms.TabPage();
            tabStandings = new System.Windows.Forms.TabPage();
            gridTeams = new System.Windows.Forms.DataGridView();
            gridPlayers = new System.Windows.Forms.DataGridView();
            gridSchedule = new System.Windows.Forms.DataGridView();
            gridStandings = new System.Windows.Forms.DataGridView();
            lblTeamCount = new System.Windows.Forms.Label();
            lblPlayerCount = new System.Windows.Forms.Label();
            lblMatchCount = new System.Windows.Forms.Label();
            lblStatsName = new System.Windows.Forms.Label();
            lblStatsMatches = new System.Windows.Forms.Label();
            lblStatsRuns = new System.Windows.Forms.Label();
            lblStatsWickets = new System.Windows.Forms.Label();
            lblStatsCatches = new System.Windows.Forms.Label();
            lblStatsHS = new System.Windows.Forms.Label();
            lblStatsBB = new System.Windows.Forms.Label();
            btnBack = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)gridTeams).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridPlayers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridSchedule).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridStandings).BeginInit();
            panelTop.SuspendLayout();
            panelStats.SuspendLayout();
            tabMain.SuspendLayout();
            SuspendLayout();

            // ── TOP PANEL ─────────────────────────────────────────────────
            panelTop.BackColor = System.Drawing.Color.FromArgb(8, 35, 18);
            panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            panelTop.Height = 65;

            var lblLogo = new System.Windows.Forms.Label
            {
                Text = "Cricket Tournament Manager",
                Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.White,
                Location = new System.Drawing.Point(20, 8),
                AutoSize = true
            };
            panelTop.Controls.Add(lblLogo);

            var lblMode = new System.Windows.Forms.Label
            {
                Text = "Viewer Mode  —  Read Only Access",
                Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic),
                ForeColor = System.Drawing.Color.FromArgb(100, 220, 140),
                Location = new System.Drawing.Point(22, 40),
                AutoSize = true
            };
            panelTop.Controls.Add(lblMode);

            btnBack.Text = "Home";
            btnBack.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnBack.BackColor = System.Drawing.Color.FromArgb(20, 140, 70);
            btnBack.ForeColor = System.Drawing.Color.White;
            btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatAppearance.MouseOverBackColor =
                System.Drawing.Color.FromArgb(30, 180, 90);
            btnBack.Location = new System.Drawing.Point(995, 15);
            btnBack.Size = new System.Drawing.Size(90, 36);
            btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            btnBack.Click += btnBack_Click;
            panelTop.Controls.Add(btnBack);

            // ── STATS PANEL ───────────────────────────────────────────────
            panelStats.BackColor = System.Drawing.Color.FromArgb(12, 50, 25);
            panelStats.Dock = System.Windows.Forms.DockStyle.Top;
            panelStats.Height = 110;

            // Stat card helper
            System.Windows.Forms.Panel MakeStatCard(
                string icon, string title,
                System.Windows.Forms.Label numLbl,
                System.Drawing.Color numColor, int x)
            {
                var card = new System.Windows.Forms.Panel
                {
                    BackColor = System.Drawing.Color.FromArgb(20, 75, 38),
                    Location = new System.Drawing.Point(x, 15),
                    Size = new System.Drawing.Size(220, 80)
                };

                // Left colored stripe
                var stripe = new System.Windows.Forms.Label
                {
                    BackColor = numColor,
                    Location = new System.Drawing.Point(0, 0),
                    Size = new System.Drawing.Size(5, 80)
                };

                var lblIco = new System.Windows.Forms.Label
                {
                    Text = icon,
                    Font = new System.Drawing.Font("Segoe UI", 24F),
                    Location = new System.Drawing.Point(15, 12),
                    AutoSize = true
                };

                var lblT = new System.Windows.Forms.Label
                {
                    Text = title,
                    Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold),
                    ForeColor = System.Drawing.Color.FromArgb(180, 220, 195),
                    Location = new System.Drawing.Point(65, 14),
                    AutoSize = true
                };

                numLbl.Text = "0";
                numLbl.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
                numLbl.ForeColor = numColor;
                numLbl.Location = new System.Drawing.Point(65, 36);
                numLbl.AutoSize = true;

                card.Controls.Add(stripe);
                card.Controls.Add(lblIco);
                card.Controls.Add(lblT);
                card.Controls.Add(numLbl);
                return card;
            }

            var brightGreen = System.Drawing.Color.FromArgb(80, 230, 130);
            var brightBlue = System.Drawing.Color.FromArgb(80, 180, 255);
            var brightYellow = System.Drawing.Color.FromArgb(255, 215, 60);

            panelStats.Controls.Add(MakeStatCard("🏏", "Total Teams", lblTeamCount, brightGreen, 20));
            panelStats.Controls.Add(MakeStatCard("👤", "Total Players", lblPlayerCount, brightBlue, 260));
            panelStats.Controls.Add(MakeStatCard("📋", "Total Matches", lblMatchCount, brightYellow, 500));

            var lblHint = new System.Windows.Forms.Label
            {
                Text = "Tip: Double-click any player to view their career statistics",
                Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic),
                ForeColor = System.Drawing.Color.FromArgb(120, 190, 150),
                Location = new System.Drawing.Point(740, 42),
                Size = new System.Drawing.Size(340, 20)
            };
            panelStats.Controls.Add(lblHint);

            // ── GRID STYLE HELPER ─────────────────────────────────────────
            void StyleGrid(System.Windows.Forms.DataGridView g)
            {
                g.ReadOnly = true;
                g.AllowUserToAddRows = false;
                g.RowHeadersVisible = false;
                g.BackgroundColor = System.Drawing.Color.FromArgb(248, 253, 250);
                g.BorderStyle = System.Windows.Forms.BorderStyle.None;
                g.AutoSizeColumnsMode =
                    System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
                g.Font = new System.Drawing.Font("Segoe UI", 10F);
                g.RowTemplate.Height = 38;
                g.GridColor = System.Drawing.Color.FromArgb(215, 238, 224);
                g.CellBorderStyle =
                    System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
                g.ColumnHeadersDefaultCellStyle.BackColor =
                    System.Drawing.Color.FromArgb(8, 50, 25);
                g.ColumnHeadersDefaultCellStyle.ForeColor =
                    System.Drawing.Color.White;
                g.ColumnHeadersDefaultCellStyle.Font =
                    new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
                g.ColumnHeadersDefaultCellStyle.Padding =
                    new System.Windows.Forms.Padding(10, 0, 0, 0);
                g.ColumnHeadersHeightSizeMode =
                    System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                g.ColumnHeadersHeight = 42;
                g.DefaultCellStyle.Padding =
                    new System.Windows.Forms.Padding(10, 0, 0, 0);
                g.AlternatingRowsDefaultCellStyle.BackColor =
                    System.Drawing.Color.FromArgb(232, 248, 238);
                g.SelectionMode =
                    System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
                g.DefaultCellStyle.SelectionBackColor =
                    System.Drawing.Color.FromArgb(160, 220, 185);
                g.DefaultCellStyle.SelectionForeColor =
                    System.Drawing.Color.FromArgb(5, 40, 15);
                g.Dock = System.Windows.Forms.DockStyle.Fill;
            }

            StyleGrid(gridTeams);
            StyleGrid(gridPlayers);
            StyleGrid(gridSchedule);
            StyleGrid(gridStandings);
            gridPlayers.CellDoubleClick += gridPlayers_CellDoubleClick;

            // ── TEAMS TAB ─────────────────────────────────────────────────
            tabTeams.Text = "   Teams   ";
            tabTeams.BackColor = System.Drawing.Color.FromArgb(248, 253, 250);
            tabTeams.Controls.Add(gridTeams);

            // ── PLAYERS TAB ───────────────────────────────────────────────
            tabPlayers.Text = "   Players   ";
            tabPlayers.BackColor = System.Drawing.Color.FromArgb(248, 253, 250);
            tabPlayers.Controls.Add(gridPlayers);

            // ── SCHEDULE TAB ──────────────────────────────────────────────
            tabSchedule.Text = "   Schedule & Results   ";
            tabSchedule.BackColor = System.Drawing.Color.FromArgb(248, 253, 250);
            tabSchedule.Controls.Add(gridSchedule);

            // ── STATS TAB ─────────────────────────────────────────────────
            tabStats.Text = "   Player Stats   ";
            tabStats.BackColor = System.Drawing.Color.FromArgb(242, 252, 246);
            tabStats.Padding = new System.Windows.Forms.Padding(25);

            // Stats heading panel
            var panelStatsHead = new System.Windows.Forms.Panel
            {
                BackColor = System.Drawing.Color.FromArgb(8, 50, 25),
                Location = new System.Drawing.Point(25, 25),
                Size = new System.Drawing.Size(1040, 55)
            };

            lblStatsName.Text = "Select a player from the Players tab to view statistics";
            lblStatsName.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            lblStatsName.ForeColor = System.Drawing.Color.White;
            lblStatsName.Location = new System.Drawing.Point(20, 14);
            lblStatsName.Size = new System.Drawing.Size(900, 30);
            panelStatsHead.Controls.Add(lblStatsName);
            tabStats.Controls.Add(panelStatsHead);

            // Stats card helper
            System.Windows.Forms.Panel MakeStatDetailCard(
                string title, string emoji,
                System.Windows.Forms.Label valLbl,
                System.Drawing.Color accentColor, int x, int y)
            {
                var card = new System.Windows.Forms.Panel
                {
                    BackColor = System.Drawing.Color.White,
                    Location = new System.Drawing.Point(x, y),
                    Size = new System.Drawing.Size(200, 120)
                };

                // Top accent bar
                var topBar = new System.Windows.Forms.Label
                {
                    BackColor = accentColor,
                    Location = new System.Drawing.Point(0, 0),
                    Size = new System.Drawing.Size(200, 5)
                };

                var lblEmoji = new System.Windows.Forms.Label
                {
                    Text = emoji,
                    Font = new System.Drawing.Font("Segoe UI", 26F),
                    Location = new System.Drawing.Point(12, 12),
                    AutoSize = true
                };

                var lblT = new System.Windows.Forms.Label
                {
                    Text = title,
                    Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold),
                    ForeColor = System.Drawing.Color.FromArgb(120, 120, 120),
                    Location = new System.Drawing.Point(70, 18),
                    AutoSize = true
                };

                valLbl.Text = "—";
                valLbl.Font = new System.Drawing.Font("Segoe UI", 30F, System.Drawing.FontStyle.Bold);
                valLbl.ForeColor = accentColor;
                valLbl.Location = new System.Drawing.Point(70, 42);
                valLbl.AutoSize = true;

                card.Controls.Add(topBar);
                card.Controls.Add(lblEmoji);
                card.Controls.Add(lblT);
                card.Controls.Add(valLbl);
                return card;
            }

            var c1 = System.Drawing.Color.FromArgb(10, 140, 60);
            var c2 = System.Drawing.Color.FromArgb(0, 110, 210);
            var c3 = System.Drawing.Color.FromArgb(200, 30, 30);
            var c4 = System.Drawing.Color.FromArgb(180, 110, 0);
            var c5 = System.Drawing.Color.FromArgb(110, 30, 200);
            var c6 = System.Drawing.Color.FromArgb(10, 140, 60);

            tabStats.Controls.Add(MakeStatDetailCard("Matches Played", "🎯", lblStatsMatches, c1, 25, 95));
            tabStats.Controls.Add(MakeStatDetailCard("Total Runs", "🏏", lblStatsRuns, c2, 240, 95));
            tabStats.Controls.Add(MakeStatDetailCard("Wickets Taken", "🎳", lblStatsWickets, c3, 455, 95));
            tabStats.Controls.Add(MakeStatDetailCard("Catches Taken", "🤝", lblStatsCatches, c4, 670, 95));
            tabStats.Controls.Add(MakeStatDetailCard("Highest Score", "⭐", lblStatsHS, c5, 25, 235));
            tabStats.Controls.Add(MakeStatDetailCard("Best Bowling", "🏆", lblStatsBB, c6, 240, 235));

            // ── STANDINGS TAB ─────────────────────────────────────────────
            tabStandings.Text = "   Standings   ";
            tabStandings.BackColor = System.Drawing.Color.FromArgb(248, 253, 250);
            tabStandings.Controls.Add(gridStandings);

            // ── TAB CONTROL ───────────────────────────────────────────────
            tabMain.Controls.Add(tabTeams);
            tabMain.Controls.Add(tabPlayers);
            tabMain.Controls.Add(tabSchedule);
            tabMain.Controls.Add(tabStats);
            tabMain.Controls.Add(tabStandings);
            tabMain.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            tabMain.Padding = new System.Drawing.Point(12, 6);
            tabMain.ItemSize = new System.Drawing.Size(0, 38);

            // ── FORM ──────────────────────────────────────────────────────
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1100, 700);
            Controls.Add(tabMain);
            Controls.Add(panelStats);
            Controls.Add(panelTop);
            Name = "UserDashboardForm";
            Text = "Cricket Tournament Manager — Viewer";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Load += UserDashboardForm_Load;

            panelTop.ResumeLayout(false);
            panelStats.ResumeLayout(false);
            tabMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridTeams).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridPlayers).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridSchedule).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridStandings).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Panel panelStats;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabTeams;
        private System.Windows.Forms.TabPage tabPlayers;
        private System.Windows.Forms.TabPage tabSchedule;
        private System.Windows.Forms.TabPage tabStats;
        private System.Windows.Forms.TabPage tabStandings;
        private System.Windows.Forms.DataGridView gridTeams;
        private System.Windows.Forms.DataGridView gridPlayers;
        private System.Windows.Forms.DataGridView gridSchedule;
        private System.Windows.Forms.DataGridView gridStandings;
        private System.Windows.Forms.Label lblTeamCount;
        private System.Windows.Forms.Label lblPlayerCount;
        private System.Windows.Forms.Label lblMatchCount;
        private System.Windows.Forms.Label lblStatsName;
        private System.Windows.Forms.Label lblStatsMatches;
        private System.Windows.Forms.Label lblStatsRuns;
        private System.Windows.Forms.Label lblStatsWickets;
        private System.Windows.Forms.Label lblStatsCatches;
        private System.Windows.Forms.Label lblStatsHS;
        private System.Windows.Forms.Label lblStatsBB;
        private System.Windows.Forms.Button btnBack;
    }
}