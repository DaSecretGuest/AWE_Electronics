using AWE.BLL.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using AWE.Domain.Entities;
using AWE.Tests.TestData.FakeRepositories;

namespace AWE.DesktopApp
{
    public partial class MainForm : Form
    {
        private readonly User _currentUser;
        private readonly AuthService _authService;
        public MainForm(User currentUser, AuthService authService)
        {
            InitializeComponent();
            _currentUser = currentUser;
            _authService = authService;

            lblWelcome.Text = $"Welcome, {_currentUser.Username}!";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dashboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void inventoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var inventoryForm = new InventoryForm(new InventoryService(new FakeProductRepository()));
            inventoryForm.Show(); // opens as separate window
        }

        private void orderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void shipmentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }
    }
}
