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

namespace TrifonovSD_01_01
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Пожалуйста, введите название продукта!");
                    return;
                }

                double.TryParse(txtBelok.Text.Replace('.', ','), out double belok);
                double.TryParse(txtUglevods.Text.Replace('.', ','), out double uglevods);
                double.TryParse(txtZhir.Text.Replace('.', ','), out double zhir);

                string selectedType = cmbType.Text;
                if (selectedType.Contains("Базовый"))
                {
                    Food food = new Food(txtName.Text, belok, uglevods);

                    dgResults.Items.Add(new { Type = "Базовый", Name = food.Name, Belok = food.Belok, Uglevods = food.Uglevods, Zhir = "-", Quality = Math.Round(food.GetQuality(), 2) });
                }
                else
                {
                    FoodWithZhir foodWithZhir = new FoodWithZhir(txtName.Text, belok, uglevods, zhir);

                    dgResults.Items.Add(new { Type = "Потомок", Name = foodWithZhir.Name, Belok = foodWithZhir.Belok, Uglevods = foodWithZhir.Uglevods, Zhir =foodWithZhir.Zhir, Quality = Math.Round(foodWithZhir.GetQuality(), 2) });
                }

                txtName.Clear();
                txtZhir.Clear();
                txtUglevods.Clear();
                txtBelok.Clear();
            }catch(ArgumentException ex)
            {
                MessageBox.Show(ex.Message,"Ошибка валидации");
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}");
            }
        }
    }
}
