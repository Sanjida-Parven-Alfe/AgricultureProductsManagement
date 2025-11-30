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
    public partial class UserControlManageProducts : UserControl
    {
        private DataAccess Da { get; set; }
        public UserControlManageProducts()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            PopulateProductGrid();
        }


        
        private void PopulateProductGrid(string query = "SELECT * FROM ProductInfo ORDER BY proid ASC")
        {
            try
            {
                DataTable dt = this.Da.ExecuteQueryTable(query); 
                if (dt.Rows.Count > 0)
                {
                    this.dgvManageProducts.DataSource = dt; 
                }
                else
                {
                    MessageBox.Show("No data found in the ProductInfo table.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                this.dgvManageProducts.ClearSelection(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading product data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       
        private void ClearFields()
        {
            this.txtMngProdId.Text = GenerateNewProductId(); // Auto-generate new Product ID
            this.txtMngProdName.Clear();
            this.cmboxProdCatagory.SelectedIndex = -1;
            this.txtMngProdQuantity.Clear();
            this.txtMngProdPrice.Clear();
        }

     
        private string GenerateNewProductId()
        {
            try
            {
                string sql = "SELECT MAX(CAST(SUBSTRING(proid, 3, LEN(proid) - 2) AS INT)) + 1 AS NewId FROM ProductInfo;";
                DataTable dt = this.Da.ExecuteQueryTable(sql);

                if (dt.Rows.Count > 0 && !string.IsNullOrEmpty(dt.Rows[0]["NewId"].ToString()))
                {
                    int newId = Convert.ToInt32(dt.Rows[0]["NewId"]);
                    return $"p-{newId:D3}"; // Format as "p-001", "p-002", etc.
                }
                else
                {
                    return "p-001"; // Default for the first product
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating new Product ID: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return string.Empty;
            }
        }



        private void btnMngProdSave_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = $"SELECT * FROM ProductInfo WHERE proid = '{this.txtMngProdId.Text}';";
                DataTable dt = this.Da.ExecuteQueryTable(sql);

                if (dt.Rows.Count == 1) // Update existing product
                {
                    string updateQuery = $@"
                        UPDATE ProductInfo
                        SET proname = '{this.txtMngProdName.Text}',
                            procatagory = '{this.cmboxProdCatagory.Text}',
                            proquantity = '{this.txtMngProdQuantity.Text}',
                            proprice = '{this.txtMngProdPrice.Text}'
                        WHERE proid = '{this.txtMngProdId.Text}';";

                    int rowsAffected = this.Da.ExecuteDMLQuery(updateQuery);
                    MessageBox.Show(rowsAffected > 0 ? "Product updated successfully!" : "No changes made.");
                }
                else // Insert new product
                {
                    string insertQuery = $@"
                        INSERT INTO ProductInfo (proid, proname, procatagory, proquantity, proprice)
                        VALUES ('{this.txtMngProdId.Text}', '{this.txtMngProdName.Text}', '{this.cmboxProdCatagory.Text}', 
                                '{this.txtMngProdQuantity.Text}', '{this.txtMngProdPrice.Text}');";

                    int rowsAffected = this.Da.ExecuteDMLQuery(insertQuery);
                    MessageBox.Show(rowsAffected > 0 ? "Product added successfully!" : "Failed to add product.");
                }

                PopulateProductGrid(); 
                ClearFields(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while saving product data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnMngProdRemove_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(this.txtMngProdId.Text))
            {
                try
                {
                    string deleteQuery = $"DELETE FROM ProductInfo WHERE proid = '{this.txtMngProdId.Text}';";
                    int rowsAffected = this.Da.ExecuteDMLQuery(deleteQuery);
                    MessageBox.Show(rowsAffected > 0 ? "Product removed successfully!" : "Failed to remove product.");

                    PopulateProductGrid(); // Refresh the DataGridView
                    ClearFields(); // Clear input fields
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while removing product data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a product to remove.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnMngProdShowDetails_Click(object sender, EventArgs e)
        {
            if (this.dgvManageProducts.CurrentRow != null)
            {
                var selectedRow = this.dgvManageProducts.CurrentRow;

                this.txtMngProdId.Text = selectedRow.Cells["proid"].Value?.ToString() ?? string.Empty;
                this.txtMngProdName.Text = selectedRow.Cells["proname"].Value?.ToString() ?? string.Empty;
                this.cmboxProdCatagory.Text = selectedRow.Cells["procatagory"].Value?.ToString() ?? string.Empty;
                this.txtMngProdQuantity.Text = selectedRow.Cells["proquantity"].Value?.ToString() ?? string.Empty;
                this.txtMngProdPrice.Text = selectedRow.Cells["proprice"].Value?.ToString() ?? string.Empty;
            }
            else
            {
                MessageBox.Show("Please select a row to show details.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMngProdSearch_Click(object sender, EventArgs e)
        {
            string searchQuery = $"SELECT * FROM ProductInfo WHERE proname LIKE '%{this.txtMngProdSearch.Text}%' ORDER BY proid ASC;";
            PopulateProductGrid(searchQuery);
        }

        private void btnMngProdClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
    }

    

}
