using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using zd3_Library;

namespace zd3_WpfApp
{
    public partial class MainWindow : Window
    {
        private List<Department> departments = new List<Department>();

        public MainWindow()
        {
            InitializeComponent();
            pnlHazard.Visibility = Visibility.Collapsed;

            // При смене типа показываем/скрываем поля
            cmbType.SelectionChanged += (s, e) =>
            {
                if (cmbType.SelectedIndex == 1)
                {
                    pnlHazard.Visibility = Visibility.Visible;
                }
                else
                {
                    pnlHazard.Visibility = Visibility.Collapsed;
                }
            };

            // Тестовые данные
            LoadTestData();
            RefreshList();
        }

        private void LoadTestData()
        {
            departments.Add(new Department("IT отдел", 50000, 15, 2000000, "Смирнов А.А."));
            departments.Add(new Department("HR отдел", 40000, 10, 1000000, "Петрова О.В."));
            departments.Add(new HazardousDepartment("Производство", 55000, 20, 3000000, "Зайцев Е.М.", 2, true, "Средний"));
        }

        private void ClearAllFields()
        {
            txtName.Text = "";
            txtSalary.Text = "";
            txtCoef.Text = "";
            txtBudget.Text = "";
            txtHead.Text = "";
            txtHarm.Text = "";
            chkProtection.IsChecked = false;
            cmbClass.SelectedIndex = 0;
            txtSearch.Text = "";
        }

        private void RefreshList()
        {
            lstDepartments.Items.Clear();
            foreach (var d in departments)
            {
                lstDepartments.Items.Add(d.GetInfo());
            }

            // Статистика
            if (departments.Count > 0)
            {
                double avg = departments.Average(d => d.GetQuality());
                var best = departments.OrderByDescending(d => d.GetQuality()).First();
                lblStats.Text = $"Всего: {departments.Count} | Среднее Q: {avg:F0} | Лучший: {best.Name} (Q: {best.GetQuality():F0})";
            }
            else
            {
                lblStats.Text = "Всего: 0 отделов";
            }
        }

        // Проверка уникальности названия
        private bool IsNameUnique(string name)
        {
            return !departments.Any(d => d.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        // Главная кнопка
        private void BtnGo_Click(object sender, RoutedEventArgs e)
        {
            int action = cmbAction.SelectedIndex;

            switch (action)
            {
                case 0: AddAll(); break;
                case 1: AddCopy(); break;
                case 2: AddNameOnly(); break;
                case 3: DelByName(); break;
                case 4: DelByObject(); break;
                case 5: DelByIndex(); break;
            }
        }

        //добавление по всем параметрам
        private void AddAll()
        {
            try
            {
                // Проверка обязательных полей
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Введите название отдела!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtSalary.Text))
                {
                    MessageBox.Show("Введите базовый оклад!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtCoef.Text))
                {
                    MessageBox.Show("Введите коэффициент!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtBudget.Text))
                {
                    MessageBox.Show("Введите бюджет!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtHead.Text))
                {
                    MessageBox.Show("Введите ФИО руководителя!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // ПРОВЕРКА НА УНИКАЛЬНОСТЬ НАЗВАНИЯ
                if (!IsNameUnique(txtName.Text))
                {
                    MessageBox.Show($"Отдел с названием '{txtName.Text}' уже существует!\nВведите другое название.",
                                   "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (cmbType.SelectedIndex == 0) // Обычный
                {
                    departments.Add(Department.AddDepartment(
                        txtName.Text,
                        double.Parse(txtSalary.Text),
                        double.Parse(txtCoef.Text),
                        double.Parse(txtBudget.Text),
                        txtHead.Text));
                    MessageBox.Show("Добавлен обычный отдел (перегрузка 1)", "Успех");
                }
                else // Вредный
                {
                    if (string.IsNullOrWhiteSpace(txtHarm.Text))
                    {
                        MessageBox.Show("Введите вредность (0-3)!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    departments.Add(new HazardousDepartment(
                        txtName.Text,
                        double.Parse(txtSalary.Text),
                        double.Parse(txtCoef.Text),
                        double.Parse(txtBudget.Text),
                        txtHead.Text,
                        double.Parse(txtHarm.Text),
                        chkProtection.IsChecked ?? false,
                        (cmbClass.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Средний"));
                    MessageBox.Show("Добавлен вредный отдел", "Успех");
                }
                ClearAllFields();
                RefreshList();
            }
            catch (FormatException)
            {
                MessageBox.Show("Проверьте правильность ввода чисел! Оклад, коэффициент, бюджет и вредность должны быть числами.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }

        // добавлени (копированием )
        private void AddCopy()
        {
            if (lstDepartments.SelectedItem == null)
            {
                MessageBox.Show("Выберите отдел для копирования!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string name = GetNameFromSelected();
            var original = departments.FirstOrDefault(d => d.Name == name);

            if (original != null)
            {
                var copy = Department.AddDepartment(original);
                string copyName = original.Name + " (копия)";

                // Если такое название уже есть, добавляем номер
                int copyNumber = 1;
                while (!IsNameUnique(copyName))
                {
                    copyNumber++;
                    copyName = original.Name + $" (копия {copyNumber})";
                }

                copy.Name = copyName;
                departments.Add(copy);
                RefreshList();
                MessageBox.Show($"Добавлен отдел (перегрузка 2 - копирование): {copyName}", "Успех");
            }
        }

        // добавление только название 
        private void AddNameOnly()
        {
            string newName = $"Отдел_{departments.Count + 1}";

            // Проверяем уникальность
            int number = 1;
            while (!IsNameUnique(newName))
            {
                number++;
                newName = $"Отдел_{departments.Count + number}";
            }

            departments.Add(Department.AddDepartment(newName));
            RefreshList();
            MessageBox.Show($"Добавлен отдел (перегрузка 3): {newName}", "Успех");
        }

        //удаление по имени
        private void DelByName()
        {
            if (lstDepartments.SelectedItem == null)
            {
                MessageBox.Show("Выберите отдел для удаления!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string name = GetNameFromSelected();
            if (Department.RemoveDepartment(departments, name))
            {
                RefreshList();
                MessageBox.Show("Удалено (перегрузка 1 - по имени)", "Успех");
            }
        }

        // удаление по объекту
        private void DelByObject()
        {
            if (lstDepartments.SelectedItem == null)
            {
                MessageBox.Show("Выберите отдел для удаления!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string name = GetNameFromSelected();
            var dept = departments.FirstOrDefault(d => d.Name == name);

            if (dept != null && Department.RemoveDepartment(departments, dept))
            {
                RefreshList();
                MessageBox.Show("Удалено (перегрузка 2 - по объекту)", "Успех");
            }
        }

        // удаление по индексу
        private void DelByIndex()
        {
            if (lstDepartments.SelectedItem == null)
            {
                MessageBox.Show("Выберите отдел для удаления!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int index = lstDepartments.SelectedIndex;
            if (Department.RemoveDepartment(departments, index))
            {
                RefreshList();
                MessageBox.Show($"Удалено (перегрузка 3 - по индексу {index})", "Успех");
            }
        }

        // Вспомогательный метод: достать название из выделенной строки
        private string GetNameFromSelected()
        {
            string selected = lstDepartments.SelectedItem.ToString();
            string[] parts = selected.Split(',');

            if (parts.Length > 0)
            {
                return parts[0].Replace("Отдел: ", "");
            }
            else
            {
                return "";
            }
        }

        // Поиск
        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            string search = txtSearch.Text.ToLower();

            if (string.IsNullOrEmpty(search))
            {
                RefreshList();
            }
            else
            {
                lstDepartments.Items.Clear();
                var filtered = departments.Where(d => d.Name.ToLower().Contains(search)).ToList();

                foreach (var d in filtered)
                {
                    lstDepartments.Items.Add(d.GetInfo());
                }

                // Статистика для поиска
                if (filtered.Count > 0)
                {
                    double avg = filtered.Average(d => d.GetQuality());
                    var best = filtered.OrderByDescending(d => d.GetQuality()).First();
                    lblStats.Text = $"Найдено: {filtered.Count} | Среднее Q: {avg:F0} | Лучший: {best.Name}";
                }
                else
                {
                    lblStats.Text = "Ничего не найдено";
                }
            }
        }
    }
}