namespace WindowsFormsApp2
{
    partial class LoanApprovalForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoanApprovalForm));
            this.back = new System.Windows.Forms.Button();
            this.loan = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.approveBtn = new System.Windows.Forms.Button();
            this.rejectBtn = new System.Windows.Forms.Button();
            this.loanGridView = new System.Windows.Forms.DataGridView();
            this.btnExportExcel = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.printPreviewDialog1 = new System.Windows.Forms.PrintPreviewDialog();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            ((System.ComponentModel.ISupportInitialize)(this.loanGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // back
            // 
            this.back.BackColor = System.Drawing.Color.DarkCyan;
            this.back.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.back.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.back.Location = new System.Drawing.Point(41, 65);
            this.back.Name = "back";
            this.back.Size = new System.Drawing.Size(133, 40);
            this.back.TabIndex = 10;
            this.back.Text = "Back";
            this.back.UseVisualStyleBackColor = false;
            this.back.Click += new System.EventHandler(this.back_Click_1);
            // 
            // loan
            // 
            this.loan.AutoSize = true;
            this.loan.Font = new System.Drawing.Font("Nirmala UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.loan.ForeColor = System.Drawing.Color.DarkCyan;
            this.loan.Location = new System.Drawing.Point(196, 69);
            this.loan.Name = "loan";
            this.loan.Size = new System.Drawing.Size(158, 30);
            this.loan.TabIndex = 9;
            this.loan.Text = "For status/info";
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.DarkCyan;
            this.label1.Font = new System.Drawing.Font("Nirmala UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(-1, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(953, 33);
            this.label1.TabIndex = 8;
            this.label1.Text = "LOAN APPROVAL MENU";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // approveBtn
            // 
            this.approveBtn.BackColor = System.Drawing.Color.DarkCyan;
            this.approveBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.approveBtn.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.approveBtn.Location = new System.Drawing.Point(330, 413);
            this.approveBtn.Name = "approveBtn";
            this.approveBtn.Size = new System.Drawing.Size(126, 41);
            this.approveBtn.TabIndex = 6;
            this.approveBtn.Text = "Approve selected loan";
            this.approveBtn.UseVisualStyleBackColor = false;
            this.approveBtn.Click += new System.EventHandler(this.approveBtn_Click_1);
            // 
            // rejectBtn
            // 
            this.rejectBtn.BackColor = System.Drawing.Color.DarkCyan;
            this.rejectBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.rejectBtn.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.rejectBtn.Location = new System.Drawing.Point(93, 413);
            this.rejectBtn.Name = "rejectBtn";
            this.rejectBtn.Size = new System.Drawing.Size(134, 38);
            this.rejectBtn.TabIndex = 7;
            this.rejectBtn.Text = "Reject selected loan";
            this.rejectBtn.UseVisualStyleBackColor = false;
            this.rejectBtn.Click += new System.EventHandler(this.rejectBtn_Click_1);
            // 
            // loanGridView
            // 
            this.loanGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.loanGridView.Location = new System.Drawing.Point(41, 111);
            this.loanGridView.Name = "loanGridView";
            this.loanGridView.Size = new System.Drawing.Size(867, 263);
            this.loanGridView.TabIndex = 5;
            this.loanGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.loanGridView_CellContentClick);
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.BackColor = System.Drawing.Color.DarkCyan;
            this.btnExportExcel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btnExportExcel.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnExportExcel.Location = new System.Drawing.Point(697, 390);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(172, 34);
            this.btnExportExcel.TabIndex = 11;
            this.btnExportExcel.Text = "ExportExcel";
            this.btnExportExcel.UseVisualStyleBackColor = false;
            this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.DarkCyan;
            this.btnPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btnPrint.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnPrint.Location = new System.Drawing.Point(697, 430);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(112, 35);
            this.btnPrint.TabIndex = 12;
            this.btnPrint.Text = "Print";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // printPreviewDialog1
            // 
            this.printPreviewDialog1.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.ClientSize = new System.Drawing.Size(400, 300);
            this.printPreviewDialog1.Enabled = true;
            this.printPreviewDialog1.Icon = ((System.Drawing.Icon)(resources.GetObject("printPreviewDialog1.Icon")));
            this.printPreviewDialog1.Name = "printPreviewDialog1";
            this.printPreviewDialog1.Visible = false;
            // 
            // printDocument1
            // 
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            // 
            // LoanApprovalForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(952, 487);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnExportExcel);
            this.Controls.Add(this.back);
            this.Controls.Add(this.loan);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.approveBtn);
            this.Controls.Add(this.rejectBtn);
            this.Controls.Add(this.loanGridView);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "LoanApprovalForm";
            this.Text = "LoanApprovalForm";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.LoanApprovalForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.loanGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button back;
        private System.Windows.Forms.Label loan;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button approveBtn;
        private System.Windows.Forms.Button rejectBtn;
        private System.Windows.Forms.DataGridView loanGridView;
        private System.Windows.Forms.Button btnExportExcel;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;
        private System.Drawing.Printing.PrintDocument printDocument1;
    }
}