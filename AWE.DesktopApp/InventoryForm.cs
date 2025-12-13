using AWE.BLL.Interfaces;
using AWE.BLL.Services;
using AWE.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AWE.DesktopApp
{
    public partial class InventoryForm : Form
    {
        private readonly InventoryService _inventoryService;
        public InventoryForm(InventoryService inventoryService)
        {
            InitializeComponent();
            _inventoryService = inventoryService;

            // Attach button events
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnRefresh.Click += btnRefresh_Click;

            LoadProducts();
        }

        private async void LoadProducts()
        {
            try
            {
                var products = await _inventoryService.GetAllAsync();
                dgvProducts.DataSource = products
                    .Select(p => new
                    {
                        p.ProductId,
                        p.Name,
                        p.Stock,
                        p.Price
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading products: {ex.Message}");
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var product = new Product
                {
                    Name = txtName.Text,
                    Stock = int.Parse(txtStock.Text),
                    Price = decimal.Parse(txtPrice.Text)
                };

                await _inventoryService.AddAsync(product);
                LoadProducts();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding product: {ex.Message}");
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvProducts.CurrentRow == null) return;

                int id = (int)dgvProducts.CurrentRow.Cells["ProductId"].Value;
                var product = await _inventoryService.GetByIdAsync(id);
                if (product == null) return;

                product.Name = txtName.Text;
                product.Stock = int.Parse(txtStock.Text);
                product.Price = decimal.Parse(txtPrice.Text);

                await _inventoryService.UpdateAsync(product);
                LoadProducts();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating product: {ex.Message}");
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvProducts.CurrentRow == null) return;

                int id = (int)dgvProducts.CurrentRow.Cells["ProductId"].Value;
                await _inventoryService.DeleteAsync(id);
                LoadProducts();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting product: {ex.Message}");
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void ClearInputs()
        {
            txtName.Clear();
            txtStock.Clear();
            txtPrice.Clear();
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // ignore header row
            {
                var row = dgvProducts.Rows[e.RowIndex];
                txtName.Text = row.Cells["Name"].Value?.ToString();
                txtStock.Text = row.Cells["Stock"].Value?.ToString();
                txtPrice.Text = row.Cells["Price"].Value?.ToString();
            }
        }
    }
}
