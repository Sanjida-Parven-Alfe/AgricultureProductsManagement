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
    public partial class FormManager : Form
    {
        private string managerId; 
        private UserControl currentControl; 

        public FormManager(string managerName)
        {
            this.managerId = managerId; 
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtMngId_TextChanged(object sender, EventArgs e)
        {

        }

       
        private void ViewUserControl(UserControl control)
        {
            if (currentControl != null)
            {
                pnlManagerDashboard.Controls.Remove(currentControl); 
                currentControl.Dispose(); 
            }

            currentControl = control; 
            control.Dock = DockStyle.Fill; 
            pnlManagerDashboard.Controls.Add(control); 
            control.Visible = true; 
        }


        private void btnMngEmployee_Click(object sender, EventArgs e)
        {
            
            ViewUserControl(new UserControlManageEmployee(this.managerId));
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            
            ViewUserControl(new UserControlManageProducts());
        }



        private void btnMngLogOut_Click(object sender, EventArgs e)
        {
            LogInFrom loginForm = new LogInFrom();
            loginForm.Show();
            this.Hide();
        }
    }
}
