namespace WindowsFormsApp2
{
    partial class AdminDashboard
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
            this.ViewAccbtn = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.deleteAccMenu = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.bankManagementSystemDataSet = new WindowsFormsApp2.BankManagementSystemDataSet();
            this.bb = new System.Windows.Forms.Button();
            this.btmsmbtn = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.bankManagementSystemDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // ViewAccbtn
            // 
            this.ViewAccbtn.BackColor = System.Drawing.Color.DarkCyan;
            this.ViewAccbtn.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ViewAccbtn.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.ViewAccbtn.Location = new System.Drawing.Point(614, 110);
            this.ViewAccbtn.Name = "ViewAccbtn";
            this.ViewAccbtn.Size = new System.Drawing.Size(315, 52);
            this.ViewAccbtn.TabIndex = 0;
            this.ViewAccbtn.Text = "View Registered Accounts";
            this.ViewAccbtn.UseVisualStyleBackColor = false;
            this.ViewAccbtn.Click += new System.EventHandler(this.ViewAccbtn_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.DarkCyan;
            this.button2.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.button2.Location = new System.Drawing.Point(614, 183);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(315, 56);
            this.button2.TabIndex = 1;
            this.button2.Text = "Loan Request ";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // deleteAccMenu
            // 
            this.deleteAccMenu.BackColor = System.Drawing.Color.DarkCyan;
            this.deleteAccMenu.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deleteAccMenu.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.deleteAccMenu.Location = new System.Drawing.Point(614, 271);
            this.deleteAccMenu.Name = "deleteAccMenu";
            this.deleteAccMenu.Size = new System.Drawing.Size(315, 50);
            this.deleteAccMenu.TabIndex = 2;
            this.deleteAccMenu.Text = "Delect Account";
            this.deleteAccMenu.UseVisualStyleBackColor = false;
            this.deleteAccMenu.Click += new System.EventHandler(this.button3_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.DarkCyan;
            this.label1.Font = new System.Drawing.Font("Nirmala UI", 17F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label1.Location = new System.Drawing.Point(0, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(976, 49);
            this.label1.TabIndex = 3;
            this.label1.Text = "Admin Dashboard";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // bankManagementSystemDataSet
            // 
            this.bankManagementSystemDataSet.DataSetName = "BankManagementSystemDataSet";
            this.bankManagementSystemDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // bb
            // 
            this.bb.BackColor = System.Drawing.Color.DarkCyan;
            this.bb.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bb.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.bb.Location = new System.Drawing.Point(614, 343);
            this.bb.Name = "bb";
            this.bb.Size = new System.Drawing.Size(315, 56);
            this.bb.TabIndex = 5;
            this.bb.Text = "Exit";
            this.bb.UseVisualStyleBackColor = false;
            this.bb.Click += new System.EventHandler(this.bb_Click);
            // 
            // btmsmbtn
            // 
            this.btmsmbtn.BackgroundImage = global::WindowsFormsApp2.Properties.Resources.admin;
            this.btmsmbtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btmsmbtn.Location = new System.Drawing.Point(2, 91);
            this.btmsmbtn.Name = "btmsmbtn";
            this.btmsmbtn.Size = new System.Drawing.Size(557, 309);
            this.btmsmbtn.TabIndex = 4;
            // 
            // AdminDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(976, 472);
            this.Controls.Add(this.bb);
            this.Controls.Add(this.btmsmbtn);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.deleteAccMenu);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.ViewAccbtn);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "AdminDashboard";
            this.Text = "AdminDashboard";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.AdminDashboard_Load);
            ((System.ComponentModel.ISupportInitialize)(this.bankManagementSystemDataSet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button ViewAccbtn;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button deleteAccMenu;
        private System.Windows.Forms.Label label1;
        private BankManagementSystemDataSet bankManagementSystemDataSet;
        private System.Windows.Forms.Panel btmsmbtn;
        private System.Windows.Forms.Button bb;
    }
}