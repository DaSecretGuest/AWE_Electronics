namespace AWE.DesktopApp
{
    partial class OrdersForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvOrders = new DataGridView();
            btnNewOrder = new Button();
            btnCancelOrder = new Button();
            btnRefresh = new Button();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            SuspendLayout();
            // 
            // dgvOrders
            // 
            dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrders.Location = new Point(86, 40);
            dgvOrders.Name = "dgvOrders";
            dgvOrders.RowHeadersWidth = 51;
            dgvOrders.Size = new Size(300, 188);
            dgvOrders.TabIndex = 0;
            dgvOrders.CellClick += dgvOrders_CellClick;
            // 
            // btnNewOrder
            // 
            btnNewOrder.Location = new Point(86, 267);
            btnNewOrder.Name = "btnNewOrder";
            btnNewOrder.Size = new Size(94, 29);
            btnNewOrder.TabIndex = 1;
            btnNewOrder.Text = "NewOrder";
            btnNewOrder.UseVisualStyleBackColor = true;
            btnNewOrder.Click += btnNewOrder_Click;
            // 
            // btnCancelOrder
            // 
            btnCancelOrder.Location = new Point(219, 267);
            btnCancelOrder.Name = "btnCancelOrder";
            btnCancelOrder.Size = new Size(105, 29);
            btnCancelOrder.TabIndex = 2;
            btnCancelOrder.Text = "CancelOrder";
            btnCancelOrder.UseVisualStyleBackColor = true;
            btnCancelOrder.Click += btnCancelOrder_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(358, 267);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(94, 29);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // panel1
            // 
            panel1.Location = new Point(457, 80);
            panel1.Name = "panel1";
            panel1.Size = new Size(250, 137);
            panel1.TabIndex = 4;
            // 
            // OrdersForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Controls.Add(btnRefresh);
            Controls.Add(btnCancelOrder);
            Controls.Add(btnNewOrder);
            Controls.Add(dgvOrders);
            Name = "OrdersForm";
            Text = "OrdersForm";
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvOrders;
        private Button btnNewOrder;
        private Button btnCancelOrder;
        private Button btnRefresh;
        private Panel panel1;
    }
}