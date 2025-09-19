namespace WindowsFormsApp2
{
    partial class Transfer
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
            this.tabtn = new System.Windows.Forms.Button();
            this.abox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.backbtnn = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.ubox = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // tabtn
            // 
            this.tabtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.tabtn.ForeColor = System.Drawing.Color.DarkCyan;
            this.tabtn.Location = new System.Drawing.Point(483, 357);
            this.tabtn.Name = "tabtn";
            this.tabtn.Size = new System.Drawing.Size(135, 55);
            this.tabtn.TabIndex = 0;
            this.tabtn.Text = "Transfer";
            this.tabtn.UseVisualStyleBackColor = true;
            this.tabtn.Click += new System.EventHandler(this.tabtn_Click);
            // 
            // abox
            // 
            this.abox.Location = new System.Drawing.Point(340, 208);
            this.abox.Name = "abox";
            this.abox.Size = new System.Drawing.Size(173, 20);
            this.abox.TabIndex = 3;
            this.abox.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Nirmala UI", 30F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(357, 68);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(340, 54);
            this.label1.TabIndex = 4;
            this.label1.Text = "Transfer Amount";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
            this.label3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label3.Location = new System.Drawing.Point(272, 206);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 22);
            this.label3.TabIndex = 6;
            this.label3.Text = "From";
            // 
            // backbtnn
            // 
            this.backbtnn.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.backbtnn.ForeColor = System.Drawing.Color.DarkCyan;
            this.backbtnn.Location = new System.Drawing.Point(45, 68);
            this.backbtnn.Name = "backbtnn";
            this.backbtnn.Size = new System.Drawing.Size(96, 44);
            this.backbtnn.TabIndex = 7;
            this.backbtnn.Text = "Back";
            this.backbtnn.UseVisualStyleBackColor = true;
            this.backbtnn.Click += new System.EventHandler(this.backbtnn_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
            this.label2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label2.Location = new System.Drawing.Point(550, 206);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(32, 22);
            this.label2.TabIndex = 5;
            this.label2.Text = "To";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // ubox
            // 
            this.ubox.Location = new System.Drawing.Point(597, 208);
            this.ubox.Name = "ubox";
            this.ubox.Size = new System.Drawing.Size(176, 20);
            this.ubox.TabIndex = 1;
            // 
            // Transfer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkCyan;
            this.ClientSize = new System.Drawing.Size(975, 552);
            this.Controls.Add(this.backbtnn);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.abox);
            this.Controls.Add(this.ubox);
            this.Controls.Add(this.tabtn);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Transfer";
            this.Text = "Transfer";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Transfer_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button tabtn;
        private System.Windows.Forms.TextBox abox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button backbtnn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox ubox;
    }
}