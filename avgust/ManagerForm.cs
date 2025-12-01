using System;
using System.Data;
using System.Windows.Forms;

namespace AvgustApp
{
    public partial class ManagerForm : Form
    {
        private int managerId;
        private string managerName;

        public ManagerForm(int userId, string fullName)
        {
            managerId = userId;
            managerName = fullName;
            InitializeComponent();
            LoadProducts();
            LoadPendingOrders();
        }

        private void LoadProducts()
        {
            DataTable dt = DatabaseHelper.GetProducts();
            dgvProducts.DataSource = dt;
            FormatProductsGrid();
        }

        private void FormatProductsGrid()
        {
            if (dgvProducts.Columns.Count > 0)
            {
                dgvProducts.Columns["id"].Visible = false;
                dgvProducts.Columns["name"].HeaderText = "Название";
                dgvProducts.Columns["category"].HeaderText = "Категория";
                dgvProducts.Columns["quantity"].HeaderText = "Количество";
                dgvProducts.Columns["price"].HeaderText = "Цена";
                dgvProducts.Columns["unit"].HeaderText = "Ед. изм.";
            }
        }

        private void LoadPendingOrders()
        {
            DataTable dt = DatabaseHelper.GetOrders("pending");
            dgvOrders.DataSource = dt;
            FormatOrdersGrid();
        }

        private void FormatOrdersGrid()
        {
            if (dgvOrders.Columns.Count > 0)
            {
                dgvOrders.Columns["id"].HeaderText = "ID";
                dgvOrders.Columns["customer_name"].HeaderText = "Покупатель";
                dgvOrders.Columns["product_name"].HeaderText = "Товар";
                dgvOrders.Columns["quantity"].HeaderText = "Количество";
                dgvOrders.Columns["order_date"].HeaderText = "Дата заявки";
                dgvOrders.Columns["status"].Visible = false;
                dgvOrders.Columns["customer_id"].Visible = false;
                dgvOrders.Columns["product_id"].Visible = false;
            }
        }

        private void btnUpdateProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите продукт для редактирования!");
                return;
            }

            int productId = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["id"].Value);

            UpdateProductForm updateForm = new UpdateProductForm(productId);
            if (updateForm.ShowDialog() == DialogResult.OK)
            {
                LoadProducts();
            }
        }

        private void btnApproveOrder_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите заявку!");
                return;
            }

            int orderId = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["id"].Value);

            if (DatabaseHelper.UpdateOrderStatus(orderId, "approved"))
            {
                MessageBox.Show("Заявка подтверждена!");
                LoadPendingOrders();
                LoadProducts(); // Обновляем остатки
            }
        }

        private void btnRejectOrder_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите заявку!");
                return;
            }

            int orderId = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["id"].Value);

            if (DatabaseHelper.UpdateOrderStatus(orderId, "rejected"))
            {
                MessageBox.Show("Заявка отклонена!");
                LoadPendingOrders();
            }
        }

        private void btnRefreshOrders_Click(object sender, EventArgs e)
        {
            LoadPendingOrders();
        }

        private void btnAllOrders_Click(object sender, EventArgs e)
        {
            OrdersForm ordersForm = new OrdersForm(managerId, "manager");
            ordersForm.ShowDialog();
        }

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.tabControl = new TabControl();
            this.tabProducts = new TabPage();
            this.dgvProducts = new DataGridView();
            this.btnUpdateProduct = new Button();
            this.tabOrders = new TabPage();
            this.dgvOrders = new DataGridView();
            this.btnApproveOrder = new Button();
            this.btnRejectOrder = new Button();
            this.btnRefreshOrders = new Button();
            this.btnAllOrders = new Button();
            this.tabControl.SuspendLayout();
            this.tabProducts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.tabOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(120, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(240, 24);
            this.lblTitle.Text = "Менеджер";

            // tabControl
            this.tabControl.Controls.Add(this.tabProducts);
            this.tabControl.Controls.Add(this.tabOrders);
            this.tabControl.Location = new System.Drawing.Point(12, 40);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(560, 350);

            // tabProducts
            this.tabProducts.Controls.Add(this.dgvProducts);
            this.tabProducts.Controls.Add(this.btnUpdateProduct);
            this.tabProducts.Text = "Товары на складе";

            // dgvProducts
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AllowUserToDeleteRows = false;
            this.dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProducts.Location = new System.Drawing.Point(3, 3);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.Size = new System.Drawing.Size(546, 290);

            // btnUpdateProduct
            this.btnUpdateProduct.Location = new System.Drawing.Point(3, 299);
            this.btnUpdateProduct.Name = "btnUpdateProduct";
            this.btnUpdateProduct.Size = new System.Drawing.Size(150, 25);
            this.btnUpdateProduct.Text = "Редактировать товар";
            this.btnUpdateProduct.Click += new EventHandler(btnUpdateProduct_Click);

            // tabOrders
            this.tabOrders.Controls.Add(this.dgvOrders);
            this.tabOrders.Controls.Add(this.btnApproveOrder);
            this.tabOrders.Controls.Add(this.btnRejectOrder);
            this.tabOrders.Controls.Add(this.btnRefreshOrders);
            this.tabOrders.Controls.Add(this.btnAllOrders);
            this.tabOrders.Text = "Заявки";

            // dgvOrders
            this.dgvOrders.AllowUserToAddRows = false;
            this.dgvOrders.AllowUserToDeleteRows = false;
            this.dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOrders.Location = new System.Drawing.Point(3, 3);
            this.dgvOrders.Name = "dgvOrders";
            this.dgvOrders.ReadOnly = true;
            this.dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrders.Size = new System.Drawing.Size(546, 290);

            // btnApproveOrder
            this.btnApproveOrder.Location = new System.Drawing.Point(3, 299);
            this.btnApproveOrder.Name = "btnApproveOrder";
            this.btnApproveOrder.Size = new System.Drawing.Size(100, 25);
            this.btnApproveOrder.Text = "Подтвердить";
            this.btnApproveOrder.Click += new EventHandler(btnApproveOrder_Click);

            // btnRejectOrder
            this.btnRejectOrder.Location = new System.Drawing.Point(109, 299);
            this.btnRejectOrder.Name = "btnRejectOrder";
            this.btnRejectOrder.Size = new System.Drawing.Size(100, 25);
            this.btnRejectOrder.Text = "Отклонить";
            this.btnRejectOrder.Click += new EventHandler(btnRejectOrder_Click);

            // btnRefreshOrders
            this.btnRefreshOrders.Location = new System.Drawing.Point(215, 299);
            this.btnRefreshOrders.Name = "btnRefreshOrders";
            this.btnRefreshOrders.Size = new System.Drawing.Size(100, 25);
            this.btnRefreshOrders.Text = "Обновить";
            this.btnRefreshOrders.Click += new EventHandler(btnRefreshOrders_Click);

            // btnAllOrders
            this.btnAllOrders.Location = new System.Drawing.Point(321, 299);
            this.btnAllOrders.Name = "btnAllOrders";
            this.btnAllOrders.Size = new System.Drawing.Size(120, 25);
            this.btnAllOrders.Text = "Все заявки";
            //this.btnAllOrders.Click += new EventHandler(btnAllOrders_Click);

            // ManagerForm
            this.ClientSize = new System.Drawing.Size(584, 400);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.tabControl);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Text = "Avgust - Панель менеджера";
            this.tabControl.ResumeLayout(false);
            this.tabProducts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.tabOrders.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblTitle;
        private TabControl tabControl;
        private TabPage tabProducts;
        private DataGridView dgvProducts;
        private Button btnUpdateProduct;
        private TabPage tabOrders;
        private DataGridView dgvOrders;
        private Button btnApproveOrder;
        private Button btnRejectOrder;
        private Button btnRefreshOrders;
        private Button btnAllOrders;
    }
}