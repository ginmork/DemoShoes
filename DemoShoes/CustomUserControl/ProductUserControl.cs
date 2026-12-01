using DemoShoes.AppForms;
using DemoShoes.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DemoShoes.CustomUserControl
{
    public partial class ProductUserControl : UserControl
    {
        private Products _products;
        private bool _type = true;
        private List<Product_Stock> sizes;
        private Order_Items _orderItems;
        private bool _isLoading = false;
        private bool _isNew = true;
        private Users _user;
        private bool _isGuest = true;
        private object _originalSize;
        private int _originalQuantity;

        public ProductUserControl(Products products, bool type, bool isGuest)
        {
            InitializeComponent();
            _products = products;
            _type = type;
            _isGuest = isGuest;
        }

        public ProductUserControl(Order_Items order_Items, bool type, bool isNew, Users users)
        {
            InitializeComponent();
            _orderItems = order_Items;
            _originalSize = order_Items.Size;
            _originalQuantity = order_Items.Quantity;
            _products = Program.context.Products.FirstOrDefault(p => p.Id_Product == _orderItems.Id_Product);
            _type = type;
            _isNew = isNew;
            _user = users;
        }

        private void FillFields()
        {
            string dir = Path.GetFullPath(Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, @"..\..\Resources\Images"));
            string path = Path.Combine(dir, _products.Image ?? "");

            if (!string.IsNullOrEmpty(_products.Image) && File.Exists(path))
            {
                using (var img = Image.FromFile(path))
                    ProductPictureBox.Image = new Bitmap(img);
            }
            else
            {
                ProductPictureBox.Image = null;
            }

            Product_Stock quantity = sizeComboBox.SelectedItem as Product_Stock;
            if (quantity != null)
            {
                int availableForSelection = quantity.Quantity;
                if (_orderItems != null &&
                    Convert.ToString(quantity.Size) == Convert.ToString(_originalSize))
                    availableForSelection += _originalQuantity;

                QuantityNumericUpDown.Maximum = Math.Max(1, availableForSelection);
                QuantityLabel.Text = "Количество на складе: " + quantity.Quantity.ToString();
                if (quantity.Quantity <= 3)
                {
                    this.BackColor = ColorTranslator.FromHtml("#FF8080");
                }
                else
                {
                    this.BackColor = SystemColors.Control;
                }

                if (_orderItems != null && !_isLoading)
                {
                    _orderItems.Size = quantity.Size;
                }
            }

            if (_type)
            {
                QuantityNumericUpDown.Visible = false;
                DelPictureBox.Visible = false;

                MainForm mainForm = this.FindForm() as MainForm;
                bool alreadyInOrder = mainForm != null &&
                    mainForm._orderList.Any(o => o.Id_Product == _products.Id_Product && o.Size == quantity?.Size);

                AddToOrderButton.Visible = !alreadyInOrder && !_isGuest;
            }
            else
            {
                AddToOrderButton.Visible = false;
                QuantityNumericUpDown.Visible = true;
                this.BackColor = ColorTranslator.FromHtml("#D2F6E7");
            }

            FactoryNameLabel.Text = _products.Factories.Factory_Name.ToString() + " | " + _products.Product_Name.ToString();
            CategotyLabel.Text = "Категория: " + _products.Categories.Category_Name.ToString();
            CompositionLabel.Text = "Состав: " + _products.Composition.ToString();
            CostLabel.Text = _products.Price.ToString() + " руб.";
        }

        private void AddToOrderButton_Click(object sender, EventArgs e)
        {
            Product_Stock quantity = sizeComboBox.SelectedItem as Product_Stock;
            if (quantity == null) return;

            this.AddToOrderButton.Visible = false;
            MainForm mainForm = this.FindForm() as MainForm;
            if (mainForm == null) return;

            Order_Items order_Items = new Order_Items();
            order_Items.Unit_Price = _products.Price;
            order_Items.Quantity = 1;
            order_Items.Id_Product = _products.Id_Product;
            order_Items.Id_Order = mainForm._order.Id_Order;
            order_Items.Size = quantity.Size;

            mainForm._orderList.Add(order_Items);
        }

        private void sizeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillFields();
        }

        private void ProductUserControl_Load(object sender, EventArgs e)
        {
            _isLoading = true;

            if (!_isNew)
                if (_user != null && _user.Id_Role == 2)
                    this.Enabled = false;

            if (_isGuest)
            {
                AddToOrderButton.Visible = false;
            }

            if (_products == null && _orderItems != null)
            {
                _products = _orderItems.Products;
            }

            if (_products == null)
            {
                _isLoading = false;
                return;
            }

            int productId = _products.Id_Product;
            bool hasOrderItem = _orderItems != null;
            var currentOrderSize = hasOrderItem ? _orderItems.Size : default;

            sizes = Program.context.Product_Stock.Where(p => p.Id_Product == productId && (p.Quantity > 0 || (hasOrderItem && p.Size == currentOrderSize)))
            .OrderBy(p => p.Size).ToList();

            sizeComboBox.DisplayMember = "Size";
            sizeComboBox.ValueMember = "Size";
            sizeComboBox.DataSource = sizes;

            if (_orderItems != null)
            {
                var savedSize = sizes.FirstOrDefault(s => s.Size == currentOrderSize);
                sizeComboBox.SelectedItem = savedSize ?? (sizes.Count > 0 ? sizes[0] : null);
            }
            else if (sizes.Count > 0)
            {
                sizeComboBox.SelectedIndex = 0;
            }

            FillFields();

            if (_orderItems != null)
            {
                QuantityNumericUpDown.Minimum = 1;
                decimal value = Math.Max(1, Math.Min(_orderItems.Quantity, QuantityNumericUpDown.Maximum));
                QuantityNumericUpDown.Value = value;
                _orderItems.Quantity = (int)value;
            }

            _isLoading = false;
        }


        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (_orderItems == null) return;

            OrderForm orderForm = this.FindForm() as OrderForm;
            orderForm?.RemoveOrderItem(_orderItems, this);
        }

        private void QuantityNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            if (_orderItems == null || _isLoading) return;

            _orderItems.Quantity = (int)QuantityNumericUpDown.Value;

            OrderForm orderForm = this.FindForm() as OrderForm;
            orderForm?.RecalculateTotal();
        }
    }
}