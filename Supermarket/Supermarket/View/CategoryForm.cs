using Supermarker.Business;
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

namespace Supermarket.View
{
    public partial class CategoryForm : Form
    {

        private readonly CategoriesDAO categoryDAO;
        private bool EditMode;
        private bool IsNew;
        internal CategoryForm(ref CategoriesDAO categoryDAO)
        {
            InitializeComponent();
            this.categoryDAO = categoryDAO;
            LoadCategoryList();
            EditMode = false;
            IsNew = false;
        }

        private void LoadCategoryList()
        {
            DgCategory.Rows.Clear();
            foreach (KeyValuePair<int, Categories> categoryKV in CategoriesDAO.GetCategoryList())
            {
                DgCategory.Rows.Add(categoryKV.Value.Id, categoryKV.Value.Name, categoryKV.Value.Description);
            }
        }

        private void DgCategory_Click(object sender, EventArgs e)
        {
            txtId.Text = DgCategory.CurrentRow.Cells[0].Value.ToString();
            txtName.Text = DgCategory.CurrentRow.Cells[1].Value.ToString();
            txtObservation.Text = DgCategory.CurrentRow.Cells[2].Value.ToString();
        }

        private void btnNew_Click_1(object sender, EventArgs e)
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
            txtObservation.Text = "";
            ActivateControls(EditMode);
        }
        private void btnEdit_Click_1(object sender, EventArgs e)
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

        private void btnDelete_Click_1(object sender, EventArgs e)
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
                categoryDAO.RemoveCategory(id);
                LoadCategoryList();
                txtId.Text = "";
                txtName.Text = "";
                txtObservation.Text = "";
            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool SaveCategory()
        {
            if (!IsFilled())
            {
                return false;
            }
            if (IsNew == true)
            {
                Categories category = new(null, UpperCamelCase(txtName.Text), UpperCamelCase(txtObservation.Text));
                if (categoryDAO.AddCategory(category) == false)
                {
                    MessageBox.Show("Error to save", "Alert",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return false;
                }
                MessageBox.Show("Category save susessfuly", "Alert",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                LoadCategoryList();
            }
            else
            {
                int id = Int32.Parse(txtId.Text);
                Categories category = categoryDAO.GetCategory(id);
                if (category != null)
                {
                    if (!IsFilled())
                    {
                        return false;
                    }
                    category.Name = txtName.Text;
                    category.Description = txtObservation.Text;
                    categoryDAO.UpdateCategory(id, category);
                    LoadCategoryList();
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
                MessageBox.Show("The Category name is required", "Alert",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                txtName.Focus();
                return false;
            }
            else if ((txtObservation.Text).Trim().Length == 0)
            {
                MessageBox.Show("The Category Observation is required", "Alert",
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
            txtObservation.Enabled = state;
            DgCategory.Enabled = !state;
            btnDelete.Enabled = !state;
            btnClose.Enabled = !state;
            txtName.Focus();
        }

        public static string UpperCamelCase(string palabra)
        {
            palabra = palabra.Substring(0, 1).ToUpper() + palabra.Substring(1).ToLower();
            return palabra;
        }
    }
}
