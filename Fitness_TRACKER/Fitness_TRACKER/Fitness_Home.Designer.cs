
namespace Fitness_TRACKER
{
    partial class Fitness_Home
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
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lnkuserlogin = new System.Windows.Forms.LinkLabel();
            this.lnkuserloginlink = new System.Windows.Forms.LinkLabel();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Black;
            this.label1.Font = new System.Drawing.Font("Imprint MT Shadow", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Gold;
            this.label1.Location = new System.Drawing.Point(195, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(552, 47);
            this.label1.TabIndex = 0;
            this.label1.Text = "What programs can be play?";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Black;
            this.panel1.Controls.Add(this.lnkuserlogin);
            this.panel1.Controls.Add(this.lnkuserloginlink);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel1.Location = new System.Drawing.Point(242, 125);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(493, 302);
            this.panel1.TabIndex = 1;
            // 
            // lnkuserlogin
            // 
            this.lnkuserlogin.AutoSize = true;
            this.lnkuserlogin.LinkColor = System.Drawing.Color.Yellow;
            this.lnkuserlogin.Location = new System.Drawing.Point(94, 193);
            this.lnkuserlogin.Name = "lnkuserlogin";
            this.lnkuserlogin.Size = new System.Drawing.Size(324, 20);
            this.lnkuserlogin.TabIndex = 2;
            this.lnkuserlogin.TabStop = true;
            this.lnkuserlogin.Text = "Don\'t you have an Accont? Register Here!";
            this.lnkuserlogin.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkuserlogin_LinkClicked);
            // 
            // lnkuserloginlink
            // 
            this.lnkuserloginlink.AutoSize = true;
            this.lnkuserloginlink.LinkColor = System.Drawing.Color.Yellow;
            this.lnkuserloginlink.Location = new System.Drawing.Point(41, 148);
            this.lnkuserloginlink.Name = "lnkuserloginlink";
            this.lnkuserloginlink.Size = new System.Drawing.Size(345, 20);
            this.lnkuserloginlink.TabIndex = 1;
            this.lnkuserloginlink.TabStop = true;
            this.lnkuserloginlink.Text = "Do you want to LogIn Your User? Click Here!";
            this.lnkuserloginlink.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkuserloginlink_LinkClicked);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Georgia", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Yellow;
            this.label2.Location = new System.Drawing.Point(130, 66);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(219, 35);
            this.label2.TabIndex = 0;
            this.label2.Text = "Are you a user?";
            // 
            // Fitness_Home
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Fitness_TRACKER.Properties.Resources.Shape_your_Body;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(982, 563);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label1);
            this.Name = "Fitness_Home";
            this.Text = "Fitness_Home";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.LinkLabel lnkuserlogin;
        private System.Windows.Forms.LinkLabel lnkuserloginlink;
        private System.Windows.Forms.Label label2;
    }
}

