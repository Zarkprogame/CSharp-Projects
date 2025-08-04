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
    public partial class ProvidersForm : Form
    {
        private readonly ProvidersDAO providerDAO;
        private bool EditMode;
        private bool IsNew;
        internal ProvidersForm(ref ProvidersDAO providersDAO)
        {
            InitializeComponent();
            this.providerDAO = providersDAO;
            LoadProviderList();
            EditMode = false;
            IsNew = false;
        }
        private void LoadProviderList()
        {
            DgProvider.Rows.Clear();
            foreach (KeyValuePair<int, Providers> providerKV in this.providerDAO.GetProviderList())
            {
                DgProvider.Rows.Add(providerKV.Value.Nit, providerKV.Value.Name, providerKV.Value.Address,
                    providerKV.Value.Number);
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
                if (SaveProvider() == false)
                {
                    return;
                };
                IsNew = false;
                EditMode = false;
            }
            txtNit.Text = "";
            txtName.Text = "";
            txtAddress.Text = "";
            txtNumber.Text = "";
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
                int id = Int32.Parse(txtNit.Text);
                providerDAO.RemoveProvider(id);
                LoadProviderList();
                txtNit.Text = "";
                txtName.Text = "";
                txtAddress.Text = "";
                txtNumber.Text = "";
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private bool SaveProvider()
        {
            if (!IsFilled())
            {
                return false;
            }
            if (IsNew == true)
            {
                Providers provider = new(null, CategoryForm.UpperCamelCase(txtName.Text), txtAddress.Text, txtNumber.Text);
                if (providerDAO.AddProvider(provider) == false)
                {
                    MessageBox.Show("Error to save", "Alert",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return false;
                }
                MessageBox.Show("Category save susessfuly", "Alert",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                LoadProviderList();
            }
            else
            {
                int id = Int32.Parse(txtNit.Text);
                Providers provider = providerDAO.GetProvider(id);
                if (provider != null)
                {
                    if (!IsFilled())
                    {
                        return false;
                    }
                    provider.Name = txtName.Text;
                    provider.Address = txtPrice.Text;
                    provider.Number = txtStock.Text;
                    providerDAO.UpdateProduct(id, provider);
                    LoadProviderList();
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
                MessageBox.Show("The Provider name is required", "Alert",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                txtName.Focus();
                return false;
            }
            if ((txtAddress.Text).Trim().Length == 0)
            {
                MessageBox.Show("The Provider Address is required", "Alert",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                txtName.Focus();
                return false;
            }
            if ((txtNumber.Text).Trim().Length == 0)
            {
                MessageBox.Show("The Provider Number is required", "Alert",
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
            txtAddress.Enabled = state;
            txtNumber.Enabled = state;
            DgProvider.Enabled = !state;
            btnDelete.Enabled = !state;
            btnClose.Enabled = !state;
            txtName.Focus();
        }

        private void DgProvider_Click(object sender, EventArgs e)
        {
            txtNit.Text = DgProvider.CurrentRow.Cells[0].Value.ToString();
            txtName.Text = DgProvider.CurrentRow.Cells[1].Value.ToString();
            txtAddress.Text = DgProvider.CurrentRow.Cells[2].Value.ToString();
            txtNumber.Text = DgProvider.CurrentRow.Cells[3].Value.ToString();
        }
    }
}
