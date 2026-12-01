using DemoShoes.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace DemoShoes.AppForms
{
    public partial class AutorizationForm : Form
    {
        public AutorizationForm() { InitializeComponent(); }

        private void usersBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            Validate();
            usersBindingSource.EndEdit();
            tableAdapterManager.UpdateAll(shoes_kurnikovaDataSet);
        }

        private void AutorizationForm_Load(object sender, EventArgs e) { }

        private void CancelButton_Click(object sender, EventArgs e) { Close(); }

        private void AuthButton_Click(object sender, EventArgs e)
        {
            string login = (loginTextBox.Text ?? string.Empty).Trim();
            if (login.Length == 0)
            {
                MessageBox.Show("Введите логин.", "Вход", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                loginTextBox.Focus();
                return;
            }

            try
            {
                Users user = Program.context.Users.FirstOrDefault(p => p.Login == login);
                if (user == null)
                {
                    MessageBox.Show("Пользователь с логином «" + login + "» не найден.",
                        "Ошибка входа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Hide();
                using (var mainForm = new MainForm(user))
                    mainForm.ShowDialog(this);
                Show();
                loginTextBox.Clear();
                loginTextBox.Focus();
            }
            catch (Exception ex)
            {
                Show();
                MessageBox.Show("Не удалось выполнить вход: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GuestButton_Click(object sender, EventArgs e)
        {
            Hide();
            using (var mainForm = new MainForm())
                mainForm.ShowDialog(this);
            Show();
        }
    }
}
