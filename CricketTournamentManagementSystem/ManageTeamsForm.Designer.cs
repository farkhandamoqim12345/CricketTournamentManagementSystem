namespace CricketTournamentManagementSystem
{
    partial class ManageTeamsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtTeamName = new TextBox();
            label2 = new Label();
            txtCoach = new TextBox();
            btnSaveTeam = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(83, 75);
            label1.Name = "label1";
            label1.Size = new Size(92, 20);
            label1.TabIndex = 0;
            label1.Text = "Team Name:";
            // 
            // txtTeamName
            // 
            txtTeamName.Location = new Point(203, 68);
            txtTeamName.Name = "txtTeamName";
            txtTeamName.Size = new Size(125, 27);
            txtTeamName.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(74, 130);
            label2.Name = "label2";
            label2.Size = new Size(101, 20);
            label2.TabIndex = 2;
            label2.Text = "Coach Name :\r\n";
            // 
            // txtCoach
            // 
            txtCoach.Location = new Point(203, 130);
            txtCoach.Name = "txtCoach";
            txtCoach.Size = new Size(125, 27);
            txtCoach.TabIndex = 3;
            txtCoach.TextChanged += txtCoach_TextChanged;
            // 
            // btnSaveTeam
            // 
            btnSaveTeam.Location = new Point(178, 254);
            btnSaveTeam.Name = "btnSaveTeam";
            btnSaveTeam.Size = new Size(94, 29);
            btnSaveTeam.TabIndex = 4;
            btnSaveTeam.Text = "Save Team\r\n";
            btnSaveTeam.UseVisualStyleBackColor = true;
            btnSaveTeam.Click += btnSaveTeam_Click;
            // 
            // ManageTeamsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSaveTeam);
            Controls.Add(txtCoach);
            Controls.Add(label2);
            Controls.Add(txtTeamName);
            Controls.Add(label1);
            Name = "ManageTeamsForm";
            Text = "ManageTeamsForm";
            Load += ManageTeamsForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtTeamName;
        private Label label2;
        private TextBox txtCoach;
        private Button btnSaveTeam;
    }
}