using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using HimTexApp.Data;

namespace HimTexApp
{
    public partial class OrderForm : Form
    {
        DbHelper db = new DbHelper();

        private int _productId;
        private int _userId;
        private decimal _price;

        public OrderForm(int productId, int userId, string name, string imageName, decimal price)
        {
            InitializeComponent();
            _productId = productId;
            _userId = userId;
            _price = price;

            lblName.Text = name;
            lblPrice.Text = price.ToString("N2") + " ₽";

            try
            {
                string imagePath = Path.Combine(Application.StartupPath, "Images", imageName);
                if (File.Exists(imagePath)) pictureBox1.Image = Image.FromFile(imagePath);
            }
            catch { }

            LoadWidths();
        }

        private void LoadWidths()
        {
            string query = $@"
                SELECT pp.PositionId, w.WidthValue, pp.Quantity 
                FROM ProductPositions pp 
                JOIN Widths w ON pp.WidthId = w.WidthId 
                WHERE pp.ProductId = {_productId} AND pp.Quantity > 0";

            DataTable dt = db.GetData(query);

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Этого товара нет в наличии!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnConfirm.Enabled = false;
                return;
            }

            cmbWidth.DataSource = dt;
            cmbWidth.DisplayMember = "WidthValue"; 
            cmbWidth.ValueMember = "PositionId";   
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (cmbWidth.SelectedValue == null) return;

            int positionId = Convert.ToInt32(cmbWidth.SelectedValue);
            int quantity = (int)numQuantity.Value;
            DataRowView row = (DataRowView)cmbWidth.SelectedItem;
            int available = Convert.ToInt32(row["Quantity"]);

            if (quantity > available)
            {
                MessageBox.Show($"На складе только {available} пог. м! Уменьшите количество.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (db.CreateOrder(_userId, positionId, quantity, _price, out string error))
            {
                MessageBox.Show("Заказ успешно оформлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Ошибка при оформлении: " + error, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}