using System;
using System.Linq;
using System.Windows.Forms;
using DemoShoes.CustomUserControl;
using DemoShoes.Models;

namespace DemoShoes.AppForms
{
    public partial class AllOrdersForm : Form
    {
        private Users _user;

        public AllOrdersForm(Users users)
        {
            InitializeComponent();
            _user = users;
        }

        private void AllOrdersForm_Load(object sender, EventArgs e) { FillOrderList(); }

        private void FillOrderList()
        {
            flowLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.Controls.Clear();
            try
            {
                var orders = Program.context.Orders.OrderByDescending(o => o.Order_Date).ToList();
                foreach (var order in orders)
                    flowLayoutPanel1.Controls.Add(new OrderUserControl(order, _user));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить заказы: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { flowLayoutPanel1.ResumeLayout(); }
        }

        private void CreateOrderButton_Click(object sender, EventArgs e)
        {
            if (_user == null || (_user.Id_Role != 1 && _user.Id_Role != 2)) return;

            var order = new Orders { Order_Date = DateTime.Now, Id_User = _user.Id_User };
            using (var form = new OrderForm(order, new System.Collections.Generic.List<Order_Items>(), true, true, _user))
            {
                if (form.ShowDialog(this) == DialogResult.OK) FillOrderList();
            }
        }
    }
}
