using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AgricultureProductsManagement.Employee
{
    public partial class FormEmployee : Form
    {
        private string employeeName;
        private UserControl currentControl; 
        public FormEmployee(string employeeName)
        {
            InitializeComponent();
            this.employeeName = employeeName;
        }

        // Helper method to switch UserControl
        private void ViewUserControl(UserControl control)
        {
            if (currentControl != null)
            {
                pnlEmployeeDashboard.Controls.Remove(currentControl); 
                currentControl.Dispose(); 
            }

            currentControl = control; 
            control.Dock = DockStyle.Fill; 
            pnlEmployeeDashboard.Controls.Add(control); 
            control.Visible = true; 
        }
        private void btnEmpProducts_Click(object sender, EventArgs e)
        {
            
            ViewUserControl(new AgricultureProductsManagement.Manager.UserControlManageProducts());
        }

        private void btnEmpLogOut_Click(object sender, EventArgs e)
        {
            LogInFrom loginForm = new LogInFrom();
            loginForm.Show();
            this.Hide();
        }
    }
}
