using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using AWE.BLL.Services;
using AWE.Domain.Entities;
using AWE.Domain.Enums;

namespace AWE.DesktopApp
{
    public partial class ShipmentForm : Form
    {
        private readonly OrderService _orderService;
        public ShipmentForm(OrderService orderService)
        {
            InitializeComponent();
            _orderService = orderService;

            // Attach button events
            btnShipOrder.Click += btnShipOrder_Click;
            btnRefresh.Click += btnRefresh_Click;
            _ = LoadOrdersAsync();
        }

        private async Task LoadOrdersAsync()
        {
            try
            {
                var orders = await _orderService.GetAllAsync();
                dgvPendingShipments.DataSource = orders
                    .Where(o => o.Status == OrderStatus.Pending)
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
        private async void btnShipOrder_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvPendingShipments.CurrentRow == null) return;

                var selectedOrder = dgvPendingShipments.CurrentRow.DataBoundItem as Order;
                if (selectedOrder == null) return;

                selectedOrder.Status = OrderStatus.Shipped;
                await _orderService.UpdateAsync(selectedOrder);

                await LoadOrdersAsync();
                MessageBox.Show("Order shipped successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error shipping order: {ex.Message}");
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadOrdersAsync();
        }
    }
}
