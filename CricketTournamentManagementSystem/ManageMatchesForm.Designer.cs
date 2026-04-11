namespace CricketTournamentManagementSystem
{
    partial class ManageMatchesForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            cmbTeam1 = new System.Windows.Forms.ComboBox();
            cmbTeam2 = new System.Windows.Forms.ComboBox();
            dtpMatchDate = new System.Windows.Forms.DateTimePicker();
            txtVenue = new System.Windows.Forms.TextBox();
            btnSaveMatch = new System.Windows.Forms.Button();
            btnUpdateResult = new System.Windows.Forms.Button();
            gridMatches = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)gridMatches).BeginInit();
            SuspendLayout();

            System.Windows.Forms.Label MakeLbl(string text, int x, int y)
            {
                return new System.Windows.Forms.Label
                {
                    Text = text,
                    Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold),
                    ForeColor = System.Drawing.Color.FromArgb(10, 50, 30),
                    Location = new System.Drawing.Point(x, y),
                    AutoSize = true
                };
            }

            Controls.Add(MakeLbl("Team 1 :", 20, 20));
            Controls.Add(MakeLbl("Team 2 :", 300, 20));
            Controls.Add(MakeLbl("Match Date :", 20, 70));
            Controls.Add(MakeLbl("Venue :", 300, 70));

            cmbTeam1.Font = new System.Drawing.Font("Segoe UI", 10F);
            cmbTeam1.Location = new System.Drawing.Point(100, 16);
            cmbTeam1.Size = new System.Drawing.Size(180, 28);
            cmbTeam1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            Controls.Add(cmbTeam1);

            cmbTeam2.Font = new System.Drawing.Font("Segoe UI", 10F);
            cmbTeam2.Location = new System.Drawing.Point(390, 16);
            cmbTeam2.Size = new System.Drawing.Size(180, 28);
            cmbTeam2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            Controls.Add(cmbTeam2);

            dtpMatchDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            dtpMatchDate.Location = new System.Drawing.Point(115, 66);
            dtpMatchDate.Size = new System.Drawing.Size(165, 28);
            dtpMatchDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            Controls.Add(dtpMatchDate);

            txtVenue.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtVenue.Location = new System.Drawing.Point(390, 66);
            txtVenue.Size = new System.Drawing.Size(280, 28);
            txtVenue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            Controls.Add(txtVenue);

            btnSaveMatch.Text = "💾  Schedule Match";
            btnSaveMatch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnSaveMatch.BackColor = System.Drawing.Color.FromArgb(10, 50, 30);
            btnSaveMatch.ForeColor = System.Drawing.Color.White;
            btnSaveMatch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSaveMatch.FlatAppearance.BorderSize = 0;
            btnSaveMatch.Location = new System.Drawing.Point(20, 110);
            btnSaveMatch.Size = new System.Drawing.Size(180, 38);
            btnSaveMatch.Cursor = System.Windows.Forms.Cursors.Hand;
            btnSaveMatch.Click += btnSaveMatch_Click;
            Controls.Add(btnSaveMatch);

            btnUpdateResult.Text = "✏  Update Result";
            btnUpdateResult.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnUpdateResult.BackColor = System.Drawing.Color.FromArgb(180, 100, 0);
            btnUpdateResult.ForeColor = System.Drawing.Color.White;
            btnUpdateResult.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnUpdateResult.FlatAppearance.BorderSize = 0;
            btnUpdateResult.Location = new System.Drawing.Point(215, 110);
            btnUpdateResult.Size = new System.Drawing.Size(160, 38);
            btnUpdateResult.Cursor = System.Windows.Forms.Cursors.Hand;
            btnUpdateResult.Click += btnUpdateResult_Click;
            Controls.Add(btnUpdateResult);

            var lblGrid = new System.Windows.Forms.Label
            {
                Text = "📋  All Matches",
                Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(10, 50, 30),
                Location = new System.Drawing.Point(20, 162),
                AutoSize = true
            };
            Controls.Add(lblGrid);

            gridMatches.Location = new System.Drawing.Point(20, 188);
            gridMatches.Size = new System.Drawing.Size(940, 240);
            gridMatches.ReadOnly = true;
            gridMatches.AllowUserToAddRows = false;
            gridMatches.RowHeadersVisible = false;
            gridMatches.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            gridMatches.BackgroundColor = System.Drawing.Color.White;
            gridMatches.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            gridMatches.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            gridMatches.Font = new System.Drawing.Font("Segoe UI", 9F);
            gridMatches.ColumnHeadersDefaultCellStyle.BackColor =
                System.Drawing.Color.FromArgb(10, 50, 30);
            gridMatches.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            gridMatches.ColumnHeadersDefaultCellStyle.Font =
                new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            gridMatches.AlternatingRowsDefaultCellStyle.BackColor =
                System.Drawing.Color.FromArgb(240, 248, 243);
            Controls.Add(gridMatches);

            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(245, 250, 247);
            ClientSize = new System.Drawing.Size(980, 450);
            Name = "ManageMatchesForm";
            Text = "Manage Matches";
            Load += ManageMatchesForm_Load;
            ((System.ComponentModel.ISupportInitialize)gridMatches).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.ComboBox cmbTeam1;
        private System.Windows.Forms.ComboBox cmbTeam2;
        private System.Windows.Forms.DateTimePicker dtpMatchDate;
        private System.Windows.Forms.TextBox txtVenue;
        private System.Windows.Forms.Button btnSaveMatch;
        private System.Windows.Forms.Button btnUpdateResult;
        private System.Windows.Forms.DataGridView gridMatches;
    }
}