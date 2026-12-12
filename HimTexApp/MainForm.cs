using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using HimTexApp.Data;

namespace HimTexApp
{
    public partial class MainForm : Form
    {
        DbHelper db = new DbHelper();
        private int _currentUserId;
        private string _userRole;
        private string _fio;
        public MainForm(int userId, string role, string fio)
        {
            InitializeComponent();
            _currentUserId = userId;
            _userRole = role;
            _fio = fio;

            cmbSort.Items.AddRange(new string[] { "Без сортировки", "Цена (по возрастанию)", "Цена (по убыванию)" });
            cmbSort.SelectedIndex = 0;
            lblUserInfo.Text = _fio;
            LoadCategories();
            LoadProducts();

            txtSearch.TextChanged += (s, e) => LoadProducts();
            cmbCategory.SelectedIndexChanged += (s, e) => LoadProducts();
            cmbSort.SelectedIndexChanged += (s, e) => LoadProducts();
        }

        private void LoadCategories()
        {
            cmbCategory.Items.Add("Все категории");

            string query = "SELECT CategoryName FROM Categories";
            DataTable dt = db.GetData(query);
            foreach (DataRow row in dt.Rows)
            {
                cmbCategory.Items.Add(row["CategoryName"].ToString());
            }
            cmbCategory.SelectedIndex = 0;
        }

        private void LoadProducts()
        {
            flowLayoutPanel1.Controls.Clear();

            string searchText = txtSearch.Text.Trim();
            string category = cmbCategory.SelectedItem?.ToString();
            string sort = cmbSort.SelectedItem?.ToString();

            string query = @"
                SELECT p.ProductId, p.ProductName, c.CategoryName, p.Material, p.Color, p.Density, p.Price, p.ImagePath,
                ISNULL((SELECT SUM(Quantity) FROM ProductPositions WHERE ProductId = p.ProductId), 0) AS TotalQty,
                (SELECT COUNT(*) FROM OrderItems oi 
                 JOIN Orders o ON oi.OrderId = o.OrderId 
                 JOIN ProductPositions pp ON oi.PositionId = pp.PositionId 
                 WHERE pp.ProductId = p.ProductId 
                 AND o.OrderDate >= DATEADD(month, -1, GETDATE())) AS OrdersLastMonth
                FROM Products p
                JOIN Categories c ON p.CategoryId = c.CategoryId
                WHERE 1=1"; 

            if (!string.IsNullOrEmpty(searchText))
            {
                query += $" AND p.ProductName LIKE '%{searchText}%'";
            }

            if (category != "Все категории" && category != null)
            {
                query += $" AND c.CategoryName = '{category}'";
            }

            if (sort == "Цена (по возрастанию)")
            {
                query += " ORDER BY p.Price ASC";
            }
            else if (sort == "Цена (по убыванию)")
            {
                query += " ORDER BY p.Price DESC";
            }

            DataTable dt = db.GetData(query);

            foreach (DataRow row in dt.Rows)
            {
                int id = Convert.ToInt32(row["ProductId"]);
                string name = row["ProductName"].ToString();
                string cat = row["CategoryName"].ToString();
                string mat = row["Material"].ToString();
                string color = row["Color"].ToString();
                string dens = row["Density"].ToString();
                decimal price = Convert.ToDecimal(row["Price"]);
                string img = row["ImagePath"].ToString();
                int totalQty = Convert.ToInt32(row["TotalQty"]);
                int ordersLastMonth = Convert.ToInt32(row["OrdersLastMonth"]);

                if (ordersLastMonth == 0)
                {
                    price = price * 0.75m;
                }

                ProductCard card = new ProductCard();
                card.SetData(id, name, cat, mat, color, dens, price, img, totalQty);

                card.OrderClicked += (s, e) =>
                {
                    OrderForm orderForm = new OrderForm(id, _currentUserId, name, img, price);
                    if (orderForm.ShowDialog() == DialogResult.OK)
                    {
                        LoadProducts(); 
                    }
                };
                if (_userRole == "Клиент")
                {
                    btnOrders.Visible = false;
                }

                flowLayoutPanel1.Controls.Add(card);
            }
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            OrdersForm ordersForm = new OrdersForm(_userRole);
            ordersForm.ShowDialog();
        }
    }
}