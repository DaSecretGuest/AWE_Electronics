namespace AWE.DesktopApp
{
    partial class ShipmentForm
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
            dgvPendingShipments = new DataGridView();
            btnShipOrder = new Button();
            btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPendingShipments).BeginInit();
            SuspendLayout();
            // 
            // dgvPendingShipments
            // 
            dgvPendingShipments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPendingShipments.Location = new Point(98, 78);
            dgvPendingShipments.Name = "dgvPendingShipments";
            dgvPendingShipments.RowHeadersWidth = 51;
            dgvPendingShipments.Size = new Size(300, 188);
            dgvPendingShipments.TabIndex = 0;
            // 
            // btnShipOrder
            // 
            btnShipOrder.Location = new Point(98, 306);
            btnShipOrder.Name = "btnShipOrder";
            btnShipOrder.Size = new Size(94, 29);
            btnShipOrder.TabIndex = 1;
            btnShipOrder.Text = "ShipOrder";
            btnShipOrder.UseVisualStyleBackColor = true;
            btnShipOrder.Click += btnShipOrder_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(266, 306);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(94, 29);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // ShipmentForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnRefresh);
            Controls.Add(btnShipOrder);
            Controls.Add(dgvPendingShipments);
            Name = "ShipmentForm";
            Text = "ShipmentForm";
            ((System.ComponentModel.ISupportInitialize)dgvPendingShipments).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvPendingShipments;
        private Button btnShipOrder;
        private Button btnRefresh;
    }
}