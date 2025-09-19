namespace WindowsFormsApp2
{
    partial class LoginForm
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
            this.Sign_up_link = new System.Windows.Forms.LinkLabel();
            this.Login_Page_label1 = new System.Windows.Forms.Label();
            this.Name_label2 = new System.Windows.Forms.Label();
            this.Pwd_label3 = new System.Windows.Forms.Label();
            this.Login_link = new System.Windows.Forms.Button();
            this.LoginName_textBox1 = new System.Windows.Forms.TextBox();
            this.LoginPawd_textBox2 = new System.Windows.Forms.TextBox();
            this.btmsm = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // Sign_up_link
            // 
            this.Sign_up_link.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Sign_up_link.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Sign_up_link.ForeColor = System.Drawing.Color.DarkCyan;
            this.Sign_up_link.LinkColor = System.Drawing.Color.DarkCyan;
            this.Sign_up_link.Location = new System.Drawing.Point(523, 307);
            this.Sign_up_link.Name = "Sign_up_link";
            this.Sign_up_link.Size = new System.Drawing.Size(95, 28);
            this.Sign_up_link.TabIndex = 0;
            this.Sign_up_link.TabStop = true;
            this.Sign_up_link.Text = "Register";
            this.Sign_up_link.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.Sign_up_link.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // Login_Page_label1
            // 
            this.Login_Page_label1.BackColor = System.Drawing.Color.DarkCyan;
            this.Login_Page_label1.Font = new System.Drawing.Font("Nirmala UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Login_Page_label1.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.Login_Page_label1.Location = new System.Drawing.Point(388, 23);
            this.Login_Page_label1.Name = "Login_Page_label1";
            this.Login_Page_label1.Size = new System.Drawing.Size(286, 53);
            this.Login_Page_label1.TabIndex = 1;
            this.Login_Page_label1.Text = "Welcome Back";
            this.Login_Page_label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.Login_Page_label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // Name_label2
            // 
            this.Name_label2.AutoSize = true;
            this.Name_label2.Font = new System.Drawing.Font("Nirmala UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name_label2.Location = new System.Drawing.Point(420, 126);
            this.Name_label2.Name = "Name_label2";
            this.Name_label2.Size = new System.Drawing.Size(55, 20);
            this.Name_label2.TabIndex = 2;
            this.Name_label2.Text = "Name:";
            this.Name_label2.Click += new System.EventHandler(this.Name_label2_Click);
            // 
            // Pwd_label3
            // 
            this.Pwd_label3.AutoSize = true;
            this.Pwd_label3.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Pwd_label3.Location = new System.Drawing.Point(409, 168);
            this.Pwd_label3.Name = "Pwd_label3";
            this.Pwd_label3.Size = new System.Drawing.Size(85, 21);
            this.Pwd_label3.TabIndex = 3;
            this.Pwd_label3.Text = "Password:";
            // 
            // Login_link
            // 
            this.Login_link.BackColor = System.Drawing.Color.DarkCyan;
            this.Login_link.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Login_link.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.Login_link.Location = new System.Drawing.Point(486, 227);
            this.Login_link.Name = "Login_link";
            this.Login_link.Size = new System.Drawing.Size(88, 46);
            this.Login_link.TabIndex = 5;
            this.Login_link.Text = "Login";
            this.Login_link.UseVisualStyleBackColor = false;
            this.Login_link.Click += new System.EventHandler(this.Login_link_Click);
            // 
            // LoginName_textBox1
            // 
            this.LoginName_textBox1.Location = new System.Drawing.Point(511, 126);
            this.LoginName_textBox1.Name = "LoginName_textBox1";
            this.LoginName_textBox1.Size = new System.Drawing.Size(129, 20);
            this.LoginName_textBox1.TabIndex = 6;
            this.LoginName_textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // LoginPawd_textBox2
            // 
            this.LoginPawd_textBox2.Location = new System.Drawing.Point(511, 169);
            this.LoginPawd_textBox2.Name = "LoginPawd_textBox2";
            this.LoginPawd_textBox2.Size = new System.Drawing.Size(129, 20);
            this.LoginPawd_textBox2.TabIndex = 6;
            this.LoginPawd_textBox2.UseSystemPasswordChar = true;
            this.LoginPawd_textBox2.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // btmsm
            // 
            this.btmsm.BackColor = System.Drawing.Color.DarkCyan;
            this.btmsm.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btmsm.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.btmsm.Location = new System.Drawing.Point(438, 369);
            this.btmsm.Name = "btmsm";
            this.btmsm.Size = new System.Drawing.Size(173, 39);
            this.btmsm.TabIndex = 15;
            this.btmsm.Text = "Back to Main Menu";
            this.btmsm.UseVisualStyleBackColor = false;
            this.btmsm.Click += new System.EventHandler(this.btmm_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.DarkCyan;
            this.panel2.Controls.Add(this.label1);
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(316, 217);
            this.panel2.TabIndex = 17;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Nirmala UI", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.label1.Location = new System.Drawing.Point(9, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(310, 194);
            this.label1.TabIndex = 0;
            this.label1.Text = "BANK MANAGMENT SYSTEM";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Nirmala UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DarkCyan;
            this.label2.Location = new System.Drawing.Point(435, 314);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 17);
            this.label2.TabIndex = 18;
            this.label2.Text = "New User?";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkCyan;
            this.panel1.BackgroundImage = global::WindowsFormsApp2.Properties.Resources._4005730_14860_removebg_preview;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.panel1.Location = new System.Drawing.Point(0, 217);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(316, 220);
            this.panel1.TabIndex = 16;
            // 
            // LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(733, 436);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btmsm);
            this.Controls.Add(this.LoginPawd_textBox2);
            this.Controls.Add(this.LoginName_textBox1);
            this.Controls.Add(this.Login_link);
            this.Controls.Add(this.Pwd_label3);
            this.Controls.Add(this.Name_label2);
            this.Controls.Add(this.Login_Page_label1);
            this.Controls.Add(this.Sign_up_link);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "LoginForm";
            this.Text = "Form1";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.LoginForm_Load);
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.LinkLabel Sign_up_link;
        private System.Windows.Forms.Label Login_Page_label1;
        private System.Windows.Forms.Label Name_label2;
        private System.Windows.Forms.Label Pwd_label3;
        private System.Windows.Forms.Button Login_link;
        private System.Windows.Forms.TextBox LoginName_textBox1;
        private System.Windows.Forms.TextBox LoginPawd_textBox2;
        private System.Windows.Forms.Button btmsm;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}

