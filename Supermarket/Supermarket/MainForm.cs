using Microsoft.VisualBasic.ApplicationServices;
using Supermarker.Business;
using Supermarket.Business;
using Supermarket.Model;
using Supermarket.View;

namespace Supermarket
{
    public partial class Mainform : Form
    {
        internal PayModeDAO payModeDAO;
        internal CategoriesDAO categoryDAO;
        internal ProductsDAO productsDAO;
        internal ProvidersDAO providerDAO;
        public Mainform()
        {
            payModeDAO = new PayModeDAO();
            categoryDAO = new CategoriesDAO();
            productsDAO = new ProductsDAO();
            providerDAO = new ProvidersDAO();
            InitializeComponent();
            payModeDAO.AddPayMode(new Model.PayMode(null, "Cash"));
        }

        private void ExitMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AboutMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Supermarkert V 0.1", "About us");
        }

        private void PayModeMenuItem_Click(object sender, EventArgs e)
        {
            PayModeForm formPayMode = new PayModeForm(ref payModeDAO);
            formPayMode.MdiParent = this;
            formPayMode.Show();
        }

        private void ProductsMenuItem_Click(object sender, EventArgs e)
        {
            ProductsForm formProduct = new ProductsForm(ref productsDAO);
            formProduct.MdiParent = this;
            formProduct.Show();
        }

        private void CategoriesMenuItem_Click(object sender, EventArgs e)
        {
            CategoryForm formCategories = new CategoryForm(ref categoryDAO);
            formCategories.MdiParent = this;
            formCategories.Show();
        }

        private void ProvidersMenuItem_Click(object sender, EventArgs e)
        {
            ProvidersForm formProvider = new ProvidersForm(ref providerDAO);
            formProvider.MdiParent = this;
            formProvider.Show();
        }
    }
}