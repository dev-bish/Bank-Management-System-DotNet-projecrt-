namespace WindowsFormsApp2
{
    partial class Withdraw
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
            this.backbtnn = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.wbox = new System.Windows.Forms.TextBox();
            this.wbtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // backbtnn
            // 
            this.backbtnn.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.backbtnn.ForeColor = System.Drawing.Color.DarkCyan;
            this.backbtnn.Location = new System.Drawing.Point(24, 29);
            this.backbtnn.Name = "backbtnn";
            this.backbtnn.Size = new System.Drawing.Size(96, 44);
            this.backbtnn.TabIndex = 19;
            this.backbtnn.Text = "Back";
            this.backbtnn.UseVisualStyleBackColor = true;
            this.backbtnn.Click += new System.EventHandler(this.backbtnn_Click);
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.label3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label3.Location = new System.Drawing.Point(314, 233);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(110, 35);
            this.label3.TabIndex = 18;
            this.label3.Text = "Amount";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Nirmala UI", 40F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(283, 72);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(471, 90);
            this.label1.TabIndex = 17;
            this.label1.Text = "Deposit Amount";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // wbox
            // 
            this.wbox.Location = new System.Drawing.Point(445, 245);
            this.wbox.Name = "wbox";
            this.wbox.Size = new System.Drawing.Size(204, 20);
            this.wbox.TabIndex = 16;
            // 
            // wbtn
            // 
            this.wbtn.BackColor = System.Drawing.Color.White;
            this.wbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F);
            this.wbtn.ForeColor = System.Drawing.Color.DarkCyan;
            this.wbtn.Location = new System.Drawing.Point(420, 339);
            this.wbtn.Name = "wbtn";
            this.wbtn.Size = new System.Drawing.Size(173, 57);
            this.wbtn.TabIndex = 15;
            this.wbtn.Text = "Deposit";
            this.wbtn.UseVisualStyleBackColor = false;
            this.wbtn.Click += new System.EventHandler(this.dbtn_Click);
            // 
            // Withdraw
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.BackColor = System.Drawing.Color.DarkCyan;
            this.ClientSize = new System.Drawing.Size(1106, 538);
            this.Controls.Add(this.backbtnn);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.wbox);
            this.Controls.Add(this.wbtn);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Withdraw";
            this.Text = "Withdraw";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button backbtnn;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox wbox;
        private System.Windows.Forms.Button wbtn;
    }
}