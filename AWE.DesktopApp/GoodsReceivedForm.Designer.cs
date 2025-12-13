namespace AWE.DesktopApp
{
    partial class GoodsReceivedForm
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
            dgvReceivedGoods = new DataGridView();
            btnReceive = new Button();
            btnRefresh = new Button();
            txtProductId = new TextBox();
            txtQuantity = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvReceivedGoods).BeginInit();
            SuspendLayout();
            // 
            // dgvReceivedGoods
            // 
            dgvReceivedGoods.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReceivedGoods.Location = new Point(55, 50);
            dgvReceivedGoods.Name = "dgvReceivedGoods";
            dgvReceivedGoods.RowHeadersWidth = 51;
            dgvReceivedGoods.Size = new Size(300, 188);
            dgvReceivedGoods.TabIndex = 0;
            // 
            // btnReceive
            // 
            btnReceive.Location = new Point(55, 275);
            btnReceive.Name = "btnReceive";
            btnReceive.Size = new Size(94, 29);
            btnReceive.TabIndex = 1;
            btnReceive.Text = "Receive";
            btnReceive.UseVisualStyleBackColor = true;
            btnReceive.Click += btnReceive_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(190, 275);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(94, 29);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // txtProductId
            // 
            txtProductId.Location = new Point(426, 50);
            txtProductId.Name = "txtProductId";
            txtProductId.Size = new Size(125, 27);
            txtProductId.TabIndex = 3;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(426, 100);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(125, 27);
            txtQuantity.TabIndex = 4;
            // 
            // GoodsReceivedForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtQuantity);
            Controls.Add(txtProductId);
            Controls.Add(btnRefresh);
            Controls.Add(btnReceive);
            Controls.Add(dgvReceivedGoods);
            Name = "GoodsReceivedForm";
            Text = "GoodsReceivedForm";
            ((System.ComponentModel.ISupportInitialize)dgvReceivedGoods).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvReceivedGoods;
        private Button btnReceive;
        private Button btnRefresh;
        private TextBox txtProductId;
        private TextBox txtQuantity;
    }
}