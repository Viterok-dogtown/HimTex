using System;
using System.Data;
using System.Windows.Forms;
using HimTexApp.Data;
using System.Data.SqlClient;

namespace HimTexApp
{
    public partial class OrdersForm : Form
    {
        DbHelper db = new DbHelper();

        public OrdersForm(string role)
        {
            InitializeComponent();

            if (role != "Администратор")
            {
                btnDeleteOrder.Visible = false;
                btnEditDate.Visible = false;
                dtpNewDate.Visible = false;
                btnDeleteItem.Visible = false;
            }

            LoadOrders();

            dgvOrders.SelectionChanged += (s, e) => LoadOrderItems();
        }

        private void LoadOrders()
        {
            string query = @"
                SELECT o.OrderId AS [Номер], 
                       o.OrderDate AS [Дата],
                       u.LastName + ' ' + u.FirstName AS [Клиент],
                       SUM(oi.Quantity * oi.Price) AS [Сумма]
                FROM Orders o
                JOIN Users u ON o.UserId = u.UserId
                JOIN OrderItems oi ON o.OrderId = oi.OrderId
                GROUP BY o.OrderId, o.OrderDate, u.LastName, u.FirstName
                ORDER BY o.OrderDate DESC";

            dgvOrders.DataSource = db.GetData(query);
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrders.ReadOnly = true;
            dgvOrders.AllowUserToAddRows = false;
        }

        private void LoadOrderItems()
        {
            if (dgvOrders.SelectedRows.Count == 0) return;

            int orderId = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["Номер"].Value);

            string query = $@"
                SELECT oi.OrderItemId AS [ID позиции], -- <--- ДОБАВЛЕНА ЭТА СТРОКА
                       p.ProductName AS [Товар],
                       w.WidthValue AS [Ширина],
                       oi.Quantity AS [Кол-во (м)],
                       oi.Price AS [Цена],
                       (oi.Quantity * oi.Price) AS [Сумма]
                FROM OrderItems oi
                JOIN ProductPositions pp ON oi.PositionId = pp.PositionId
                JOIN Products p ON pp.ProductId = p.ProductId
                JOIN Widths w ON pp.WidthId = w.WidthId
                WHERE oi.OrderId = {orderId}";

            dgvItems.DataSource = db.GetData(query);
            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.ReadOnly = true;
            dgvItems.AllowUserToAddRows = false;
        }

        private void btnEditDate_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0) return;
            int orderId = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["Номер"].Value);

            string query = "UPDATE Orders SET OrderDate = @date WHERE OrderId = @id";
            SqlParameter[] parameters = {
                new SqlParameter("@date", dtpNewDate.Value),
                new SqlParameter("@id", orderId)
            };

            db.ExecuteQuery(query, parameters);
            LoadOrders();
            MessageBox.Show("Дата изменена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDeleteOrder_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0) return;
            int orderId = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["Номер"].Value);

            if (MessageBox.Show($"Удалить заказ №{orderId}?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                db.ExecuteQuery("DELETE FROM OrderItems WHERE OrderId = @id", new[] { new SqlParameter("@id", orderId) });
                db.ExecuteQuery("DELETE FROM Orders WHERE OrderId = @id", new[] { new SqlParameter("@id", orderId) });

                LoadOrders();
                dgvItems.DataSource = null;
            }
        }

        private void btnDeleteItem_Click(object sender, EventArgs e)
        {
            if (dgvItems.SelectedRows.Count == 0) return;
            int itemId = Convert.ToInt32(dgvItems.SelectedRows[0].Cells["ID позиции"].Value);

            if (MessageBox.Show("Удалить эту позицию из заказа?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                db.ExecuteQuery("DELETE FROM OrderItems WHERE OrderItemId = @id", new[] { new SqlParameter("@id", itemId) });
                LoadOrders();
                LoadOrderItems(); 
            }
        }
    }
}