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
using System.Windows.Shapes;

namespace StockManager
{
    /// <summary>
    /// Логика взаимодействия для AddEditWare.xaml
    /// </summary>
    public partial class AddEditWare : Window
    {

        public event EventHandler WareChange;

        private Wares _currentWare = new Wares();
        public AddEditWare(Wares selectedWare)
        {
            InitializeComponent();

            if (selectedWare != null)
                _currentWare = selectedWare;

            DataContext = _currentWare;
            comboCategory.ItemsSource = DPEntities.GetContext().Category.ToList();
        }

        private void Button_Save_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();
            if (string.IsNullOrEmpty(_currentWare.wareName))
                errors.AppendLine("Введіть коректне наіменування товару.");
            if (_currentWare.warePrice <= 0)
                errors.AppendLine("Введіть коректне значення ціни товару.");
            if (comboCategory.SelectedItem == null)
                errors.AppendLine("Виберіть категорію із списку.");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            if (_currentWare.wareId == 0)
            {
                DPEntities.GetContext().Wares.Add(_currentWare);
                //MessageBox.Show("ok");
            }
            try
            {
                DPEntities.GetContext().SaveChanges();
                WareChange?.Invoke(this, EventArgs.Empty);
                this.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }
    }
}
