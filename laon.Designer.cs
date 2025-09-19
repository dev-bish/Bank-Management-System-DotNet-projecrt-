namespace WindowsFormsApp2
{
    partial class laon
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
            this.label2 = new System.Windows.Forms.Label();
            this.cbloantype = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.applybtn = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.amounttbox = new System.Windows.Forms.MaskedTextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.backtouserMbtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(368, 351);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(188, 40);
            this.label2.TabIndex = 1;
            this.label2.Text = " Choose Loan Type:\n";
            // 
            // cbloantype
            // 
            this.cbloantype.FormattingEnabled = true;
            this.cbloantype.Location = new System.Drawing.Point(598, 356);
            this.cbloantype.Name = "cbloantype";
            this.cbloantype.Size = new System.Drawing.Size(151, 21);
            this.cbloantype.TabIndex = 2;
            this.cbloantype.Text = "SELECT";
            this.cbloantype.SelectedIndexChanged += new System.EventHandler(this.reset);
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.DarkCyan;
            this.label3.Font = new System.Drawing.Font("Nirmala UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label3.Location = new System.Drawing.Point(1, 18);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(963, 41);
            this.label3.TabIndex = 1;
            this.label3.Text = " Islamic Loan Request                                 ";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.DarkCyan;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(272, 278);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(692, 43);
            this.label1.TabIndex = 1;
            this.label1.Text = "Loan Details ";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(368, 400);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(224, 40);
            this.label4.TabIndex = 1;
            this.label4.Text = "Requested Amount (PKR):";
            // 
            // label7
            // 
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("Nirmala UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(28, 126);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(891, 83);
            this.label7.TabIndex = 3;
            this.label7.Text = " All loans provided under this system are based on Islamic principles. No interes" +
    "t (Riba) is charged. Loans are provided to help the community and must be repaid" +
    " as agreed. ";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // applybtn
            // 
            this.applybtn.BackColor = System.Drawing.Color.DarkCyan;
            this.applybtn.Font = new System.Drawing.Font("Nirmala UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.applybtn.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.applybtn.Location = new System.Drawing.Point(683, 488);
            this.applybtn.Name = "applybtn";
            this.applybtn.Size = new System.Drawing.Size(176, 44);
            this.applybtn.TabIndex = 4;
            this.applybtn.Text = "Apply";
            this.applybtn.UseVisualStyleBackColor = false;
            this.applybtn.Click += new System.EventHandler(this.applybtn_Click);
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Nirmala UI", 15F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.DarkCyan;
            this.label8.Location = new System.Drawing.Point(23, 78);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(182, 32);
            this.label8.TabIndex = 1;
            this.label8.Text = "Important Note:";
            this.label8.Click += new System.EventHandler(this.label5_Click);
            // 
            // amounttbox
            // 
            this.amounttbox.Location = new System.Drawing.Point(598, 405);
            this.amounttbox.Name = "amounttbox";
            this.amounttbox.Size = new System.Drawing.Size(261, 20);
            this.amounttbox.TabIndex = 6;
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = global::WindowsFormsApp2.Properties.Resources.loan;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.panel1.Location = new System.Drawing.Point(1, 289);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(272, 273);
            this.panel1.TabIndex = 7;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // backtouserMbtn
            // 
            this.backtouserMbtn.BackColor = System.Drawing.Color.DarkCyan;
            this.backtouserMbtn.Font = new System.Drawing.Font("Nirmala UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.backtouserMbtn.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.backtouserMbtn.Location = new System.Drawing.Point(346, 488);
            this.backtouserMbtn.Name = "backtouserMbtn";
            this.backtouserMbtn.Size = new System.Drawing.Size(176, 44);
            this.backtouserMbtn.TabIndex = 8;
            this.backtouserMbtn.Text = "Back";
            this.backtouserMbtn.UseVisualStyleBackColor = false;
            this.backtouserMbtn.Click += new System.EventHandler(this.backtouserMbtn_Click);
            // 
            // laon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(976, 563);
            this.Controls.Add(this.backtouserMbtn);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.amounttbox);
            this.Controls.Add(this.applybtn);
            this.Controls.Add(this.cbloantype);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "laon";
            this.Text = "laon";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.laon_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbloantype;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button applybtn;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.MaskedTextBox amounttbox;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button backtouserMbtn;
    }
}