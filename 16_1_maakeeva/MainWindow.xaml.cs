using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _16_1_maakeeva
{
    public partial class MainWindow : Window
    {
        private List<Student> allStudents = new List<Student>();//список всех студентов

        public MainWindow()
        {
            InitializeComponent();
            dgStudents.ItemsSource = allStudents;//показываем список в таблице
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            string fio = txtSurname.Text.Trim();
            if (string.IsNullOrEmpty(fio))
            {
                MessageBox.Show("Введите фамилию!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);//выводим ошибку
                return;
            }

            ComboBoxItem selectedGroupItem = cmbGroup.SelectedItem as ComboBoxItem;//берем выбранную группу
            string group = "Группа Пр-22";//по умолч
            if (selectedGroupItem != null && selectedGroupItem.Content != null)
            {
                group = selectedGroupItem.Content.ToString();
            }

            Student newStudent = new Student(fio, group);
            allStudents.Add(newStudent);
            txtSurname.Clear();
            cmbGroup.SelectedIndex = 0;

            ObnovTabl();
        }

        private void Filter_Changed(object sender, SelectionChangedEventArgs e)//когда меняется фильтр
        {
            ObnovTabl();
        }

        private void Sort_Changed(object sender, SelectionChangedEventArgs e)//когда меняется сортировка
        {
            ObnovTabl();
        }

        private void ObnovTabl()//обновление таблицы
        {
            if (dgStudents == null)
            {
                return;
            }

            try
            {
                string filterGroup = "Все группы";
                string sortType = "По фамилии";

                ComboBoxItem filterItem = cmbFilter.SelectedItem as ComboBoxItem;//берем выбранный фильтр
                if (filterItem != null && filterItem.Content != null)
                {
                    filterGroup = filterItem.Content.ToString();
                }

                ComboBoxItem sortItem = cmbSort.SelectedItem as ComboBoxItem;//берем выбранную сортировку
                if (sortItem != null && sortItem.Content != null)
                {
                    sortType = sortItem.Content.ToString();
                }

                IEnumerable<Student> result = allStudents.AsEnumerable();//берем всех студентов

                if (filterGroup != "Все группы")
                {
                    result = result.Where(s => s.Group == filterGroup);
                }
                if (sortType == "По фамилии")//если сортировка по фамилии
                {
                    result = result.OrderBy(s => s.Name);//сортируем по фамилии
                }
                else if (sortType == "По группе")//если сортировка по группе
                {
                    result = result.OrderBy(s => s.Group).ThenBy(s => s.Name);//сортируем по группе, потом по фамилии
                }

                List<Student> resultList = result.ToList();
                dgStudents.ItemsSource = resultList;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка при обновлении таблицы: {ex.Message}", "Ошибка");
                dgStudents.ItemsSource = allStudents;
            }
        }

        private void Delete_Selected(object sender, RoutedEventArgs e)//кнопка удаления
        {
            if (dgStudents.SelectedItem == null)
            {
                MessageBox.Show("Выберите студента для удаления!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information); 
                return;
            }

            Student selected = dgStudents.SelectedItem as Student;//берем выбранного студента
            if (selected != null)
            {
                allStudents.Remove(selected);
                ObnovTabl();
            }
        }

        private void Clear_List(object sender, RoutedEventArgs e)//кнопка очистки
        {
            if (allStudents.Count == 0)
            {
                return;
            }
            allStudents.Clear();
            ObnovTabl();
        }
    }
}
