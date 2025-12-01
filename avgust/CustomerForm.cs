using System;
using System.Data;
using System.Windows.Forms;

namespace AvgustApp
{
    public partial class CustomerForm : Form
    {
        private int customerId;
        private string customerName;
        private DataTable products;

        public CustomerForm(int userId, string fullName)
        {
            customerId = userId;
            customerName = fullName;
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            products = DatabaseHelper.GetProducts();
            dgvProducts.DataSource = products;
            FormatDataGridView();
        }

        private void FormatDataGridView()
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

        private void btnCreateOrder_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите продукт!");
                return;
            }

            if (!decimal.TryParse(txtQuantity.Text, out decimal quantity) || quantity <= 0)
            {
                MessageBox.Show("Введите корректное количество!");
                return;
            }

            int productId = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["id"].Value);
            decimal availableQuantity = Convert.ToDecimal(dgvProducts.SelectedRows[0].Cells["quantity"].Value);

            if (quantity > availableQuantity)
            {
                MessageBox.Show($"Недостаточно товара на складе! Доступно: {availableQuantity}");
                return;
            }

            if (DatabaseHelper.CreateOrder(customerId, productId, quantity))
            {
                MessageBox.Show("Заявка успешно создана!");
                txtQuantity.Clear();
                LoadProducts(); // Обновляем остатки
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.dgvProducts = new DataGridView();
            this.lblQuantity = new Label();
            this.txtQuantity = new TextBox();
            this.btnCreateOrder = new Button();
            this.btnRefresh = new Button();
            this.btnMyOrders = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(120, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(240, 24);
            this.lblTitle.Text = $"Покупатель: {customerName}";

            // dgvProducts
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AllowUserToDeleteRows = false;
            this.dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProducts.Location = new System.Drawing.Point(12, 50);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.Size = new System.Drawing.Size(560, 300);

            // lblQuantity
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(12, 360);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(69, 13);
            this.lblQuantity.Text = "Количество:";

            // txtQuantity
            this.txtQuantity.Location = new System.Drawing.Point(87, 357);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(100, 20);

            // btnCreateOrder
            this.btnCreateOrder.Location = new System.Drawing.Point(200, 355);
            this.btnCreateOrder.Name = "btnCreateOrder";
            this.btnCreateOrder.Size = new System.Drawing.Size(120, 25);
            this.btnCreateOrder.Text = "Создать заявку";
            this.btnCreateOrder.Click += new EventHandler(btnCreateOrder_Click);

            // btnRefresh
            this.btnRefresh.Location = new System.Drawing.Point(330, 355);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 25);
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.Click += new EventHandler(btnRefresh_Click);

            // btnMyOrders
            this.btnMyOrders.Location = new System.Drawing.Point(440, 355);
            this.btnMyOrders.Name = "btnMyOrders";
            this.btnMyOrders.Size = new System.Drawing.Size(132, 25);
            this.btnMyOrders.Text = "Мои заявки";
            this.btnMyOrders.Click += new EventHandler(btnMyOrders_Click);

            // CustomerForm
            this.ClientSize = new System.Drawing.Size(584, 400);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.dgvProducts);
            this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.txtQuantity);
            this.Controls.Add(this.btnCreateOrder);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnMyOrders);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Text = "Avgust - Панель покупателя";
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblTitle;
        private DataGridView dgvProducts;
        private Label lblQuantity;
        private TextBox txtQuantity;
        private Button btnCreateOrder;
        private Button btnRefresh;
        private Button btnMyOrders;

        private void btnMyOrders_Click(object sender, EventArgs e)
        {
            OrdersForm ordersForm = new OrdersForm(customerId, "customer");
            ordersForm.ShowDialog();
        }
    }
}