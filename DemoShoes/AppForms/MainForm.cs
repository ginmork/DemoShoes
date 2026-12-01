using DemoShoes.AppForms;
using DemoShoes.CustomUserControl;
using DemoShoes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace DemoShoes
{
    public partial class MainForm : Form
    {
        private Users _user;
        public List<Order_Items> _orderList = new List<Order_Items>();
        public Orders _order = new Orders();
        private List<Products> _products = new List<Products>();
        private bool _isGuest = true;

        public MainForm()
        {
            InitializeComponent();
            _user = null;
            _isGuest = true;
            ConfigureAccess();
            LoadProducts();
            splitContainer1.SplitterDistance = 120;
        }

        public MainForm(Users user)
        {
            InitializeComponent();
            _user = user;
            _isGuest = user == null;
            ConfigureAccess();
            LoadProducts();

            if (_user != null)
            {
                _order.Order_Date = DateTime.Now;
                _order.Id_User = _user.Id_User;
            }
        }

        private void ConfigureAccess()
        {
            bool authorized = !_isGuest;
            SearchTextBox.Visible = authorized;
            CategoryComboBox.Visible = authorized;
            SortComboBox.Visible = authorized;
            ClearButton.Visible = authorized;
            SeeOrderButton.Visible = authorized;
            OrderListButton.Visible = authorized && _user != null && (_user.Id_Role == 1 || _user.Id_Role == 2);
        }

        private void LoadProducts()
        {
            try
            {
                _products = Program.context.Products.ToList();
                FillProductsList(_products);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить каталог: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FillProductsList(IEnumerable<Products> products)
        {
            flowLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.Controls.Clear();
            foreach (var prod in products)
                flowLayoutPanel1.Controls.Add(new ProductUserControl(prod, true, _isGuest));
            flowLayoutPanel1.ResumeLayout();
        }

        public void RefreshProdList()
        {
            try
            {
                _products = Program.context.Products.ToList();
                FilterFun();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось обновить каталог: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void ClearList()
        {
            flowLayoutPanel1.Controls.Clear();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (_isGuest) return;

            try
            {
                var categories = Program.context.Categories.OrderBy(c => c.Category_Name).ToList();
                categories.Insert(0, new Categories { Id_Category = 0, Category_Name = "Все категории" });
                CategoryComboBox.DisplayMember = "Category_Name";
                CategoryComboBox.ValueMember = "Id_Category";
                CategoryComboBox.DataSource = categories;
                CategoryComboBox.SelectedIndex = 0;
                SortComboBox.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить категории: " + ex.Message);
            }
        }

        private void SearchTextBox_TextChanged(object sender, EventArgs e) { FilterFun(); }
        private void CategoryComboBox_SelectedIndexChanged(object sender, EventArgs e) { FilterFun(); }
        private void SortComboBox_SelectedIndexChanged(object sender, EventArgs e) { FilterFun(); }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            if (SortComboBox.Items.Count > 0) SortComboBox.SelectedIndex = 0;
            if (CategoryComboBox.Items.Count > 0) CategoryComboBox.SelectedIndex = 0;
            SearchTextBox.Text = string.Empty;
        }


        private void FilterFun()
        {
            if (_products == null)
                return;

            IEnumerable<Products> result = _products;

            // Фильтрация по категории
            if (!_isGuest &&
                CategoryComboBox.SelectedValue != null &&
                int.TryParse(CategoryComboBox.SelectedValue.ToString(), out int categoryId) &&
                categoryId != 0)
            {
                result = result.Where(p => p.Id_Category == categoryId);
            }

            // Поиск без учета регистра и различия е/ё
            string search = NormalizeSearch(
                _isGuest ? string.Empty : SearchTextBox.Text);

            if (!string.IsNullOrWhiteSpace(search))
            {
                result = result.Where(p =>
                    NormalizeSearch(p.Product_Name).Contains(search) ||
                    NormalizeSearch(p.Factories?.Factory_Name).Contains(search) ||
                    NormalizeSearch(p.Categories?.Category_Name).Contains(search) ||
                    NormalizeSearch(p.Composition).Contains(search));
            }

            // Сортировка
            if (!_isGuest)
            {
                if (SortComboBox.SelectedIndex == 1)
                    result = result.OrderBy(p => p.Price);
                else if (SortComboBox.SelectedIndex == 2)
                    result = result.OrderByDescending(p => p.Price);
            }

            FillProductsList(result.ToList());
        }

        // Нормализация поисковой строки
        private string NormalizeSearch(string value)
        {
            return (value ?? string.Empty)
                .Trim()
                .ToLowerInvariant()
                .Replace('ё', 'е');
        }


        private void SeeOrderButton_Click(object sender, EventArgs e)
        {
            if (_user == null) return;
            using (var form = new OrderForm(_order, _orderList, true, true, _user))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                    RefreshProdList();
            }
        }

        private void OrderListButton_Click(object sender, EventArgs e)
        {
            if (_user == null || (_user.Id_Role != 1 && _user.Id_Role != 2)) return;
            using (var form = new AllOrdersForm(_user))
                form.ShowDialog(this);
        }
    }
}
