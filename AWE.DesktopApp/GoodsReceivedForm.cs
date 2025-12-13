using AWE.BLL.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AWE.DesktopApp
{
    public partial class GoodsReceivedForm : Form
    {
        private readonly InventoryService _inventoryService;
        public GoodsReceivedForm(InventoryService inventoryService)
        {
            InitializeComponent();
            _inventoryService = inventoryService;

            // Attach button events
            btnReceive.Click += btnReceive_Click;
            btnRefresh.Click += btnRefresh_Click;

            // Load initial product list
            _ = LoadProductsAsync();
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                var products = await _inventoryService.GetAllAsync();
                dgvReceivedGoods.DataSource = products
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
        private async void btnReceive_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtProductId.Text, out int productId))
                {
                    MessageBox.Show("Invalid Product ID.");
                    return;
                }

                if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity <= 0)
                {
                    MessageBox.Show("Invalid Quantity.");
                    return;
                }

                var product = await _inventoryService.GetByIdAsync(productId);
                if (product == null)
                {
                    MessageBox.Show("Product not found.");
                    return;
                }

                // Update stock
                product.Stock += quantity;
                await _inventoryService.UpdateAsync(product);

                // Refresh DataGridView
                await LoadProductsAsync();

                // Clear inputs
                txtProductId.Clear();
                txtQuantity.Clear();

                MessageBox.Show("Goods received successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error receiving goods: {ex.Message}");
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadProductsAsync();
        }
    }
}
