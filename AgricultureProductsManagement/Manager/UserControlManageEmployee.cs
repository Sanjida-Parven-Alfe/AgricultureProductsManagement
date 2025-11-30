using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AgricultureProductsManagement.Manager
{
    public partial class UserControlManageEmployee : UserControl
    {
        private DataAccess Da { get; set; }
        private string managerId;

        public UserControlManageEmployee()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            PopulateEmployeeGrid();
        }

        public UserControlManageEmployee(string managerId) : this()
        {
            this.managerId = managerId;
            PopulateEmployeeGrid();
        }

       
        private void PopulateEmployeeGrid(string query = "SELECT * FROM EmployeeInfo ORDER BY empid ASC")
        {
            try
            {
                DataTable dt = this.Da.ExecuteQueryTable(query); // Fetch data from the database
                if (dt.Rows.Count > 0)
                {
                    this.dgvManageEmployee.DataSource = dt; // Bind data to the DataGridView
                }
                else
                {
                    MessageBox.Show("No data found in the EmployeeInfo table.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                this.dgvManageEmployee.ClearSelection(); // Clear any pre-selected rows
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading employee data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       
        private void ClearFields()
        {
            this.txtMngEmpId.Text = GenerateNewEmployeeId(); // Auto-generate new Employee ID
            this.txtMngEmpName.Clear();
            this.txtMngEmpPhNo.Clear();
            this.txtMngEmpPass.Clear();
            this.dtpempJoinDate.Value = DateTime.Today; // Reset DateTimePicker to today's date
            this.cmboxRole.SelectedIndex = -1;
        }

       
        private string GenerateNewEmployeeId()
        {
            try
            {
                // Fetch the highest current ID and calculate the next ID
                string sql = "SELECT MAX(CAST(SUBSTRING(empid, 3, LEN(empid) - 2) AS INT)) + 1 AS NewId FROM EmployeeInfo;";
                DataTable dt = this.Da.ExecuteQueryTable(sql);

                if (dt.Rows.Count > 0 && !string.IsNullOrEmpty(dt.Rows[0]["NewId"].ToString()))
                {
                    int newId = Convert.ToInt32(dt.Rows[0]["NewId"]);
                    return $"e-{newId:D3}"; 
                }
                else
                {
                    return "e-001"; 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating new Employee ID: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return string.Empty;
            }
        }


        private void btnMngEmpSave_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = $"SELECT * FROM EmployeeInfo WHERE empid = '{this.txtMngEmpId.Text}';";
                DataTable dt = this.Da.ExecuteQueryTable(sql);

                if (dt.Rows.Count == 1) // Update existing employee
                {
                    string updateQuery = $@"
                        UPDATE EmployeeInfo
                        SET empname = '{this.txtMngEmpName.Text}',
                            empphoneno = '{this.txtMngEmpPhNo.Text}',
                            emppassword = '{this.txtMngEmpPass.Text}',
                            emprole = '{this.cmboxRole.Text}',
                            empjoindate = '{this.dtpempJoinDate.Value:yyyy-MM-dd}' -- Format DateTimePicker value
                        WHERE empid = '{this.txtMngEmpId.Text}';";

                    int rowsAffected = this.Da.ExecuteDMLQuery(updateQuery);
                    MessageBox.Show(rowsAffected > 0 ? "Employee updated successfully!" : "No changes made.");
                }
                else // Insert new employee
                {
                    string insertQuery = $@"
                        INSERT INTO EmployeeInfo (empid, empname, emppassword, empphoneno, emprole, empjoindate)
                        VALUES ('{this.txtMngEmpId.Text}', '{this.txtMngEmpName.Text}', '{this.txtMngEmpPass.Text}', 
                                '{this.txtMngEmpPhNo.Text}', '{this.cmboxRole.Text}', '{this.dtpempJoinDate.Value:yyyy-MM-dd}');";

                    int rowsAffected = this.Da.ExecuteDMLQuery(insertQuery);
                    MessageBox.Show(rowsAffected > 0 ? "Employee added successfully!" : "Failed to add employee.");
                }

                PopulateEmployeeGrid(); // Refresh the DataGridView
                ClearFields(); // Clear input fields
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while saving employee data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnMngEmpRemove_Click(object sender, EventArgs e)
        {
            if (this.dgvManageEmployee.CurrentRow != null)
            {
                // Get the selected Employee ID from the DataGridView
                string selectedEmpId = this.dgvManageEmployee.CurrentRow.Cells["empid"].Value?.ToString();

                if (!string.IsNullOrEmpty(selectedEmpId))
                {
                    // Confirm before deletion
                    DialogResult result = MessageBox.Show($"Are you sure you want to remove Employee ID: {selectedEmpId}?",
                        "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            // SQL Query to delete the employee
                            string deleteQuery = $"DELETE FROM EmployeeInfo WHERE empid = '{selectedEmpId}';";
                            int rowsAffected = this.Da.ExecuteDMLQuery(deleteQuery);

                            MessageBox.Show(rowsAffected > 0 ? "Employee removed successfully!" : "Failed to remove employee.",
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Refresh the DataGridView and clear fields
                            PopulateEmployeeGrid();
                            ClearFields();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("An error occurred while removing employee data: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please select a valid employee record to remove.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Please select a row from the DataGridView to remove.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private void btnMngEmpClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        /// <summary>
        /// Shows details of the selected employee in the DataGridView.
        /// </summary>
        private void btnMngEmpShowDetails_Click(object sender, EventArgs e)
        {
            if (this.dgvManageEmployee.CurrentRow != null)
            {
                var selectedRow = this.dgvManageEmployee.CurrentRow;

                this.txtMngEmpId.Text = selectedRow.Cells["empid"].Value?.ToString() ?? string.Empty;
                this.txtMngEmpName.Text = selectedRow.Cells["empname"].Value?.ToString() ?? string.Empty;
                this.txtMngEmpPhNo.Text = selectedRow.Cells["empphoneno"].Value?.ToString() ?? string.Empty;
                this.txtMngEmpPass.Text = selectedRow.Cells["emppassword"].Value?.ToString() ?? string.Empty;
                this.cmboxRole.Text = selectedRow.Cells["emprole"].Value?.ToString() ?? string.Empty;

                if (DateTime.TryParse(selectedRow.Cells["empjoindate"].Value?.ToString(), out DateTime joinDate))
                {
                    this.dtpempJoinDate.Value = joinDate;
                }
                else
                {
                    this.dtpempJoinDate.Value = DateTime.Today;
                }
            }
            else
            {
                MessageBox.Show("Please select a row to view details.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
