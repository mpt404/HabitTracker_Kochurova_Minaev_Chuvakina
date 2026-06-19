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
    public partial class EditHabitForm : Form
    {
        private HabitRepository repository = new HabitRepository();
        private Habits currentHabit;
        private int userId;
        public EditHabitForm(Habits habit,int userId)
        {
            InitializeComponent();
            currentHabit = habit;
            this.userId = userId;
            LoadHabitData();
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
        }

        private void LoadHabitData()
        {
            txtName.Text = currentHabit.habit_name;
            txtDescription.Text = currentHabit.description ?? "";
            numTarget.Value = currentHabit.target_count;

            // Выбираем цвет в ComboBox
            if (cmbColor.Items.Contains(currentHabit.color))
                cmbColor.SelectedItem = currentHabit.color;
            else
                cmbColor.SelectedIndex = 0;

            // Цвет фона под цвет привычки
            this.BackColor = ColorTranslator.FromHtml(currentHabit.color);
            this.BackColor = Color.White; 
            this.BackColor = Color.White; 
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string description = txtDescription.Text.Trim();
            string color = cmbColor.SelectedItem?.ToString() ?? "#4CAF50";
            int target = (int)numTarget.Value;

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите название привычки!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                repository.UpdateHabit(currentHabit.id_habit, userId, name, description, color, target);
                MessageBox.Show("Привычка обновлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // Предпросмотр цвета при выборе
        private void cmbColor_SelectedIndexChanged(object sender, EventArgs e)
        {
            string color = cmbColor.SelectedItem?.ToString() ?? "#4CAF50";
            btnSave.BackColor = ColorTranslator.FromHtml(color);
        }
    }
}
