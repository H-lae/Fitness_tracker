
namespace Fitness_TRACKER
{
    partial class userchange_ps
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
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnuclose = new System.Windows.Forms.Button();
            this.btnuchange = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtunewpws = new System.Windows.Forms.TextBox();
            this.txtuoldpws = new System.Windows.Forms.TextBox();
            this.lblnewpws = new System.Windows.Forms.Label();
            this.lblUoldpws = new System.Windows.Forms.Label();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.DimGray;
            this.groupBox2.Controls.Add(this.btnuclose);
            this.groupBox2.Controls.Add(this.btnuchange);
            this.groupBox2.Location = new System.Drawing.Point(90, 330);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(363, 81);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            // 
            // btnuclose
            // 
            this.btnuclose.BackColor = System.Drawing.Color.DimGray;
            this.btnuclose.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnuclose.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.btnuclose.Location = new System.Drawing.Point(207, 28);
            this.btnuclose.Name = "btnuclose";
            this.btnuclose.Size = new System.Drawing.Size(124, 37);
            this.btnuclose.TabIndex = 1;
            this.btnuclose.Text = "Close";
            this.btnuclose.UseVisualStyleBackColor = false;
            this.btnuclose.Click += new System.EventHandler(this.btnuclose_Click);
            // 
            // btnuchange
            // 
            this.btnuchange.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnuchange.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnuchange.Location = new System.Drawing.Point(36, 27);
            this.btnuchange.Name = "btnuchange";
            this.btnuchange.Size = new System.Drawing.Size(130, 39);
            this.btnuchange.TabIndex = 0;
            this.btnuchange.Text = "Change";
            this.btnuchange.UseVisualStyleBackColor = false;
            this.btnuchange.Click += new System.EventHandler(this.btnuchange_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.DimGray;
            this.groupBox1.Controls.Add(this.txtunewpws);
            this.groupBox1.Controls.Add(this.txtuoldpws);
            this.groupBox1.Controls.Add(this.lblnewpws);
            this.groupBox1.Controls.Add(this.lblUoldpws);
            this.groupBox1.Location = new System.Drawing.Point(90, 112);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(363, 176);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            // 
            // txtunewpws
            // 
            this.txtunewpws.Location = new System.Drawing.Point(192, 114);
            this.txtunewpws.Name = "txtunewpws";
            this.txtunewpws.Size = new System.Drawing.Size(139, 22);
            this.txtunewpws.TabIndex = 3;
            // 
            // txtuoldpws
            // 
            this.txtuoldpws.Location = new System.Drawing.Point(192, 50);
            this.txtuoldpws.Name = "txtuoldpws";
            this.txtuoldpws.Size = new System.Drawing.Size(139, 22);
            this.txtuoldpws.TabIndex = 2;
            // 
            // lblnewpws
            // 
            this.lblnewpws.AutoSize = true;
            this.lblnewpws.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblnewpws.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.lblnewpws.Location = new System.Drawing.Point(51, 114);
            this.lblnewpws.Name = "lblnewpws";
            this.lblnewpws.Size = new System.Drawing.Size(132, 22);
            this.lblnewpws.TabIndex = 1;
            this.lblnewpws.Text = "New Password";
            // 
            // lblUoldpws
            // 
            this.lblUoldpws.AutoSize = true;
            this.lblUoldpws.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUoldpws.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.lblUoldpws.Location = new System.Drawing.Point(51, 49);
            this.lblUoldpws.Name = "lblUoldpws";
            this.lblUoldpws.Size = new System.Drawing.Size(124, 22);
            this.lblUoldpws.TabIndex = 0;
            this.lblUoldpws.Text = "Old Password";
            // 
            // userchange_ps
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Fitness_TRACKER.Properties.Resources.download6;
            this.ClientSize = new System.Drawing.Size(560, 521);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "userchange_ps";
            this.Text = "userchange_ps";
            this.groupBox2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnuclose;
        private System.Windows.Forms.Button btnuchange;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtunewpws;
        private System.Windows.Forms.TextBox txtuoldpws;
        private System.Windows.Forms.Label lblnewpws;
        private System.Windows.Forms.Label lblUoldpws;
    }
}