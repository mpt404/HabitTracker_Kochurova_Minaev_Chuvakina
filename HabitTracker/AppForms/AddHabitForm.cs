using HabitTracker.Models;
using HabitTracker.Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HabitTracker.AppForms
{
    public partial class AddHAbitForm : Form
    {
        // ОБЪЯВЛЯЕМ ПОЛЯ 
        private HabitRepository repository = new HabitRepository();
        private int userId;

        // КОНСТРУКТОР
        public AddHAbitForm(int userId)
        {
            InitializeComponent();
            this.userId = userId;  // ← теперь userId существует
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            if (cmbColor.Items.Count > 0)
                cmbColor.SelectedIndex = 0;
        }

        // КНОПКА "СОХРАНИТЬ"
        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string description = txtDescription.Text.Trim();
            string color = cmbColor.SelectedItem?.ToString() ?? "#4CAF50";
            int target = (int)numTarget.Value;

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите название привычки!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (name.Length < 2)
            {
                MessageBox.Show("Название должно быть не короче 2 символов!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            try
            {
                repository.AddHabit(userId, name, description, color, target);

                MessageBox.Show("Привычка успешно добавлена!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // КНОПКА "ОТМЕНА"
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // НАЖАТИЕ ENTER В ПОЛЕ НАЗВАНИЯ
        private void txtName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
                txtDescription.Focus();
        }

        // НАЖАТИЕ ENTER В ПОЛЕ ОПИСАНИЯ
        private void txtDescription_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
                btnSave.PerformClick();
        }

        // ПРЕДПРОСМОТР ЦВЕТА
        //private void cmbColor_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    string color = cmbColor.SelectedItem?.ToString() ?? "#4CAF50";
        //    btnSave.BackColor = System.Drawing.ColorTranslator.FromHtml(color);
        //    btnSave.ForeColor = System.Drawing.Color.White;
        //}
    }
}