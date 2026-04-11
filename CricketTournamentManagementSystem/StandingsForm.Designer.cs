namespace CricketTournamentManagementSystem
{
    partial class StandingsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            gridStandings = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)gridStandings).BeginInit();
            SuspendLayout();

            var lblTitle = new System.Windows.Forms.Label
            {
                Text = "📊  Points Table",
                Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(10, 50, 30),
                Location = new System.Drawing.Point(20, 15),
                AutoSize = true
            };
            Controls.Add(lblTitle);

            gridStandings.Location = new System.Drawing.Point(20, 55);
            gridStandings.Size = new System.Drawing.Size(740, 340);
            gridStandings.ReadOnly = true;
            gridStandings.AllowUserToAddRows = false;
            gridStandings.RowHeadersVisible = false;
            gridStandings.BackgroundColor = System.Drawing.Color.White;
            gridStandings.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            gridStandings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            gridStandings.Font = new System.Drawing.Font("Segoe UI", 11F);
            gridStandings.RowTemplate.Height = 36;
            gridStandings.ColumnHeadersDefaultCellStyle.BackColor =
                System.Drawing.Color.FromArgb(10, 50, 30);
            gridStandings.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            gridStandings.ColumnHeadersDefaultCellStyle.Font =
                new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            gridStandings.AlternatingRowsDefaultCellStyle.BackColor =
                System.Drawing.Color.FromArgb(240, 248, 243);
            Controls.Add(gridStandings);

            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(245, 250, 247);
            ClientSize = new System.Drawing.Size(780, 420);
            Name = "StandingsForm";
            Text = "Standings";
            Load += StandingsForm_Load;
            ((System.ComponentModel.ISupportInitialize)gridStandings).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.DataGridView gridStandings;
    }
}