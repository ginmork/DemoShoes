using DemoShoes.CustomUserControl;
using DemoShoes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Data.Entity;

namespace DemoShoes.AppForms
{
    public partial class OrderForm : Form
    {
        private bool _isNew;
        private bool _canEdit;
        private List<Order_Items> _items;
        private Orders _order;
        private Users _user;
        private readonly Dictionary<string, int> _initialQuantities = new Dictionary<string, int>();
        public decimal _price;

        public decimal Price
        {
            get { return _price; }
            set { _price = value; OnPriceChanged(); }
        }

        public OrderForm(Users users)
        {
            InitializeComponent();
            _user = users;
            _isNew = true;
            _canEdit = true;
            _items = new List<Order_Items>();
            _order = new Orders();
        }

        public OrderForm(Orders order, List<Order_Items> items, bool isNew, bool canEdit, Users users)
        {
            InitializeComponent();
            _order = order;
            _items = items ?? new List<Order_Items>();
            _isNew = isNew;
            _canEdit = canEdit;
            _user = users;

            // Сохраняем исходные количества до изменения элементов в интерфейсе.
            foreach (var item in _items)
                _initialQuantities[Key(item.Id_Product, item.Size)] = item.Quantity;
        }

        private static string Key(int productId, object size)
        {
            return productId + "|" + Convert.ToString(size);
        }

        private void OrderForm_Load(object sender, EventArgs e)
        {
            foreach (var prod in _items)
                flowLayoutPanel1.Controls.Add(new ProductUserControl(prod, false, _isNew, _user));

            RecalculateTotal();

            var users = Program.context.Users.ToList().Select(u => new
            {
                u.Id_User,
                FullName = (u.Last_Name + " " + u.First_Name + " " + u.Middle_Name).Trim()
            }).ToList();

            UserComboBox.DisplayMember = "FullName";
            UserComboBox.ValueMember = "Id_User";
            UserComboBox.DataSource = users;
            if (users.Count > 0)
                UserComboBox.SelectedValue = _order.Id_User;
            UserComboBox.Enabled = _canEdit;

            CreateOrderButton.Text = _isNew ? "Оформить заказ" : "Сохранить изменения";
            CreateOrderButton.Visible = _canEdit;
            CreateOrderButton.Enabled = _items.Count > 0;
        }

        private void CreateOrderButton_Click(object sender, EventArgs e)
        {
            if (!_canEdit || _items.Count == 0) return;

            if (MessageBox.Show("Вы уверены, что хотите сохранить?", "Информация",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                using (var transaction = Program.context.Database.BeginTransaction())
                {
                    if (_isNew)
                    {
                        // Проверяем и списываем остатки только при подтверждении заказа.
                        foreach (var item in _items)
                        {
                            var stock = Program.context.Product_Stock.FirstOrDefault(s =>
                                s.Id_Product == item.Id_Product && s.Size == item.Size);
                            if (stock == null || stock.Quantity < item.Quantity)
                                throw new InvalidOperationException(
                                    "Недостаточно товара на складе: товар " + item.Id_Product +
                                    ", размер " + item.Size + ". Доступно: " +
                                    (stock == null ? 0 : stock.Quantity));

                            stock.Quantity -= item.Quantity;
                        }

                        _order.Order_Date = DateTime.Now;
                        _order.Id_User = _user.Id_Role == 1
                            ? Convert.ToInt32(UserComboBox.SelectedValue)
                            : _user.Id_User;

                        Program.context.Orders.Add(_order);
                        Program.context.SaveChanges(); // получаем Id_Order

                        foreach (var item in _items)
                        {
                            item.Id_Order = _order.Id_Order;
                            Program.context.Order_Items.Add(item);
                        }
                        Program.context.SaveChanges();
                    }
                    else
                    {
                        // Возвращаем/списываем разницу между прежним и новым количеством.
                        var newQuantities = _items
                            .GroupBy(i => Key(i.Id_Product, i.Size))
                            .ToDictionary(g => g.Key, g => g.Sum(i => i.Quantity));

                        var allKeys = _initialQuantities.Keys
                            .Union(newQuantities.Keys).Distinct().ToList();

                        foreach (var key in allKeys)
                        {
                            int oldQty = _initialQuantities.ContainsKey(key) ? _initialQuantities[key] : 0;
                            int newQty = newQuantities.ContainsKey(key) ? newQuantities[key] : 0;
                            int difference = oldQty - newQty; // положительное значение возвращаем на склад

                            if (difference == 0) continue;

                            var parts = key.Split('|');
                            int productId = Convert.ToInt32(parts[0]);
                            string size = parts[1];

                            var stock = Program.context.Product_Stock.FirstOrDefault(s =>
                                s.Id_Product == productId && s.Size.ToString() == size);
                            if (stock == null)
                                throw new InvalidOperationException("Не найдена запись остатков: товар " +
                                    productId + ", размер " + size);

                            if (difference < 0 && stock.Quantity < -difference)
                                throw new InvalidOperationException("Недостаточно остатка для увеличения заказа. " +
                                    "Товар " + productId + ", размер " + size +
                                    ", доступно " + stock.Quantity + ".");

                            stock.Quantity += difference;
                        }

                        _order.Id_User = Convert.ToInt32(UserComboBox.SelectedValue);
                        Program.context.SaveChanges();
                    }

                    transaction.Commit();
                }

                if (_isNew)
                {
                    MainForm mainForm = Owner as MainForm;
                    if (mainForm != null)
                    {
                        mainForm._order = new Orders();
                        mainForm._orderList.Clear();
                        mainForm.RefreshProdList();
                    }
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить заказ: " + GetErrorMessage(ex),
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string GetErrorMessage(Exception ex)
        {
            while (ex.InnerException != null) ex = ex.InnerException;
            return ex.Message;
        }

        public void RemoveOrderItem(Order_Items item, ProductUserControl control)
        {
            if (!_canEdit || item == null) return;

            _items.Remove(item);
            if (!_isNew)
                Program.context.Order_Items.Remove(item);

            flowLayoutPanel1.Controls.Remove(control);
            control.Dispose();
            RecalculateTotal();
            CreateOrderButton.Enabled = _items.Count > 0;
        }

        private void OnPriceChanged()
        {
            TotalPriceLabel.Text = "Итого: " + _price.ToString("N2");
            CreateOrderButton.Enabled = _items != null && _items.Count > 0;
        }

        public void RecalculateTotal()
        {
            Price = _items.Sum(o => o.Unit_Price * o.Quantity);
        }

        private void OrderForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_isNew || DialogResult == DialogResult.OK) return;

            // Отмена изменений при закрытии формы крестиком.
            foreach (var entry in Program.context.ChangeTracker.Entries().ToList())
            {
                if (entry.State != EntityState.Detached && entry.State != EntityState.Added)
                    entry.Reload();
                else if (entry.State == EntityState.Added)
                    entry.State = EntityState.Detached;
            }
        }
    }
}
