namespace AgricultureProductsManagement.Manager
{
    partial class UserControlManageEmployee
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.dgvManageEmployee = new System.Windows.Forms.DataGridView();
            this.empid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.empname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.empphoneno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.emppassword = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.emprole = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.empjoindate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnMngEmpShowDetails = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.dtpempJoinDate = new System.Windows.Forms.DateTimePicker();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btnMngEmpRemove = new System.Windows.Forms.Button();
            this.btnMngEmpSave = new System.Windows.Forms.Button();
            this.btnMngEmpClear = new System.Windows.Forms.Button();
            this.cmboxRole = new System.Windows.Forms.ComboBox();
            this.txtMngEmpPass = new System.Windows.Forms.TextBox();
            this.txtMngEmpPhNo = new System.Windows.Forms.TextBox();
            this.txtMngEmpName = new System.Windows.Forms.TextBox();
            this.txtMngEmpId = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvManageEmployee)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dgvManageEmployee);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 381);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(777, 215);
            this.panel1.TabIndex = 0;
            // 
            // dgvManageEmployee
            // 
            this.dgvManageEmployee.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvManageEmployee.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.empid,
            this.empname,
            this.empphoneno,
            this.emppassword,
            this.emprole,
            this.empjoindate});
            this.dgvManageEmployee.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvManageEmployee.Location = new System.Drawing.Point(0, 0);
            this.dgvManageEmployee.Name = "dgvManageEmployee";
            this.dgvManageEmployee.RowHeadersWidth = 51;
            this.dgvManageEmployee.RowTemplate.Height = 24;
            this.dgvManageEmployee.Size = new System.Drawing.Size(777, 215);
            this.dgvManageEmployee.TabIndex = 0;
            // 
            // empid
            // 
            this.empid.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.empid.DataPropertyName = "empid";
            this.empid.HeaderText = "User ID";
            this.empid.MinimumWidth = 6;
            this.empid.Name = "empid";
            // 
            // empname
            // 
            this.empname.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.empname.DataPropertyName = "empname";
            this.empname.HeaderText = "User Name";
            this.empname.MinimumWidth = 6;
            this.empname.Name = "empname";
            // 
            // empphoneno
            // 
            this.empphoneno.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.empphoneno.DataPropertyName = "empphoneno";
            this.empphoneno.HeaderText = "Phone Number";
            this.empphoneno.MinimumWidth = 6;
            this.empphoneno.Name = "empphoneno";
            // 
            // emppassword
            // 
            this.emppassword.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.emppassword.DataPropertyName = "emppassword";
            this.emppassword.HeaderText = "Password";
            this.emppassword.MinimumWidth = 6;
            this.emppassword.Name = "emppassword";
            // 
            // emprole
            // 
            this.emprole.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.emprole.DataPropertyName = "emprole";
            this.emprole.HeaderText = "Role";
            this.emprole.MinimumWidth = 6;
            this.emprole.Name = "emprole";
            // 
            // empjoindate
            // 
            this.empjoindate.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.empjoindate.DataPropertyName = "empjoindate";
            this.empjoindate.HeaderText = "Join Date";
            this.empjoindate.MinimumWidth = 6;
            this.empjoindate.Name = "empjoindate";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(247)))), ((int)(((byte)(203)))));
            this.panel2.Controls.Add(this.btnMngEmpShowDetails);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 326);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(777, 55);
            this.panel2.TabIndex = 1;
            // 
            // btnMngEmpShowDetails
            // 
            this.btnMngEmpShowDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(125)))), ((int)(((byte)(35)))));
            this.btnMngEmpShowDetails.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnMngEmpShowDetails.FlatAppearance.BorderSize = 0;
            this.btnMngEmpShowDetails.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMngEmpShowDetails.ForeColor = System.Drawing.Color.White;
            this.btnMngEmpShowDetails.Location = new System.Drawing.Point(571, 6);
            this.btnMngEmpShowDetails.Name = "btnMngEmpShowDetails";
            this.btnMngEmpShowDetails.Size = new System.Drawing.Size(184, 35);
            this.btnMngEmpShowDetails.TabIndex = 17;
            this.btnMngEmpShowDetails.Text = "Show Details";
            this.btnMngEmpShowDetails.UseVisualStyleBackColor = false;
            this.btnMngEmpShowDetails.Click += new System.EventHandler(this.btnMngEmpShowDetails_Click);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(247)))), ((int)(((byte)(203)))));
            this.panel3.Controls.Add(this.dtpempJoinDate);
            this.panel3.Controls.Add(this.pictureBox2);
            this.panel3.Controls.Add(this.label7);
            this.panel3.Controls.Add(this.btnMngEmpRemove);
            this.panel3.Controls.Add(this.btnMngEmpSave);
            this.panel3.Controls.Add(this.btnMngEmpClear);
            this.panel3.Controls.Add(this.cmboxRole);
            this.panel3.Controls.Add(this.txtMngEmpPass);
            this.panel3.Controls.Add(this.txtMngEmpPhNo);
            this.panel3.Controls.Add(this.txtMngEmpName);
            this.panel3.Controls.Add(this.txtMngEmpId);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.label5);
            this.panel3.Controls.Add(this.label4);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Controls.Add(this.label2);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(777, 326);
            this.panel3.TabIndex = 2;
            // 
            // dtpempJoinDate
            // 
            this.dtpempJoinDate.CalendarForeColor = System.Drawing.Color.Black;
            this.dtpempJoinDate.CustomFormat = "yyyy-mm-dd";
            this.dtpempJoinDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpempJoinDate.Location = new System.Drawing.Point(500, 120);
            this.dtpempJoinDate.Name = "dtpempJoinDate";
            this.dtpempJoinDate.Size = new System.Drawing.Size(231, 22);
            this.dtpempJoinDate.TabIndex = 19;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::AgricultureProductsManagement.Properties.Resources.Employee;
            this.pictureBox2.Location = new System.Drawing.Point(720, 3);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(54, 54);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox2.TabIndex = 18;
            this.pictureBox2.TabStop = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Bookman Old Style", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(53)))), ((int)(((byte)(18)))));
            this.label7.Location = new System.Drawing.Point(281, 10);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(196, 24);
            this.label7.TabIndex = 17;
            this.label7.Text = "Manage Employee";
            // 
            // btnMngEmpRemove
            // 
            this.btnMngEmpRemove.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(125)))), ((int)(((byte)(35)))));
            this.btnMngEmpRemove.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnMngEmpRemove.FlatAppearance.BorderSize = 0;
            this.btnMngEmpRemove.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMngEmpRemove.ForeColor = System.Drawing.Color.White;
            this.btnMngEmpRemove.Location = new System.Drawing.Point(265, 255);
            this.btnMngEmpRemove.Name = "btnMngEmpRemove";
            this.btnMngEmpRemove.Size = new System.Drawing.Size(107, 35);
            this.btnMngEmpRemove.TabIndex = 16;
            this.btnMngEmpRemove.Text = "Remove";
            this.btnMngEmpRemove.UseVisualStyleBackColor = false;
            this.btnMngEmpRemove.Click += new System.EventHandler(this.btnMngEmpRemove_Click);
            // 
            // btnMngEmpSave
            // 
            this.btnMngEmpSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(125)))), ((int)(((byte)(35)))));
            this.btnMngEmpSave.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnMngEmpSave.FlatAppearance.BorderSize = 0;
            this.btnMngEmpSave.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMngEmpSave.ForeColor = System.Drawing.Color.White;
            this.btnMngEmpSave.Location = new System.Drawing.Point(141, 255);
            this.btnMngEmpSave.Name = "btnMngEmpSave";
            this.btnMngEmpSave.Size = new System.Drawing.Size(89, 35);
            this.btnMngEmpSave.TabIndex = 15;
            this.btnMngEmpSave.Text = "Save";
            this.btnMngEmpSave.UseVisualStyleBackColor = false;
            this.btnMngEmpSave.Click += new System.EventHandler(this.btnMngEmpSave_Click);
            // 
            // btnMngEmpClear
            // 
            this.btnMngEmpClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(125)))), ((int)(((byte)(35)))));
            this.btnMngEmpClear.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnMngEmpClear.FlatAppearance.BorderSize = 0;
            this.btnMngEmpClear.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMngEmpClear.ForeColor = System.Drawing.Color.White;
            this.btnMngEmpClear.Location = new System.Drawing.Point(622, 199);
            this.btnMngEmpClear.Name = "btnMngEmpClear";
            this.btnMngEmpClear.Size = new System.Drawing.Size(106, 35);
            this.btnMngEmpClear.TabIndex = 14;
            this.btnMngEmpClear.Text = "Clear";
            this.btnMngEmpClear.UseVisualStyleBackColor = false;
            this.btnMngEmpClear.Click += new System.EventHandler(this.btnMngEmpClear_Click);
            // 
            // cmboxRole
            // 
            this.cmboxRole.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(238)))), ((int)(((byte)(251)))));
            this.cmboxRole.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold);
            this.cmboxRole.FormattingEnabled = true;
            this.cmboxRole.Items.AddRange(new object[] {
            "Admin",
            "Employee"});
            this.cmboxRole.Location = new System.Drawing.Point(497, 68);
            this.cmboxRole.Name = "cmboxRole";
            this.cmboxRole.Size = new System.Drawing.Size(231, 28);
            this.cmboxRole.TabIndex = 13;
            this.cmboxRole.Text = "Select Role";
            // 
            // txtMngEmpPass
            // 
            this.txtMngEmpPass.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(238)))), ((int)(((byte)(251)))));
            this.txtMngEmpPass.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMngEmpPass.Location = new System.Drawing.Point(141, 209);
            this.txtMngEmpPass.Name = "txtMngEmpPass";
            this.txtMngEmpPass.Size = new System.Drawing.Size(231, 28);
            this.txtMngEmpPass.TabIndex = 9;
            // 
            // txtMngEmpPhNo
            // 
            this.txtMngEmpPhNo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(238)))), ((int)(((byte)(251)))));
            this.txtMngEmpPhNo.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMngEmpPhNo.Location = new System.Drawing.Point(141, 162);
            this.txtMngEmpPhNo.Name = "txtMngEmpPhNo";
            this.txtMngEmpPhNo.Size = new System.Drawing.Size(231, 28);
            this.txtMngEmpPhNo.TabIndex = 8;
            // 
            // txtMngEmpName
            // 
            this.txtMngEmpName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(238)))), ((int)(((byte)(251)))));
            this.txtMngEmpName.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMngEmpName.Location = new System.Drawing.Point(141, 115);
            this.txtMngEmpName.Name = "txtMngEmpName";
            this.txtMngEmpName.Size = new System.Drawing.Size(231, 28);
            this.txtMngEmpName.TabIndex = 7;
            // 
            // txtMngEmpId
            // 
            this.txtMngEmpId.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(238)))), ((int)(((byte)(251)))));
            this.txtMngEmpId.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMngEmpId.Location = new System.Drawing.Point(141, 68);
            this.txtMngEmpId.Name = "txtMngEmpId";
            this.txtMngEmpId.ReadOnly = true;
            this.txtMngEmpId.Size = new System.Drawing.Size(231, 28);
            this.txtMngEmpId.TabIndex = 6;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial Narrow", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(417, 121);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(66, 20);
            this.label6.TabIndex = 5;
            this.label6.Text = "Join Date";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial Narrow", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(23, 212);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(68, 20);
            this.label5.TabIndex = 4;
            this.label5.Text = "Password";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial Narrow", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(417, 71);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(37, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "Role";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial Narrow", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(23, 165);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(99, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Phone Number";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial Narrow", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(23, 118);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "User Name";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Narrow", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(23, 71);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "User ID ";
            // 
            // UserControlManageEmployee
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "UserControlManageEmployee";
            this.Size = new System.Drawing.Size(777, 596);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvManageEmployee)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.DataGridView dgvManageEmployee;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtMngEmpName;
        private System.Windows.Forms.TextBox txtMngEmpId;
        private System.Windows.Forms.TextBox txtMngEmpPass;
        private System.Windows.Forms.TextBox txtMngEmpPhNo;
        private System.Windows.Forms.ComboBox cmboxRole;
        private System.Windows.Forms.Button btnMngEmpRemove;
        private System.Windows.Forms.Button btnMngEmpSave;
        private System.Windows.Forms.Button btnMngEmpClear;
        private System.Windows.Forms.Button btnMngEmpShowDetails;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.DataGridViewTextBoxColumn empid;
        private System.Windows.Forms.DataGridViewTextBoxColumn empname;
        private System.Windows.Forms.DataGridViewTextBoxColumn empphoneno;
        private System.Windows.Forms.DataGridViewTextBoxColumn emppassword;
        private System.Windows.Forms.DataGridViewTextBoxColumn emprole;
        private System.Windows.Forms.DataGridViewTextBoxColumn empjoindate;
        private System.Windows.Forms.DateTimePicker dtpempJoinDate;
    }
}
