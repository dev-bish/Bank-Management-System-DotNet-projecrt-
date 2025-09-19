namespace WindowsFormsApp2
{
    partial class RegistrationForm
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
            this.button1 = new System.Windows.Forms.Button();
            this.Back_to_Login_link = new System.Windows.Forms.LinkLabel();
            this.label1 = new System.Windows.Forms.Label();
            this.genderComboBox = new System.Windows.Forms.ComboBox();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.tbPhone = new System.Windows.Forms.TextBox();
            this.tbAddress = new System.Windows.Forms.TextBox();
            this.tbEmail = new System.Windows.Forms.TextBox();
            this.Tbp = new System.Windows.Forms.TextBox();
            this.tbFatherName = new System.Windows.Forms.TextBox();
            this.Tbname = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.RFname = new System.Windows.Forms.Label();
            this.Rpawd = new System.Windows.Forms.Label();
            this.Rname = new System.Windows.Forms.Label();
            this.Tbi = new System.Windows.Forms.TextBox();
            this.Rid = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.DarkCyan;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.button1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.button1.Location = new System.Drawing.Point(396, 472);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(239, 43);
            this.button1.TabIndex = 0;
            this.button1.Text = "Sign in";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Back_to_Login_link
            // 
            this.Back_to_Login_link.AutoSize = true;
            this.Back_to_Login_link.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.Back_to_Login_link.LinkColor = System.Drawing.Color.DarkCyan;
            this.Back_to_Login_link.Location = new System.Drawing.Point(251, 481);
            this.Back_to_Login_link.Name = "Back_to_Login_link";
            this.Back_to_Login_link.Size = new System.Drawing.Size(110, 20);
            this.Back_to_Login_link.TabIndex = 1;
            this.Back_to_Login_link.TabStop = true;
            this.Back_to_Login_link.Text = "Back to Login ";
            this.Back_to_Login_link.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.DarkCyan;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(1, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(970, 44);
            this.label1.TabIndex = 2;
            this.label1.Text = "Registration form";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // genderComboBox
            // 
            this.genderComboBox.FormattingEnabled = true;
            this.genderComboBox.Location = new System.Drawing.Point(393, 298);
            this.genderComboBox.Name = "genderComboBox";
            this.genderComboBox.Size = new System.Drawing.Size(242, 21);
            this.genderComboBox.TabIndex = 26;
            this.genderComboBox.SelectedIndexChanged += new System.EventHandler(this.genderComboBox_SelectedIndexChanged);
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(393, 165);
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(242, 20);
            this.numericUpDown1.TabIndex = 25;
            // 
            // tbPhone
            // 
            this.tbPhone.Location = new System.Drawing.Point(393, 199);
            this.tbPhone.Name = "tbPhone";
            this.tbPhone.Size = new System.Drawing.Size(242, 20);
            this.tbPhone.TabIndex = 23;
            // 
            // tbAddress
            // 
            this.tbAddress.Location = new System.Drawing.Point(393, 231);
            this.tbAddress.Name = "tbAddress";
            this.tbAddress.Size = new System.Drawing.Size(242, 20);
            this.tbAddress.TabIndex = 22;
            // 
            // tbEmail
            // 
            this.tbEmail.Location = new System.Drawing.Point(393, 267);
            this.tbEmail.Name = "tbEmail";
            this.tbEmail.Size = new System.Drawing.Size(242, 20);
            this.tbEmail.TabIndex = 21;
            // 
            // Tbp
            // 
            this.Tbp.Location = new System.Drawing.Point(393, 337);
            this.Tbp.Name = "Tbp";
            this.Tbp.Size = new System.Drawing.Size(242, 20);
            this.Tbp.TabIndex = 20;
            this.Tbp.UseSystemPasswordChar = true;
            // 
            // tbFatherName
            // 
            this.tbFatherName.Location = new System.Drawing.Point(393, 140);
            this.tbFatherName.Name = "tbFatherName";
            this.tbFatherName.Size = new System.Drawing.Size(242, 20);
            this.tbFatherName.TabIndex = 19;
            // 
            // Tbname
            // 
            this.Tbname.Location = new System.Drawing.Point(393, 114);
            this.Tbname.Name = "Tbname";
            this.Tbname.Size = new System.Drawing.Size(242, 20);
            this.Tbname.TabIndex = 24;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.label2.Location = new System.Drawing.Point(256, 160);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(48, 25);
            this.label2.TabIndex = 18;
            this.label2.Text = "Age";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.label6.Location = new System.Drawing.Point(256, 194);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(140, 25);
            this.label6.TabIndex = 17;
            this.label6.Text = "Phone number";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.label5.Location = new System.Drawing.Point(256, 226);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(85, 25);
            this.label5.TabIndex = 16;
            this.label5.Text = "Address";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.label7.Location = new System.Drawing.Point(256, 261);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(60, 25);
            this.label7.TabIndex = 15;
            this.label7.Text = "Email";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.label8.Location = new System.Drawing.Point(256, 294);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(77, 25);
            this.label8.TabIndex = 14;
            this.label8.Text = "Gender";
            // 
            // RFname
            // 
            this.RFname.AutoSize = true;
            this.RFname.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.RFname.Location = new System.Drawing.Point(256, 135);
            this.RFname.Name = "RFname";
            this.RFname.Size = new System.Drawing.Size(125, 25);
            this.RFname.TabIndex = 12;
            this.RFname.Text = "Father Name";
            // 
            // Rpawd
            // 
            this.Rpawd.AutoSize = true;
            this.Rpawd.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.Rpawd.Location = new System.Drawing.Point(257, 332);
            this.Rpawd.Name = "Rpawd";
            this.Rpawd.Size = new System.Drawing.Size(98, 25);
            this.Rpawd.TabIndex = 13;
            this.Rpawd.Text = "Password";
            // 
            // Rname
            // 
            this.Rname.AutoSize = true;
            this.Rname.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.Rname.Location = new System.Drawing.Point(256, 109);
            this.Rname.Name = "Rname";
            this.Rname.Size = new System.Drawing.Size(100, 25);
            this.Rname.TabIndex = 11;
            this.Rname.Text = "Full Name";
            // 
            // Tbi
            // 
            this.Tbi.Location = new System.Drawing.Point(393, 371);
            this.Tbi.Name = "Tbi";
            this.Tbi.Size = new System.Drawing.Size(242, 20);
            this.Tbi.TabIndex = 28;
            // 
            // Rid
            // 
            this.Rid.AutoSize = true;
            this.Rid.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.Rid.Location = new System.Drawing.Point(256, 366);
            this.Rid.Name = "Rid";
            this.Rid.Size = new System.Drawing.Size(31, 25);
            this.Rid.TabIndex = 27;
            this.Rid.Text = "ID";
            // 
            // RegistrationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(972, 587);
            this.Controls.Add(this.Tbi);
            this.Controls.Add(this.Rid);
            this.Controls.Add(this.genderComboBox);
            this.Controls.Add(this.numericUpDown1);
            this.Controls.Add(this.tbPhone);
            this.Controls.Add(this.tbAddress);
            this.Controls.Add(this.tbEmail);
            this.Controls.Add(this.Tbp);
            this.Controls.Add(this.tbFatherName);
            this.Controls.Add(this.Tbname);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.RFname);
            this.Controls.Add(this.Rpawd);
            this.Controls.Add(this.Rname);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Back_to_Login_link);
            this.Controls.Add(this.button1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "RegistrationForm";
            this.Text = "RegistrationForm";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.RegistrationForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.LinkLabel Back_to_Login_link;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox genderComboBox;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.TextBox tbPhone;
        private System.Windows.Forms.TextBox tbAddress;
        private System.Windows.Forms.TextBox tbEmail;
        private System.Windows.Forms.TextBox Tbp;
        private System.Windows.Forms.TextBox tbFatherName;
        private System.Windows.Forms.TextBox Tbname;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label RFname;
        private System.Windows.Forms.Label Rpawd;
        private System.Windows.Forms.Label Rname;
        private System.Windows.Forms.TextBox Tbi;
        private System.Windows.Forms.Label Rid;
    }
}