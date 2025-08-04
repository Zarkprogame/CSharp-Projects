using Supermarket.Business;
using Supermarket.Model;
using Supermarket.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Supermarket.View
{
    public partial class ProductsForm : Form
    {
        private readonly ProductsDAO productsDAO;
        private bool EditMode;
        private bool IsNew;
        internal ProductsForm(ref ProductsDAO productsDAO)
        {
            InitializeComponent();
            this.productsDAO = productsDAO;
            LoadProductList();
            FeedComboBox();
            EditMode = false;
            IsNew = false;
        }

        private void LoadProductList()
        {
            DgProduct.Rows.Clear();
            foreach (KeyValuePair<int, Products> productKV in this.productsDAO.GetProductList())
            {
                DgProduct.Rows.Add(productKV.Value.Id, productKV.Value.Name, productKV.Value.Price,
                    productKV.Value.Stock, productKV.Value.CategoryId);
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            if (EditMode == false)
            {
                EditMode = true;
                IsNew = true;
            }
            else
            {
                if (SaveCategory() == false)
                {
                    return;
                };
                IsNew = false;
                EditMode = false;
            }
            txtId.Text = "";
            txtName.Text = "";
            txtPrice.Text = "";
            txtStock.Text = "";
            this.cbCategory.SelectedIndex = -1;
            ActivateControls(EditMode);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (EditMode == true)
            {
                EditMode = false;
            }
            else
            {
                if (txtName.Text.Trim().Length == 0)
                {
                    MessageBox.Show("Select one register of the list", "Alert",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Exclamation);
                    return;
                };
                EditMode = true;
                IsNew = false;
            }
            ActivateControls(EditMode);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtName.Text.Trim().Length == 0)
            {
                MessageBox.Show("Select one register of the list", "Alert",
                MessageBoxButtons.OK,
                MessageBoxIcon.Exclamation);
                return;
            }
            else
            {
                int id = Int32.Parse(txtId.Text);
                productsDAO.RemoveProduct(id);
                LoadProductList();
                txtId.Text = "";
                txtName.Text = "";
                txtPrice.Text = "";
                txtStock.Text = "";
                this.cbCategory.SelectedIndex = -1;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void DgProduct_Click(object sender, EventArgs e)
        {
            txtId.Text = DgProduct.CurrentRow.Cells[0].Value.ToString();
            txtName.Text = DgProduct.CurrentRow.Cells[1].Value.ToString();
            txtPrice.Text = DgProduct.CurrentRow.Cells[2].Value.ToString();
            txtStock.Text = DgProduct.CurrentRow.Cells[3].Value.ToString();
            cbCategory.Text = DgProduct.CurrentRow.Cells[4].Value.ToString();
        }
        private bool SaveCategory()
        {
            if (!IsFilled())
            {
                return false;
            }
            if (IsNew == true)
            {
                string categorystr = cbCategory.Text;
                int category = (int)Char.GetNumericValue(categorystr[0]);
                Products product = new(null, CategoryForm.UpperCamelCase(txtName.Text), int.Parse(txtPrice.Text), int.Parse(txtStock.Text), category);
                if (productsDAO.AddProduct(product) == false)
                {
                    MessageBox.Show("Error to save", "Alert",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return false;
                }
                MessageBox.Show("Category save susessfuly", "Alert",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                LoadProductList();
            }
            else
            {
                int id = Int32.Parse(txtId.Text);
                Products product = productsDAO.GetProduct(id);
                if (product != null)
                {
                    if (!IsFilled())
                    {
                        return false;
                    }
                    product.Name = txtName.Text;
                    product.Price = int.Parse(txtPrice.Text);
                    product.Stock = int.Parse(txtStock.Text);
                    //
                    productsDAO.UpdateProduct(id, product);
                    LoadProductList();
                    return true;
                }
                return false;
            }
            return true;
        }
        private bool IsFilled()
        {
            if ((txtName.Text).Trim().Length == 0)
            {
                MessageBox.Show("The Product name is required", "Alert",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                txtName.Focus();
                return false;
            }
            if ((cbCategory.Text).Trim().Length == 0)
            {
                MessageBox.Show("The Category Id is required", "Alert",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                txtName.Focus();
                return false;
            }
            if ((txtPrice.Text).Trim().Length == 0)
            {
                MessageBox.Show("The Product Price is required", "Alert",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                txtName.Focus();
                return false;
            }
            if ((txtStock.Text).Trim().Length == 0)
            {
                MessageBox.Show("The Product Stock is required", "Alert",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                txtName.Focus();
                return false;
            }
            return true;
        }
        private void ActivateControls(bool state)
        {
            if (EditMode == true)
            {
                btnNew.Text = "Save";
                btnNew.Image = Resources.save;
                btnEdit.Text = "Cancel";
                btnEdit.Image = Resources.cancel;
            }
            else
            {
                btnNew.Text = "New";
                btnNew.Image = Resources._new;
                btnEdit.Text = "Edit";
                btnEdit.Image = Resources.edit;
            }
            txtName.Enabled = state;
            txtPrice.Enabled = state;
            txtStock.Enabled = state;
            cbCategory.Enabled = state;
            DgProduct.Enabled = !state;
            btnDelete.Enabled = !state;
            btnClose.Enabled = !state;
            txtName.Focus();
        }

        public void FeedComboBox()
        {
            foreach (KeyValuePair<int, Categories> categoryKV in CategoriesDAO.GetCategoryList())
            {
                string item = categoryKV.Value.Id + " - " + categoryKV.Value.Name;
                this.cbCategory.Items.Add(item);
            }
        }

    }
}
