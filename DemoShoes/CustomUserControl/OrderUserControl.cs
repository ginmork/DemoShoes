using DemoShoes.AppForms;
using DemoShoes.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace DemoShoes.CustomUserControl
{
    public partial class OrderUserControl : UserControl
    {
        private Orders _orders;
        private Users _user;

        public OrderUserControl(Orders orders, Users users)
        {
            InitializeComponent();
            _orders = orders;
            _user = users;
        }

        private void OrderUserControl_Load(object sender, EventArgs e)
        {
            RefreshOrderInfo();
            DeleteOrderButton.Visible = (_user.Id_Role == 1 || _user.Id_Role == 2);
        }

        private void RefreshOrderInfo()
        {
            orderIdLabel.Text = "Заказ № " + _orders.Id_Order;
            dateLabel.Text = "Дата: " + _orders.Order_Date.ToString("dd.MM.yyyy HH:mm");

            decimal total = Program.context.Order_Items
                .Where(i => i.Id_Order == _orders.Id_Order)
                .Sum(i => (decimal?)(i.Unit_Price * i.Quantity)) ?? 0;
            sumOrderLabel.Text = "Сумма заказа = " + total.ToString("N2");

            var user = Program.context.Users.FirstOrDefault(u => u.Id_User == _orders.Id_User);
            userLabel.Text = user == null
                ? "Заказал(а) [пользователь удален]"
                : "Заказал(а) " + (user.Last_Name + " " + user.First_Name + " " + user.Middle_Name).Trim();

            quantityProdLabel.Text = "Количество позиций " +
                Program.context.Order_Items.Count(i => i.Id_Order == _orders.Id_Order);
        }

        private void orderIdLabel_Click(object sender, EventArgs e)
        {
            var items = Program.context.Order_Items
                .Where(i => i.Id_Order == _orders.Id_Order).ToList();

            bool isAdmin = _user.Id_Role == 1;
            using (var form = new OrderForm(_orders, items, isNew: false, canEdit: isAdmin, users: _user))
                form.ShowDialog();

            RefreshOrderInfo();
        }

        private void DeleteOrderButton_Click(object sender, EventArgs e)
        {
            if (_user.Id_Role != 1 && _user.Id_Role != 2) return;

            if (MessageBox.Show("Удалить заказ? Остатки товаров будут возвращены на склад.",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (var transaction = Program.context.Database.BeginTransaction())
                {
                    var items = Program.context.Order_Items
                        .Where(i => i.Id_Order == _orders.Id_Order).ToList();

                    // При удалении заказа возвращаем все заказанные единицы в наличие.
                    foreach (var item in items)
                    {
                        var stock = Program.context.Product_Stock.FirstOrDefault(s =>
                            s.Id_Product == item.Id_Product && s.Size == item.Size);
                        if (stock == null)
                            throw new InvalidOperationException("Не найдены остатки товара " +
                                item.Id_Product + ", размер " + item.Size);
                        stock.Quantity += item.Quantity;
                    }

                    Program.context.Order_Items.RemoveRange(items);
                    Program.context.Orders.Remove(_orders);
                    Program.context.SaveChanges();
                    transaction.Commit();
                }

                if (Parent != null) Parent.Controls.Remove(this);
                Dispose();
            }
            catch (Exception ex)
            {
                var message = ex;
                while (message.InnerException != null) message = message.InnerException;
                MessageBox.Show("Ошибка удаления заказа: " + message.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
