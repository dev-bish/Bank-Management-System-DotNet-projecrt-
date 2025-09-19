namespace WindowsFormsApp2
{
    partial class Deposit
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
            this.dbox = new System.Windows.Forms.TextBox();
            this.dbtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // backbtnn
            // 
            this.backbtnn.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.backbtnn.ForeColor = System.Drawing.Color.DarkCyan;
            this.backbtnn.Location = new System.Drawing.Point(25, 21);
            this.backbtnn.Name = "backbtnn";
            this.backbtnn.Size = new System.Drawing.Size(96, 44);
            this.backbtnn.TabIndex = 14;
            this.backbtnn.Text = "Back";
            this.backbtnn.UseVisualStyleBackColor = true;
            this.backbtnn.Click += new System.EventHandler(this.backbtnn_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.label3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label3.Location = new System.Drawing.Point(452, 237);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(107, 31);
            this.label3.TabIndex = 13;
            this.label3.Text = "Amount";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Nirmala UI", 30F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(332, 95);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(333, 54);
            this.label1.TabIndex = 11;
            this.label1.Text = "Deposit Amount";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // dbox
            // 
            this.dbox.Location = new System.Drawing.Point(395, 285);
            this.dbox.Name = "dbox";
            this.dbox.Size = new System.Drawing.Size(224, 20);
            this.dbox.TabIndex = 10;
            // 
            // dbtn
            // 
            this.dbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.dbtn.ForeColor = System.Drawing.Color.DarkCyan;
            this.dbtn.Location = new System.Drawing.Point(439, 418);
            this.dbtn.Name = "dbtn";
            this.dbtn.Size = new System.Drawing.Size(130, 51);
            this.dbtn.TabIndex = 8;
            this.dbtn.Text = "Deposit";
            this.dbtn.UseVisualStyleBackColor = true;
            this.dbtn.Click += new System.EventHandler(this.tabtn_Click);
            // 
            // Deposit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkCyan;
            this.ClientSize = new System.Drawing.Size(972, 555);
            this.Controls.Add(this.backbtnn);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dbox);
            this.Controls.Add(this.dbtn);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Deposit";
            this.Text = "Deposit";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Deposit_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button backbtnn;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox dbox;
        private System.Windows.Forms.Button dbtn;
    }
}