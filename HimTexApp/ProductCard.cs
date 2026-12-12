using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace HimTexApp
{
    public partial class ProductCard : UserControl
    {
        public int ProductId { get; set; }
        public event EventHandler OrderClicked;

        public ProductCard()
        {
            InitializeComponent();
            btnOrder.Click += (s, e) => OrderClicked?.Invoke(this, EventArgs.Empty);
        }
        public void SetData(int productId, string name, string category, string material, string color, string density, decimal price, string imageName, int totalQty)
        {
            ProductId = productId;

            lblName.Text = name;
            lblDetails.Text = $"Категория: {category}\nМатериал: {material}\nЦвет: {color}, {density}";
            lblQuantity.Text = "Количество: " + (totalQty > 5 ? "много" : "мало");
            lblPrice.Text = price.ToString("N2") + " ₽";
            if (totalQty <= 3)
            {
                this.BackColor = Color.FromArgb(255, 128, 128); 
            }
            try
            {
                if (!string.IsNullOrEmpty(imageName))
                {
                    string imagePath = Path.Combine(Application.StartupPath, "Images", imageName);
                    if (File.Exists(imagePath))
                    {
                        pictureBox1.Image = Image.FromFile(imagePath);
                    }
                    else
                    {
                        pictureBox1.Image = SystemIcons.Application.ToBitmap();
                    }
                }
                else
                {
                    pictureBox1.Image = SystemIcons.Application.ToBitmap();
                }
            }
            catch
            {
                pictureBox1.Image = SystemIcons.Application.ToBitmap();
            }
        }
    }
}