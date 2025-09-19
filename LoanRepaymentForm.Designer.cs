namespace WindowsFormsApp2
{
    partial class LoanRepaymentForm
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
            this.label2 = new System.Windows.Forms.Label();
            this.tbAmount = new System.Windows.Forms.TextBox();
            this.tbLoanID = new System.Windows.Forms.TextBox();
            this.btnRepay = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.lblBalance = new System.Windows.Forms.Label();
            this.lblLoanID = new System.Windows.Forms.Label();
            this.lblRemaining = new System.Windows.Forms.Label();
            this.lblLoanTotal = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.label1.Location = new System.Drawing.Point(306, 250);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Loan ID:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.label2.Location = new System.Drawing.Point(306, 288);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(147, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Repay Amount:";
            // 
            // tbAmount
            // 
            this.tbAmount.Location = new System.Drawing.Point(484, 293);
            this.tbAmount.Name = "tbAmount";
            this.tbAmount.Size = new System.Drawing.Size(194, 20);
            this.tbAmount.TabIndex = 2;
            // 
            // tbLoanID
            // 
            this.tbLoanID.Location = new System.Drawing.Point(484, 255);
            this.tbLoanID.Name = "tbLoanID";
            this.tbLoanID.Size = new System.Drawing.Size(194, 20);
            this.tbLoanID.TabIndex = 3;
            // 
            // btnRepay
            // 
            this.btnRepay.BackColor = System.Drawing.Color.DarkCyan;
            this.btnRepay.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.btnRepay.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnRepay.Location = new System.Drawing.Point(519, 404);
            this.btnRepay.Name = "btnRepay";
            this.btnRepay.Size = new System.Drawing.Size(125, 48);
            this.btnRepay.TabIndex = 4;
            this.btnRepay.Text = "Repay";
            this.btnRepay.UseVisualStyleBackColor = false;
            this.btnRepay.Click += new System.EventHandler(this.btnRepay_Click);
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.DarkCyan;
            this.btnBack.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.btnBack.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnBack.Location = new System.Drawing.Point(360, 404);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(125, 48);
            this.btnBack.TabIndex = 4;
            this.btnBack.Text = "Back to Menu\t";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // lblBalance
            // 
            this.lblBalance.Font = new System.Drawing.Font("Microsoft Sans Serif", 17F, System.Drawing.FontStyle.Bold);
            this.lblBalance.ForeColor = System.Drawing.Color.DarkCyan;
            this.lblBalance.Location = new System.Drawing.Point(297, 34);
            this.lblBalance.Name = "lblBalance";
            this.lblBalance.Size = new System.Drawing.Size(246, 33);
            this.lblBalance.TabIndex = 7;
            this.lblBalance.Text = "Balance";
            this.lblBalance.Click += new System.EventHandler(this.lblBalance_Click);
            // 
            // lblLoanID
            // 
            this.lblLoanID.Font = new System.Drawing.Font("Microsoft Sans Serif", 17F, System.Drawing.FontStyle.Bold);
            this.lblLoanID.ForeColor = System.Drawing.Color.DarkCyan;
            this.lblLoanID.Location = new System.Drawing.Point(297, 77);
            this.lblLoanID.Name = "lblLoanID";
            this.lblLoanID.Size = new System.Drawing.Size(232, 33);
            this.lblLoanID.TabIndex = 8;
            this.lblLoanID.Text = "Loan ID";
            this.lblLoanID.Click += new System.EventHandler(this.lblLoanID_Click);
            // 
            // lblRemaining
            // 
            this.lblRemaining.Font = new System.Drawing.Font("Microsoft Sans Serif", 17F, System.Drawing.FontStyle.Bold);
            this.lblRemaining.ForeColor = System.Drawing.Color.DarkCyan;
            this.lblRemaining.Location = new System.Drawing.Point(298, 162);
            this.lblRemaining.Name = "lblRemaining";
            this.lblRemaining.Size = new System.Drawing.Size(381, 33);
            this.lblRemaining.TabIndex = 9;
            this.lblRemaining.Text = "Remaining";
            this.lblRemaining.Click += new System.EventHandler(this.label3_Click);
            // 
            // lblLoanTotal
            // 
            this.lblLoanTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 17F, System.Drawing.FontStyle.Bold);
            this.lblLoanTotal.ForeColor = System.Drawing.Color.DarkCyan;
            this.lblLoanTotal.Location = new System.Drawing.Point(297, 119);
            this.lblLoanTotal.Name = "lblLoanTotal";
            this.lblLoanTotal.Size = new System.Drawing.Size(381, 33);
            this.lblLoanTotal.TabIndex = 10;
            this.lblLoanTotal.Text = "Total Payable";
            this.lblLoanTotal.Click += new System.EventHandler(this.label4_Click);
            // 
            // LoanRepaymentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(964, 525);
            this.Controls.Add(this.lblLoanTotal);
            this.Controls.Add(this.lblRemaining);
            this.Controls.Add(this.lblLoanID);
            this.Controls.Add(this.lblBalance);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnRepay);
            this.Controls.Add(this.tbLoanID);
            this.Controls.Add(this.tbAmount);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "LoanRepaymentForm";
            this.Text = "LoanRepaymentForm";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.LoanRepaymentForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbAmount;
        private System.Windows.Forms.TextBox tbLoanID;
        private System.Windows.Forms.Button btnRepay;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblBalance;
        private System.Windows.Forms.Label lblLoanID;
        private System.Windows.Forms.Label lblRemaining;
        private System.Windows.Forms.Label lblLoanTotal;
    }
}