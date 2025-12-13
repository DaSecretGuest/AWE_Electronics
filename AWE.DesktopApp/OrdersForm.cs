using AWE.BLL.Interfaces;
using AWE.BLL.Services;
using AWE.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AWE.DesktopApp
{
    public partial class OrdersForm : Form
    {
        private readonly OrderService _orderService;
        public OrdersForm(OrderService orderService)
        {
            InitializeComponent();
            _orderService = orderService;

            // Attach button events
            btnNewOrder.Click += btnNewOrder_Click;
            btnCancelOrder.Click += btnCancelOrder_Click;
            btnRefresh.Click += btnRefresh_Click;

            // DataGridView selection
            dgvOrders.CellClick += dgvOrders_CellClick;

            // Load orders initially
            _ = LoadOrdersAsync();
        }

        private async Task LoadOrdersAsync()
        {
            try
            {
                var orders = await _orderService.GetAllAsync();
                dgvOrders.DataSource = orders
                    .Select(o => new
                    {
                        o.OrderId,
                        Customer = o.User?.Username,
                        o.Status,
                        o.Total
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading orders: {ex.Message}");
            }
        }

        private async void btnNewOrder_Click(object sender, EventArgs e)
        {
            try
            {
                // Example: show a new Order creation form or panel (optional)
                // For simplicity, create a dummy order here
                var newOrder = new Order
                {
                    UserId = 1, // replace with selected customer
                    Status = Domain.Enums.OrderStatus.Pending
                };

                await _orderService.CreateOrderAsync(newOrder);
                await LoadOrdersAsync();
                MessageBox.Show("Order created successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating order: {ex.Message}");
            }
        }

        private async void btnCancelOrder_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvOrders.CurrentRow == null) return;

                int orderId = (int)dgvOrders.CurrentRow.Cells["OrderId"].Value;
                await _orderService.CancelOrderAsync(orderId);
                await LoadOrdersAsync();
                MessageBox.Show("Order cancelled successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error cancelling order: {ex.Message}");
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadOrdersAsync();
        }

        private void dgvOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // Ignore header row

            var row = dgvOrders.Rows[e.RowIndex];
        }
    }
}
