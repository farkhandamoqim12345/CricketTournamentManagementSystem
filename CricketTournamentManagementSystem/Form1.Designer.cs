namespace CricketTournamentManagementSystem
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            timerClock = new System.Windows.Forms.Timer();
            panelSidebar = new System.Windows.Forms.Panel();
            panelMain = new System.Windows.Forms.Panel();
            panelTopBar = new System.Windows.Forms.Panel();
            panelContent = new System.Windows.Forms.Panel();
            panelStatsRow = new System.Windows.Forms.Panel();
            panelGridRow = new System.Windows.Forms.Panel();
            panelTeamsGrid = new System.Windows.Forms.Panel();
            panelPlayersGrid = new System.Windows.Forms.Panel();
            panelWelcome = new System.Windows.Forms.Panel();
            cardTeams = new System.Windows.Forms.Panel();
            cardPlayers = new System.Windows.Forms.Panel();
            cardMatches = new System.Windows.Forms.Panel();
            cardLive = new System.Windows.Forms.Panel();
            lblWelcome = new System.Windows.Forms.Label();
            lblTime = new System.Windows.Forms.Label();
            lblTotalTeams = new System.Windows.Forms.Label();
            lblTotalPlayers = new System.Windows.Forms.Label();
            lblTotalMatches = new System.Windows.Forms.Label();
            lblLiveMatches = new System.Windows.Forms.Label();
            lblRecentTeams = new System.Windows.Forms.Label();
            lblRecentPlayers = new System.Windows.Forms.Label();
            btnDashboard = new System.Windows.Forms.Button();
            btnTeams = new System.Windows.Forms.Button();
            btnPlayers = new System.Windows.Forms.Button();
            btnMatches = new System.Windows.Forms.Button();
            btnSchedule = new System.Windows.Forms.Button();
            btnStandings = new System.Windows.Forms.Button();
            btnLogout = new System.Windows.Forms.Button();
            gridRecentTeams = new System.Windows.Forms.DataGridView();
            gridRecentPlayers = new System.Windows.Forms.DataGridView();

            ((System.ComponentModel.ISupportInitialize)gridRecentTeams).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridRecentPlayers).BeginInit();
            panelSidebar.SuspendLayout();
            panelMain.SuspendLayout();
            panelTopBar.SuspendLayout();
            panelContent.SuspendLayout();
            SuspendLayout();

            // ── TIMER ────────────────────────────────────────────────────
            timerClock.Interval = 1000;
            timerClock.Tick += timerClock_Tick;

            // ── SIDEBAR ──────────────────────────────────────────────────
            panelSidebar.BackColor = System.Drawing.Color.FromArgb(18, 18, 30);
            panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            panelSidebar.Width = 200;
            panelSidebar.Paint += panel1_Paint;

            // Logo panel
            var panelLogo = new System.Windows.Forms.Panel();
            panelLogo.BackColor = System.Drawing.Color.FromArgb(25, 25, 40);
            panelLogo.Size = new System.Drawing.Size(200, 70);
            panelLogo.Location = new System.Drawing.Point(0, 0);

            var lblLogo = new System.Windows.Forms.Label();
            lblLogo.Text = "⚾  Cricket";
            lblLogo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblLogo.ForeColor = System.Drawing.Color.White;
            lblLogo.Location = new System.Drawing.Point(15, 10);
            lblLogo.AutoSize = true;

            var lblLogoSub = new System.Windows.Forms.Label();
            lblLogoSub.Text = "Tournament Manager v1.0";
            lblLogoSub.Font = new System.Drawing.Font("Segoe UI", 7F);
            lblLogoSub.ForeColor = System.Drawing.Color.FromArgb(100, 100, 150);
            lblLogoSub.Location = new System.Drawing.Point(15, 44);
            lblLogoSub.AutoSize = true;

            panelLogo.Controls.Add(lblLogo);
            panelLogo.Controls.Add(lblLogoSub);
            panelSidebar.Controls.Add(panelLogo);

            // Sidebar button helper
            int sideY = 80;
            System.Windows.Forms.Button MakeSideBtn(string text, bool active = false)
            {
                var b = new System.Windows.Forms.Button();
                b.Text = text;
                b.Font = new System.Drawing.Font("Segoe UI", 9F);
                b.ForeColor = active
                    ? System.Drawing.Color.White
                    : System.Drawing.Color.FromArgb(160, 160, 200);
                b.BackColor = active
                    ? System.Drawing.Color.FromArgb(35, 35, 60)
                    : System.Drawing.Color.Transparent;
                b.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.FlatAppearance.MouseOverBackColor =
                    System.Drawing.Color.FromArgb(35, 35, 60);
                b.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
                b.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
                b.Location = new System.Drawing.Point(0, sideY);
                b.Size = new System.Drawing.Size(200, 44);
                b.Cursor = System.Windows.Forms.Cursors.Hand;
                sideY += 44;
                panelSidebar.Controls.Add(b);
                return b;
            }

            btnDashboard = MakeSideBtn("⊞   Dashboard", true);
            btnTeams = MakeSideBtn("🏏   Teams");
            btnPlayers = MakeSideBtn("👤   Players");
            btnMatches = MakeSideBtn("📋   Matches");
            btnSchedule = MakeSideBtn("📅   Schedule");
            btnStandings = MakeSideBtn("📊   Standings");

            btnDashboard.Click += btnDashboard_Click;
            btnTeams.Click += btnTeams_Click;
            btnPlayers.Click += btnPlayers_Click;
            btnMatches.Click += btnMatches_Click;
            btnSchedule.Click += btnSchedule_Click;
            btnStandings.Click += btnStandings_Click;

            // Logout button
            btnLogout.Text = "⬅   Logout";
            btnLogout.Font = new System.Drawing.Font("Segoe UI", 9F);
            btnLogout.ForeColor = System.Drawing.Color.FromArgb(220, 80, 80);
            btnLogout.BackColor = System.Drawing.Color.Transparent;
            btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.MouseOverBackColor =
                System.Drawing.Color.FromArgb(60, 20, 20);
            btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnLogout.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            btnLogout.Location = new System.Drawing.Point(0, 580);
            btnLogout.Size = new System.Drawing.Size(200, 44);
            btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            btnLogout.Click += btnLogout_Click;
            panelSidebar.Controls.Add(btnLogout);

            // ── TOP BAR ──────────────────────────────────────────────────
            panelTopBar.BackColor = System.Drawing.Color.FromArgb(22, 22, 35);
            panelTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            panelTopBar.Height = 50;

            lblWelcome.Text = "Welcome";
            lblWelcome.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblWelcome.ForeColor = System.Drawing.Color.White;
            lblWelcome.Location = new System.Drawing.Point(15, 14);
            lblWelcome.Size = new System.Drawing.Size(650, 24);

            lblTime.Text = "00:00 AM";
            lblTime.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblTime.ForeColor = System.Drawing.Color.FromArgb(100, 220, 140);
            lblTime.Location = new System.Drawing.Point(770, 14);
            lblTime.Size = new System.Drawing.Size(100, 24);
            lblTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            panelTopBar.Controls.Add(lblWelcome);
            panelTopBar.Controls.Add(lblTime);

            // ── WELCOME BANNER ────────────────────────────────────────────
            panelWelcome.BackColor = System.Drawing.Color.FromArgb(20, 140, 80);
            panelWelcome.Dock = System.Windows.Forms.DockStyle.Top;
            panelWelcome.Height = 38;

            var lblBanner = new System.Windows.Forms.Label();
            lblBanner.Text = "🏆  Welcome, Administrator  |  Cricket Tournament Management System";
            lblBanner.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblBanner.ForeColor = System.Drawing.Color.White;
            lblBanner.Dock = System.Windows.Forms.DockStyle.Fill;
            lblBanner.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblBanner.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            panelWelcome.Controls.Add(lblBanner);

            // ── STAT CARDS ────────────────────────────────────────────────
            panelStatsRow.BackColor = System.Drawing.Color.FromArgb(28, 28, 42);
            panelStatsRow.Dock = System.Windows.Forms.DockStyle.Top;
            panelStatsRow.Height = 105;

            System.Windows.Forms.Panel MakeStatCard(
                string icon, string title,
                System.Windows.Forms.Label numLbl,
                System.Drawing.Color col, int x)
            {
                var card = new System.Windows.Forms.Panel
                {
                    BackColor = System.Drawing.Color.FromArgb(35, 35, 55),
                    Location = new System.Drawing.Point(x, 12),
                    Size = new System.Drawing.Size(188, 78)
                };
                var ico = new System.Windows.Forms.Label
                {
                    Text = icon,
                    Font = new System.Drawing.Font("Segoe UI", 20F),
                    Location = new System.Drawing.Point(10, 10),
                    AutoSize = true
                };
                var ttl = new System.Windows.Forms.Label
                {
                    Text = title,
                    Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Bold),
                    ForeColor = System.Drawing.Color.FromArgb(140, 140, 180),
                    Location = new System.Drawing.Point(58, 12),
                    AutoSize = true
                };
                numLbl.Text = "0";
                numLbl.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
                numLbl.ForeColor = col;
                numLbl.Location = new System.Drawing.Point(58, 32);
                numLbl.AutoSize = true;

                card.Controls.Add(ico);
                card.Controls.Add(ttl);
                card.Controls.Add(numLbl);
                return card;
            }

            var green = System.Drawing.Color.FromArgb(80, 220, 140);
            var blue = System.Drawing.Color.FromArgb(80, 160, 255);
            var yellow = System.Drawing.Color.FromArgb(255, 200, 60);
            var red = System.Drawing.Color.FromArgb(255, 100, 100);

            cardTeams = MakeStatCard("🏏", "TOTAL TEAMS", lblTotalTeams, green, 10);
            cardPlayers = MakeStatCard("👤", "TOTAL PLAYERS", lblTotalPlayers, blue, 208);
            cardMatches = MakeStatCard("📋", "TOTAL MATCHES", lblTotalMatches, yellow, 406);
            cardLive = MakeStatCard("🔴", "LIVE MATCHES", lblLiveMatches, red, 604);

            panelStatsRow.Controls.Add(cardTeams);
            panelStatsRow.Controls.Add(cardPlayers);
            panelStatsRow.Controls.Add(cardMatches);
            panelStatsRow.Controls.Add(cardLive);

            // ── GRIDS ROW ─────────────────────────────────────────────────
            panelGridRow.BackColor = System.Drawing.Color.FromArgb(28, 28, 42);
            panelGridRow.Dock = System.Windows.Forms.DockStyle.Fill;
            panelGridRow.Padding = new System.Windows.Forms.Padding(10);

            void StyleGrid(System.Windows.Forms.DataGridView g)
            {
                g.ReadOnly = true;
                g.AllowUserToAddRows = false;
                g.RowHeadersVisible = false;
                g.BackgroundColor = System.Drawing.Color.FromArgb(35, 35, 55);
                g.GridColor = System.Drawing.Color.FromArgb(50, 50, 70);
                g.BorderStyle = System.Windows.Forms.BorderStyle.None;
                g.AutoSizeColumnsMode =
                    System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
                g.Font = new System.Drawing.Font("Segoe UI", 9F);
                g.ForeColor = System.Drawing.Color.FromArgb(200, 200, 220);
                g.DefaultCellStyle.BackColor =
                    System.Drawing.Color.FromArgb(35, 35, 55);
                g.DefaultCellStyle.ForeColor =
                    System.Drawing.Color.FromArgb(200, 200, 220);
                g.DefaultCellStyle.SelectionBackColor =
                    System.Drawing.Color.FromArgb(60, 60, 100);
                g.AlternatingRowsDefaultCellStyle.BackColor =
                    System.Drawing.Color.FromArgb(40, 40, 62);
                g.ColumnHeadersDefaultCellStyle.BackColor =
                    System.Drawing.Color.FromArgb(20, 140, 80);
                g.ColumnHeadersDefaultCellStyle.ForeColor =
                    System.Drawing.Color.White;
                g.ColumnHeadersDefaultCellStyle.Font =
                    new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
                g.ColumnHeadersHeightSizeMode =
                    System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                g.ColumnHeadersHeight = 32;
                g.Dock = System.Windows.Forms.DockStyle.Fill;
            }

            StyleGrid(gridRecentTeams);
            StyleGrid(gridRecentPlayers);

            // Teams grid panel
            panelTeamsGrid.BackColor = System.Drawing.Color.FromArgb(35, 35, 55);
            panelTeamsGrid.Location = new System.Drawing.Point(10, 10);
            panelTeamsGrid.Size = new System.Drawing.Size(390, 310);
            panelTeamsGrid.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Bottom;

            lblRecentTeams.Text = "  🏏  Recent Teams";
            lblRecentTeams.Font =
                new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblRecentTeams.ForeColor = System.Drawing.Color.White;
            lblRecentTeams.BackColor = System.Drawing.Color.FromArgb(20, 140, 80);
            lblRecentTeams.Dock = System.Windows.Forms.DockStyle.Top;
            lblRecentTeams.Height = 32;
            lblRecentTeams.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            panelTeamsGrid.Controls.Add(gridRecentTeams);
            panelTeamsGrid.Controls.Add(lblRecentTeams);

            // Players grid panel
            panelPlayersGrid.BackColor = System.Drawing.Color.FromArgb(35, 35, 55);
            panelPlayersGrid.Location = new System.Drawing.Point(415, 10);
            panelPlayersGrid.Size = new System.Drawing.Size(465, 310);
            panelPlayersGrid.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right |
                System.Windows.Forms.AnchorStyles.Bottom;

            lblRecentPlayers.Text = "  👤  Recent Players";
            lblRecentPlayers.Font =
                new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblRecentPlayers.ForeColor = System.Drawing.Color.White;
            lblRecentPlayers.BackColor = System.Drawing.Color.FromArgb(20, 140, 80);
            lblRecentPlayers.Dock = System.Windows.Forms.DockStyle.Top;
            lblRecentPlayers.Height = 32;
            lblRecentPlayers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            panelPlayersGrid.Controls.Add(gridRecentPlayers);
            panelPlayersGrid.Controls.Add(lblRecentPlayers);

            panelGridRow.Controls.Add(panelTeamsGrid);
            panelGridRow.Controls.Add(panelPlayersGrid);

            // ── CONTENT PANEL ─────────────────────────────────────────────
            panelContent.BackColor = System.Drawing.Color.FromArgb(28, 28, 42);
            panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            panelContent.Controls.Add(panelGridRow);
            panelContent.Controls.Add(panelStatsRow);
            panelContent.Controls.Add(panelWelcome);
            panelContent.Controls.Add(panelTopBar);

            // ── MAIN PANEL ────────────────────────────────────────────────
            panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            panelMain.Controls.Add(panelContent);

            // ── FORM ──────────────────────────────────────────────────────
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(18, 18, 30);
            ClientSize = new System.Drawing.Size(1100, 650);
            Controls.Add(panelMain);
            Controls.Add(panelSidebar);
            Font = new System.Drawing.Font("Segoe UI", 9F);
            Name = "Form1";
            Text = "Cricket Tournament Manager";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Load += Form1_Load;

            panelSidebar.ResumeLayout(false);
            panelMain.ResumeLayout(false);
            panelTopBar.ResumeLayout(false);
            panelContent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridRecentTeams).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridRecentPlayers).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Timer timerClock;
        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelTopBar;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Panel panelStatsRow;
        private System.Windows.Forms.Panel panelGridRow;
        private System.Windows.Forms.Panel panelTeamsGrid;
        private System.Windows.Forms.Panel panelPlayersGrid;
        private System.Windows.Forms.Panel panelWelcome;
        private System.Windows.Forms.Panel cardTeams;
        private System.Windows.Forms.Panel cardPlayers;
        private System.Windows.Forms.Panel cardMatches;
        private System.Windows.Forms.Panel cardLive;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Label lblTotalTeams;
        private System.Windows.Forms.Label lblTotalPlayers;
        private System.Windows.Forms.Label lblTotalMatches;
        private System.Windows.Forms.Label lblLiveMatches;
        private System.Windows.Forms.Label lblRecentTeams;
        private System.Windows.Forms.Label lblRecentPlayers;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnTeams;
        private System.Windows.Forms.Button btnPlayers;
        private System.Windows.Forms.Button btnMatches;
        private System.Windows.Forms.Button btnSchedule;
        private System.Windows.Forms.Button btnStandings;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.DataGridView gridRecentTeams;
        private System.Windows.Forms.DataGridView gridRecentPlayers;
    }
}