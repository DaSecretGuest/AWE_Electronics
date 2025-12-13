using AWE.BLL.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using AWE.Domain.Entities;

namespace AWE.DesktopApp
{
    public partial class LoginForm : Form
    {
        private readonly AuthService _authService;

        public LoginForm(AuthService authService)
        {
            InitializeComponent();
            _authService = authService;

            
            btnExit.Click += btnExit_Click;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            try
            {
                User? user = await _authService.AuthenticateAsync(username, password);

                if (user != null)
                {
                    this.Hide();
                    using (var mainForm = new MainForm(user, _authService))
                    {
                        mainForm.ShowDialog();
                    }
                    this.Close(); // close login form after main closes
                }
                else
                {
                    MessageBox.Show("Invalid credentials!", "Login Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Login error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
