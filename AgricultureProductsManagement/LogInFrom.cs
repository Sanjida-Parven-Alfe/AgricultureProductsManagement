using AgricultureProductsManagement.Employee;
using AgricultureProductsManagement.Manager;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AgricultureProductsManagement
{
    public partial class LogInFrom : Form
    {
        // Add this field to manage the database connection
        private DataAccess Da { get; set; }

        public LogInFrom()
        {
            InitializeComponent();
            this.Da = new DataAccess();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtUserIDLogin.Text) || string.IsNullOrEmpty(txtPasswordLogin.Text))
                {
                    MessageBox.Show("Please Enter the Information", "Missing Fields", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Query to check login credentials for Manager
                string sql = $"SELECT * FROM ManagerInfo WHERE mngid = '{txtUserIDLogin.Text}' AND mngpassword = '{txtPasswordLogin.Text}'";
                DataTable dt = this.Da.ExecuteQueryTable(sql);

                // If a record is found in ManagerInfo
                if (dt.Rows.Count == 1)
                {
                    MessageBox.Show("Login Successful as Manager!");
                    string managerName = dt.Rows[0]["mngname"].ToString();

                    // Redirect to Manager Dashboard
                    FormManager managerDashboard = new FormManager(managerName);
                    this.Hide();
                    managerDashboard.Show();
                }
                else
                {
                    // Check if login credentials match Employee table
                    sql = $"SELECT * FROM EmployeeInfo WHERE empid = '{txtUserIDLogin.Text}' AND emppassword = '{txtPasswordLogin.Text}'";
                    dt = this.Da.ExecuteQueryTable(sql);

                    if (dt.Rows.Count == 1)
                    {
                        MessageBox.Show("Login Successful as Employee!");
                        string employeeName = dt.Rows[0]["empname"].ToString();

                        // Redirect to Employee Dashboard
                        FormEmployee employeeDashboard = new FormEmployee(employeeName);
                        this.Hide();
                        employeeDashboard.Show();
                    }
                    else
                    {
                        MessageBox.Show("Invalid ID or Password!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Occurred: " + ex.Message);
            }

        }

        private void btnLoginClear_Click(object sender, EventArgs e)
        {
            this.txtUserIDLogin.Clear();
            this.txtPasswordLogin.Text = "";
        }

        private void LogInFrom_Load(object sender, EventArgs e)
        {

        }
    }
}
