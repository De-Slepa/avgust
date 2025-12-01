using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace AvgustApp
{
    public partial class UpdateProductForm : Form
    {
        private int productId;

        public UpdateProductForm(int id)
        {
            productId = id;
            InitializeComponent();
            LoadProductData();
        }

        private void LoadProductData()
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM products WHERE id = @id";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", productId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblProductName.Text = reader["name"].ToString();
                                txtQuantity.Text = reader["quantity"].ToString();
                                txtPrice.Text = reader["price"].ToString();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtQuantity.Text, out decimal quantity) || quantity < 0)
            {
                MessageBox.Show("Введите корректное количество!");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Введите корректную цену!");
                return;
            }

            if (DatabaseHelper.UpdateProduct(productId, quantity, price))
            {
                MessageBox.Show("Данные успешно обновлены!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.lblProductName = new Label();
            this.lblQuantity = new Label();
            this.lblPrice = new Label();
            this.txtQuantity = new TextBox();
            this.txtPrice = new TextBox();
            this.btnSave = new Button();
            this.btnCancel = new Button();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(60, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(160, 20);
            this.lblTitle.Text = "Редактирование товара";

            // lblProductName
            this.lblProductName.AutoSize = true;
            this.lblProductName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblProductName.Location = new System.Drawing.Point(20, 50);
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.Size = new System.Drawing.Size(0, 17);

            // lblQuantity
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(20, 90);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(69, 13);
            this.lblQuantity.Text = "Количество:";

            // lblPrice
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(20, 130);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(36, 13);
            this.lblPrice.Text = "Цена:";

            // txtQuantity
            this.txtQuantity.Location = new System.Drawing.Point(100, 87);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(150, 20);

            // txtPrice
            this.txtPrice.Location = new System.Drawing.Point(100, 127);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(150, 20);

            // btnSave
            this.btnSave.Location = new System.Drawing.Point(50, 170);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 30);
            this.btnSave.Text = "Сохранить";
            this.btnSave.Click += new EventHandler(btnSave_Click);

            // btnCancel
            this.btnCancel.Location = new System.Drawing.Point(160, 170);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 30);
            this.btnCancel.Text = "Отмена";
            //this.btnCancel.Click += new EventHandler((s, e) => this.Close());

            // UpdateProductForm
            this.ClientSize = new System.Drawing.Size(280, 220);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblProductName);
            this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.txtQuantity);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Text = "Редактирование товара";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblTitle;
        private Label lblProductName;
        private Label lblQuantity;
        private Label lblPrice;
        private TextBox txtQuantity;
        private TextBox txtPrice;
        private Button btnSave;
        private Button btnCancel;
    }
}