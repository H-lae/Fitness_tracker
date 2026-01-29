
namespace Fitness_TRACKER
{
    partial class Cus_Home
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
            this.lblDisplay = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRemove = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuProfile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSetGoals = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuProgress = new System.Windows.Forms.ToolStripMenuItem();
            this.reportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.usersTableAdapter1 = new Fitness_TRACKER.dsfitness_trackerTableAdapters.UsersTableAdapter();
            this.lblSub = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblDisplay
            // 
            this.lblDisplay.AutoSize = true;
            this.lblDisplay.BackColor = System.Drawing.Color.Transparent;
            this.lblDisplay.Font = new System.Drawing.Font("Microsoft JhengHei UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDisplay.ForeColor = System.Drawing.Color.Yellow;
            this.lblDisplay.Location = new System.Drawing.Point(201, 215);
            this.lblDisplay.Name = "lblDisplay";
            this.lblDisplay.Size = new System.Drawing.Size(0, 36);
            this.lblDisplay.TabIndex = 0;
            // 
            // menuStrip1
            // 
            this.menuStrip1.AutoSize = false;
            this.menuStrip1.BackColor = System.Drawing.Color.Orange;
            this.menuStrip1.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.mnuProfile,
            this.mnuSetGoals,
            this.mnuProgress,
            this.reportToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1290, 58);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuRemove,
            this.mnuExit});
            this.fileToolStripMenuItem.ForeColor = System.Drawing.SystemColors.Control;
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(52, 54);
            this.fileToolStripMenuItem.Text = "&file";
            this.fileToolStripMenuItem.Click += new System.EventHandler(this.fileToolStripMenuItem_Click);
            // 
            // mnuRemove
            // 
            this.mnuRemove.BackColor = System.Drawing.Color.WhiteSmoke;
            this.mnuRemove.ForeColor = System.Drawing.Color.Red;
            this.mnuRemove.Name = "mnuRemove";
            this.mnuRemove.Size = new System.Drawing.Size(251, 28);
            this.mnuRemove.Text = "Remove Account";
            this.mnuRemove.Click += new System.EventHandler(this.mnuRemove_Click);
            // 
            // mnuExit
            // 
            this.mnuExit.ForeColor = System.Drawing.Color.Red;
            this.mnuExit.Name = "mnuExit";
            this.mnuExit.Size = new System.Drawing.Size(251, 28);
            this.mnuExit.Text = "&Exit";
            this.mnuExit.Click += new System.EventHandler(this.mnuExit_Click);
            // 
            // mnuProfile
            // 
            this.mnuProfile.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.mnuProfile.Name = "mnuProfile";
            this.mnuProfile.Size = new System.Drawing.Size(84, 54);
            this.mnuProfile.Text = "&Profile";
            this.mnuProfile.Click += new System.EventHandler(this.mnuProfile_Click);
            // 
            // mnuSetGoals
            // 
            this.mnuSetGoals.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.mnuSetGoals.Name = "mnuSetGoals";
            this.mnuSetGoals.Size = new System.Drawing.Size(104, 54);
            this.mnuSetGoals.Text = "&SetGoals";
            this.mnuSetGoals.Click += new System.EventHandler(this.mnuSetGoals_Click);
            // 
            // mnuProgress
            // 
            this.mnuProgress.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.mnuProgress.Name = "mnuProgress";
            this.mnuProgress.Size = new System.Drawing.Size(105, 54);
            this.mnuProgress.Text = "&Progress";
            this.mnuProgress.Click += new System.EventHandler(this.mnuProgress_Click);
            // 
            // reportToolStripMenuItem
            // 
            this.reportToolStripMenuItem.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.reportToolStripMenuItem.Name = "reportToolStripMenuItem";
            this.reportToolStripMenuItem.Size = new System.Drawing.Size(87, 54);
            this.reportToolStripMenuItem.Text = "&Report";
            this.reportToolStripMenuItem.Click += new System.EventHandler(this.reportToolStripMenuItem_Click);
            // 
            // usersTableAdapter1
            // 
            this.usersTableAdapter1.ClearBeforeFill = true;
            // 
            // lblSub
            // 
            this.lblSub.BackColor = System.Drawing.Color.Black;
            this.lblSub.Font = new System.Drawing.Font("Lucida Calligraphy", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSub.ForeColor = System.Drawing.Color.Yellow;
            this.lblSub.Location = new System.Drawing.Point(52, 112);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(1102, 50);
            this.lblSub.TabIndex = 2;
            // 
            // Cus_Home
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.NavajoWhite;
            this.BackgroundImage = global::Fitness_TRACKER.Properties.Resources._121700075414jdecvpyg4pxpfpcdnvowus3k2ertedyrlkt172gqeiibmxghf0emju6fcwbnnrpelt5ph2q4pfpstfvcs12wy03dbkn8hhfwfnyn;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1290, 686);
            this.Controls.Add(this.lblSub);
            this.Controls.Add(this.lblDisplay);
            this.Controls.Add(this.menuStrip1);
            this.Name = "Cus_Home";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cus_Home";
            this.Load += new System.EventHandler(this.Cus_Home_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblDisplay;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mnuExit;
        private System.Windows.Forms.ToolStripMenuItem mnuSetGoals;
        private System.Windows.Forms.ToolStripMenuItem mnuProgress;
        private System.Windows.Forms.ToolStripMenuItem mnuProfile;
        private System.Windows.Forms.ToolStripMenuItem mnuRemove;
        private dsfitness_trackerTableAdapters.UsersTableAdapter usersTableAdapter1;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.ToolStripMenuItem reportToolStripMenuItem;
    }
}