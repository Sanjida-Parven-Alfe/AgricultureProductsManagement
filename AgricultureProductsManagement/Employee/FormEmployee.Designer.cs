namespace AgricultureProductsManagement.Employee
{
    partial class FormEmployee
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
            this.btnEmpProducts = new System.Windows.Forms.Button();
            this.btnEmpLogOut = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.pnlEmployeeDashboard = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Bookman Old Style", 16.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(12, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(318, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "Employee Dashboard";
            // 
            // btnEmpProducts
            // 
            this.btnEmpProducts.FlatAppearance.BorderSize = 0;
            this.btnEmpProducts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEmpProducts.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEmpProducts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(241)))), ((int)(((byte)(200)))));
            this.btnEmpProducts.Location = new System.Drawing.Point(125, 230);
            this.btnEmpProducts.Name = "btnEmpProducts";
            this.btnEmpProducts.Size = new System.Drawing.Size(143, 36);
            this.btnEmpProducts.TabIndex = 3;
            this.btnEmpProducts.Text = "Products";
            this.btnEmpProducts.UseVisualStyleBackColor = true;
            this.btnEmpProducts.Click += new System.EventHandler(this.btnEmpProducts_Click);
            // 
            // btnEmpLogOut
            // 
            this.btnEmpLogOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(202)))), ((int)(((byte)(236)))));
            this.btnEmpLogOut.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnEmpLogOut.FlatAppearance.BorderSize = 0;
            this.btnEmpLogOut.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEmpLogOut.Location = new System.Drawing.Point(44, 489);
            this.btnEmpLogOut.Name = "btnEmpLogOut";
            this.btnEmpLogOut.Size = new System.Drawing.Size(171, 38);
            this.btnEmpLogOut.TabIndex = 9;
            this.btnEmpLogOut.Text = "<<  Log Out";
            this.btnEmpLogOut.UseVisualStyleBackColor = false;
            this.btnEmpLogOut.Click += new System.EventHandler(this.btnEmpLogOut_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(53)))), ((int)(((byte)(18)))));
            this.panel1.Controls.Add(this.btnEmpLogOut);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.btnEmpProducts);
            this.panel1.Controls.Add(this.pictureBox5);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(343, 596);
            this.panel1.TabIndex = 10;
            // 
            // panel3
            // 
            this.panel3.Location = new System.Drawing.Point(343, 205);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(247, 88);
            this.panel3.TabIndex = 0;
            // 
            // pictureBox5
            // 
            this.pictureBox5.Image = global::AgricultureProductsManagement.Properties.Resources.products;
            this.pictureBox5.Location = new System.Drawing.Point(38, 226);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(51, 45);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox5.TabIndex = 7;
            this.pictureBox5.TabStop = false;
            // 
            // pnlEmployeeDashboard
            // 
            this.pnlEmployeeDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(247)))), ((int)(((byte)(203)))));
            this.pnlEmployeeDashboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEmployeeDashboard.Location = new System.Drawing.Point(343, 0);
            this.pnlEmployeeDashboard.Name = "pnlEmployeeDashboard";
            this.pnlEmployeeDashboard.Size = new System.Drawing.Size(777, 596);
            this.pnlEmployeeDashboard.TabIndex = 11;
            // 
            // FormEmployee
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1120, 596);
            this.Controls.Add(this.pnlEmployeeDashboard);
            this.Controls.Add(this.panel1);
            this.MaximizeBox = false;
            this.Name = "FormEmployee";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormEmployee";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnEmpProducts;
        private System.Windows.Forms.Button btnEmpLogOut;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.Panel pnlEmployeeDashboard;
    }
}