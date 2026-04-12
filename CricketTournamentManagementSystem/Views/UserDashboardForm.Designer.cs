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
            panelStatsRow = new System.Windows.Forms.Panel();
            panelBg = new System.Windows.Forms.Panel();
            panelTabHost = new System.Windows.Forms.Panel();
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
            SuspendLayout();

            // ── TOP PANEL ─────────────────────────────────────────────────
            panelTop.BackColor = System.Drawing.Color.FromArgb(8, 40, 18);
            panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            panelTop.Height = 80;

            var lblTitle = new System.Windows.Forms.Label
            {
                Text = "Cricket Tournament Manager",
                Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.White,
                Location = new System.Drawing.Point(20, 8),
                AutoSize = true
            };
            panelTop.Controls.Add(lblTitle);

            var lblSub = new System.Windows.Forms.Label
            {
                Text = "Viewer Mode  —  Read Only Access",
                Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic),
                ForeColor = System.Drawing.Color.FromArgb(100, 220, 140),
                Location = new System.Drawing.Point(22, 50),
                AutoSize = true
            };
            panelTop.Controls.Add(lblSub);

            btnBack.Text = "Home";
            btnBack.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnBack.BackColor = System.Drawing.Color.FromArgb(20, 140, 70);
            btnBack.ForeColor = System.Drawing.Color.White;
            btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatAppearance.MouseOverBackColor =
                System.Drawing.Color.FromArgb(30, 180, 90);
            btnBack.Location = new System.Drawing.Point(1050, 20);
            btnBack.Size = new System.Drawing.Size(120, 42);
            btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            btnBack.Click += btnBack_Click;
            panelTop.Controls.Add(btnBack);

            // ── STATS ROW ─────────────────────────────────────────────────
            panelStatsRow.BackColor = System.Drawing.Color.FromArgb(10, 60, 24);
            panelStatsRow.Dock = System.Windows.Forms.DockStyle.Top;
            panelStatsRow.Height = 130;

            System.Windows.Forms.Panel MakeStatCard(
                string icon, string title,
                System.Windows.Forms.Label numLbl,
                int x, int w)
            {
                var card = new System.Windows.Forms.Panel
                {
                    BackColor = System.Drawing.Color.FromArgb(14, 72, 30),
                    Location = new System.Drawing.Point(x, 0),
                    Size = new System.Drawing.Size(w, 130)
                };

                var lblIco = new System.Windows.Forms.Label
                {
                    Text = icon,
                    Font = new System.Drawing.Font("Segoe UI", 40F),
                    ForeColor = System.Drawing.Color.FromArgb(130, 190, 155),
                    Location = new System.Drawing.Point(20, 22),
                    AutoSize = true
                };

                var lblT = new System.Windows.Forms.Label
                {
                    Text = title,
                    Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold),
                    ForeColor = System.Drawing.Color.FromArgb(210, 235, 220),
                    Location = new System.Drawing.Point(115, 22),
                    AutoSize = true
                };

                numLbl.Text = "0";
                numLbl.Font = new System.Drawing.Font("Segoe UI", 38F, System.Drawing.FontStyle.Bold);
                numLbl.ForeColor = System.Drawing.Color.White;
                numLbl.Location = new System.Drawing.Point(115, 58);
                numLbl.AutoSize = true;

                card.Controls.Add(lblIco);
                card.Controls.Add(lblT);
                card.Controls.Add(numLbl);
                return card;
            }

            // 3 equal cards side by side
            int cw = 383;
            panelStatsRow.Controls.Add(MakeStatCard("🏏", "Total Teams", lblTeamCount, 0, cw));
            panelStatsRow.Controls.Add(MakeStatCard("👤", "Total Players", lblPlayerCount, cw + 2, cw));
            panelStatsRow.Controls.Add(MakeStatCard("📋", "Total Matches", lblMatchCount, (cw + 2) * 2, cw));

            // ── GRID STYLE ────────────────────────────────────────────────
            void StyleGrid(System.Windows.Forms.DataGridView g)
            {
                g.ReadOnly = true;
                g.AllowUserToAddRows = false;
                g.RowHeadersVisible = false;
                g.BackgroundColor = System.Drawing.Color.White;
                g.BorderStyle = System.Windows.Forms.BorderStyle.None;
                g.AutoSizeColumnsMode =
                    System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
                g.Font = new System.Drawing.Font("Segoe UI", 11F);
                g.RowTemplate.Height = 40;
                g.GridColor = System.Drawing.Color.FromArgb(210, 235, 218);
                g.CellBorderStyle =
                    System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
                g.ColumnHeadersDefaultCellStyle.BackColor =
                    System.Drawing.Color.FromArgb(8, 55, 22);
                g.ColumnHeadersDefaultCellStyle.ForeColor =
                    System.Drawing.Color.White;
                g.ColumnHeadersDefaultCellStyle.Font =
                    new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
                g.ColumnHeadersDefaultCellStyle.Padding =
                    new System.Windows.Forms.Padding(12, 0, 0, 0);
                g.ColumnHeadersHeightSizeMode =
                    System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                g.ColumnHeadersHeight = 44;
                g.DefaultCellStyle.Padding =
                    new System.Windows.Forms.Padding(12, 0, 0, 0);
                g.AlternatingRowsDefaultCellStyle.BackColor =
                    System.Drawing.Color.FromArgb(232, 248, 238);
                g.SelectionMode =
                    System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
                g.DefaultCellStyle.SelectionBackColor =
                    System.Drawing.Color.FromArgb(150, 215, 175);
                g.DefaultCellStyle.SelectionForeColor =
                    System.Drawing.Color.FromArgb(5, 40, 15);
                g.Dock = System.Windows.Forms.DockStyle.Fill;
            }

            StyleGrid(gridTeams);
            StyleGrid(gridPlayers);
            StyleGrid(gridSchedule);
            StyleGrid(gridStandings);
            gridPlayers.CellDoubleClick += gridPlayers_CellDoubleClick;

            // ── TABS ──────────────────────────────────────────────────────
            tabTeams.Text = "   Teams   ";
            tabTeams.BackColor = System.Drawing.Color.White;
            tabTeams.Controls.Add(gridTeams);

            tabPlayers.Text = "   Players   ";
            tabPlayers.BackColor = System.Drawing.Color.White;
            tabPlayers.Controls.Add(gridPlayers);

            tabSchedule.Text = "   Schedule & Results   ";
            tabSchedule.BackColor = System.Drawing.Color.White;
            tabSchedule.Controls.Add(gridSchedule);

            // ── STATS TAB ─────────────────────────────────────────────────
            tabStats.Text = "   Player Stats   ";
            tabStats.BackColor = System.Drawing.Color.FromArgb(245, 252, 248);
            tabStats.Padding = new System.Windows.Forms.Padding(20);

            var panelStatsHead = new System.Windows.Forms.Panel
            {
                BackColor = System.Drawing.Color.FromArgb(8, 55, 22),
                Location = new System.Drawing.Point(20, 20),
                Size = new System.Drawing.Size(1100, 60)
            };
            lblStatsName.Text = "Select a player from the Players tab to view statistics";
            lblStatsName.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            lblStatsName.ForeColor = System.Drawing.Color.White;
            lblStatsName.Location = new System.Drawing.Point(20, 16);
            lblStatsName.Size = new System.Drawing.Size(950, 30);
            panelStatsHead.Controls.Add(lblStatsName);
            tabStats.Controls.Add(panelStatsHead);

            System.Windows.Forms.Panel MakeStatDetailCard(
                string title, string emoji,
                System.Windows.Forms.Label valLbl,
                System.Drawing.Color accent, int x, int y)
            {
                var card = new System.Windows.Forms.Panel
                {
                    BackColor = System.Drawing.Color.White,
                    Location = new System.Drawing.Point(x, y),
                    Size = new System.Drawing.Size(240, 130)
                };
                var topBar = new System.Windows.Forms.Label
                {
                    BackColor = accent,
                    Location = new System.Drawing.Point(0, 0),
                    Size = new System.Drawing.Size(240, 6)
                };
                var emo = new System.Windows.Forms.Label
                {
                    Text = emoji,
                    Font = new System.Drawing.Font("Segoe UI", 28F),
                    Location = new System.Drawing.Point(12, 18),
                    AutoSize = true
                };
                var lbl = new System.Windows.Forms.Label
                {
                    Text = title,
                    Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold),
                    ForeColor = System.Drawing.Color.Gray,
                    Location = new System.Drawing.Point(80, 20),
                    AutoSize = true
                };
                valLbl.Text = "—";
                valLbl.Font = new System.Drawing.Font("Segoe UI", 34F, System.Drawing.FontStyle.Bold);
                valLbl.ForeColor = accent;
                valLbl.Location = new System.Drawing.Point(80, 52);
                valLbl.AutoSize = true;
                card.Controls.Add(topBar);
                card.Controls.Add(emo);
                card.Controls.Add(lbl);
                card.Controls.Add(valLbl);
                return card;
            }

            tabStats.Controls.Add(MakeStatDetailCard("Matches Played", "🎯", lblStatsMatches, System.Drawing.Color.FromArgb(10, 140, 60), 20, 95));
            tabStats.Controls.Add(MakeStatDetailCard("Total Runs", "🏏", lblStatsRuns, System.Drawing.Color.FromArgb(0, 110, 210), 280, 95));
            tabStats.Controls.Add(MakeStatDetailCard("Wickets Taken", "🎳", lblStatsWickets, System.Drawing.Color.FromArgb(200, 30, 30), 540, 95));
            tabStats.Controls.Add(MakeStatDetailCard("Catches Taken", "🤝", lblStatsCatches, System.Drawing.Color.FromArgb(180, 110, 0), 800, 95));
            tabStats.Controls.Add(MakeStatDetailCard("Highest Score", "⭐", lblStatsHS, System.Drawing.Color.FromArgb(110, 30, 200), 20, 245));
            tabStats.Controls.Add(MakeStatDetailCard("Best Bowling", "🏆", lblStatsBB, System.Drawing.Color.FromArgb(10, 140, 60), 280, 245));

            // ── STANDINGS TAB ─────────────────────────────────────────────
            tabStandings.Text = "   Standings   ";
            tabStandings.BackColor = System.Drawing.Color.White;
            tabStandings.Controls.Add(gridStandings);

            // ── TAB CONTROL ───────────────────────────────────────────────
            tabMain.Controls.Add(tabTeams);
            tabMain.Controls.Add(tabPlayers);
            tabMain.Controls.Add(tabSchedule);
            tabMain.Controls.Add(tabStats);
            tabMain.Controls.Add(tabStandings);
            tabMain.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            tabMain.Padding = new System.Drawing.Point(14, 7);
            tabMain.ItemSize = new System.Drawing.Size(0, 40);
            tabMain.Dock = System.Windows.Forms.DockStyle.Top;
            tabMain.Height = 420;

            // ── BG PANEL ──────────────────────────────────────────────────
            panelBg.Dock = System.Windows.Forms.DockStyle.Fill;
            panelBg.Paint += panelBg_Paint;

            var lblTipBg = new System.Windows.Forms.Label
            {
                Text = "Tip:  Double-click any player to view their career statistics",
                Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Italic),
                ForeColor = System.Drawing.Color.White,
                BackColor = System.Drawing.Color.FromArgb(120, 0, 0, 0),
                Dock = System.Windows.Forms.DockStyle.Bottom,
                Height = 36,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };
            panelBg.Controls.Add(lblTipBg);

            // ── FORM ──────────────────────────────────────────────────────
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1160, 780);
            Controls.Add(panelBg);
            Controls.Add(tabMain);
            Controls.Add(panelStatsRow);
            Controls.Add(panelTop);
            Name = "UserDashboardForm";
            Text = "Cricket Tournament Manager — Viewer";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Load += UserDashboardForm_Load;

            ((System.ComponentModel.ISupportInitialize)gridTeams).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridPlayers).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridSchedule).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridStandings).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Panel panelStatsRow;
        private System.Windows.Forms.Panel panelBg;
        private System.Windows.Forms.Panel panelTabHost;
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