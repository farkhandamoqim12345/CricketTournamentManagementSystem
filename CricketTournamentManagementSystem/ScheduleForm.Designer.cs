namespace CricketTournamentManagementSystem
{
    partial class ScheduleForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            gridSchedule = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)gridSchedule).BeginInit();
            SuspendLayout();

            // Header panel
            var panelTop = new System.Windows.Forms.Panel
            {
                BackColor = System.Drawing.Color.FromArgb(10, 50, 30),
                Dock = System.Windows.Forms.DockStyle.Top,
                Height = 55
            };

            var lblTitle = new System.Windows.Forms.Label
            {
                Text = "📅  Match Schedule",
                Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.White,
                Location = new System.Drawing.Point(15, 12),
                AutoSize = true
            };
            panelTop.Controls.Add(lblTitle);

            // Refresh button
            var btnRefresh = new System.Windows.Forms.Button
            {
                Text = "🔄  Refresh",
                Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold),
                BackColor = System.Drawing.Color.FromArgb(20, 140, 80),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                Location = new System.Drawing.Point(820, 12),
                Size = new System.Drawing.Size(110, 32),
                Cursor = System.Windows.Forms.Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += btnRefresh_Click;
            panelTop.Controls.Add(btnRefresh);

            // Legend panel
            var panelLegend = new System.Windows.Forms.Panel
            {
                BackColor = System.Drawing.Color.FromArgb(245, 250, 247),
                Dock = System.Windows.Forms.DockStyle.Top,
                Height = 35
            };

            void AddLegend(string text, System.Drawing.Color color, int x)
            {
                var dot = new System.Windows.Forms.Label
                {
                    BackColor = color,
                    Size = new System.Drawing.Size(14, 14),
                    Location = new System.Drawing.Point(x, 10)
                };
                var lbl = new System.Windows.Forms.Label
                {
                    Text = text,
                    Font = new System.Drawing.Font("Segoe UI", 8F),
                    ForeColor = System.Drawing.Color.FromArgb(60, 60, 60),
                    Location = new System.Drawing.Point(x + 18, 8),
                    AutoSize = true
                };
                panelLegend.Controls.Add(dot);
                panelLegend.Controls.Add(lbl);
            }

            AddLegend("Scheduled", System.Drawing.Color.White, 15);
            AddLegend("Completed", System.Drawing.Color.FromArgb(220, 255, 220), 120);
            AddLegend("Live", System.Drawing.Color.FromArgb(255, 240, 200), 225);

            // Grid
            gridSchedule.Dock = System.Windows.Forms.DockStyle.Fill;
            gridSchedule.ReadOnly = true;
            gridSchedule.AllowUserToAddRows = false;
            gridSchedule.RowHeadersVisible = false;
            gridSchedule.BackgroundColor = System.Drawing.Color.White;
            gridSchedule.BorderStyle = System.Windows.Forms.BorderStyle.None;
            gridSchedule.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            gridSchedule.Font = new System.Drawing.Font("Segoe UI", 10F);
            gridSchedule.RowTemplate.Height = 38;
            gridSchedule.ColumnHeadersDefaultCellStyle.BackColor =
                System.Drawing.Color.FromArgb(10, 50, 30);
            gridSchedule.ColumnHeadersDefaultCellStyle.ForeColor =
                System.Drawing.Color.White;
            gridSchedule.ColumnHeadersDefaultCellStyle.Font =
                new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            gridSchedule.ColumnHeadersHeightSizeMode =
                System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            gridSchedule.ColumnHeadersHeight = 36;

            Controls.Add(gridSchedule);
            Controls.Add(panelLegend);
            Controls.Add(panelTop);

            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            ClientSize = new System.Drawing.Size(960, 520);
            Name = "ScheduleForm";
            Text = "Match Schedule";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Load += ScheduleForm_Load;

            ((System.ComponentModel.ISupportInitialize)gridSchedule).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.DataGridView gridSchedule;
    }
}