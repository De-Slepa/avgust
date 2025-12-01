using System;
using System.Data;
using System.Windows.Forms;

namespace AvgustApp
{
    public partial class OrdersForm : Form
    {
        private int userId;
        private string userRole;

        public OrdersForm(int id, string role)
        {
            userId = id;
            userRole = role;
            InitializeComponent();
            LoadOrders();
        }

        private void LoadOrders()
        {
            DataTable dt;

            if (userRole == "customer")
            {
                dt = DatabaseHelper.GetOrders();
                // Фильтруем только заявки текущего покупателя
                DataView dv = dt.DefaultView;
                dv.RowFilter = $"customer_id = {userId}";
                dt = dv.ToTable();
            }
            else
            {
                dt = DatabaseHelper.GetOrders();
            }

            dgvOrders.DataSource = dt;
            FormatDataGridView();
        }

        private void FormatDataGridView()
        {
            if (dgvOrders.Columns.Count > 0)
            {
                dgvOrders.Columns["id"].HeaderText = "ID";
                dgvOrders.Columns["customer_name"].HeaderText = "Покупатель";
                dgvOrders.Columns["product_name"].HeaderText = "Товар";
                dgvOrders.Columns["quantity"].HeaderText = "Количество";
                dgvOrders.Columns["order_date"].HeaderText = "Дата заявки";
                dgvOrders.Columns["status"].HeaderText = "Статус";

                dgvOrders.Columns["customer_id"].Visible = false;
                dgvOrders.Columns["product_id"].Visible = false;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.dgvOrders = new DataGridView();
            this.btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(100, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(180, 20);
           // this.lblTitle.Text = userRole == "customer" ? "Мои заявки" : "Все заявки";

            // dgvOrders
            this.dgvOrders.AllowUserToAddRows = false;
            this.dgvOrders.AllowUserToDeleteRows = false;
            this.dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOrders.Location = new System.Drawing.Point(12, 40);
            this.dgvOrders.Name = "dgvOrders";
            this.dgvOrders.ReadOnly = true;
            this.dgvOrders.Size = new System.Drawing.Size(560, 300);

            // btnClose
            this.btnClose.Location = new System.Drawing.Point(220, 350);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 30);
            this.btnClose.Text = "Закрыть";
            this.btnClose.Click += new EventHandler(btnClose_Click);

            // OrdersForm
            this.ClientSize = new System.Drawing.Size(584, 400);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.dgvOrders);
            this.Controls.Add(this.btnClose);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Text = "Просмотр заявок";
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblTitle;
        private DataGridView dgvOrders;
        private Button btnClose;
    }
}