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
    /// Логика взаимодействия для AddEditSale.xaml
    /// </summary>
    public partial class AddEditSale : Window
    {
        public event EventHandler SaleChange;
        private Sales _currentSale = new Sales();

        public AddEditSale(Sales selectedSale)
        {
            InitializeComponent();

            if (selectedSale != null)
                _currentSale = selectedSale;

            DataContext = _currentSale;
            comboWares.ItemsSource = DPEntities.GetContext().Wares.ToList();
            _currentSale.saleDate = new DateTime(2023,06,01);
        }

        private void Button_Save_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();
            //if (string.IsNullOrEmpty(_currentSale.wareName))
            //    errors.AppendLine("warename");
            if (comboWares.SelectedItem == null)
                errors.AppendLine("Виберіть товар із списку.");
            if (_currentSale.saleAmount <= 0)
                errors.AppendLine("Вкажіть коректне значення кількості.");


            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            var selectedWares = comboWares.SelectedItem as Wares;
            var ware = DPEntities.GetContext().Wares.FirstOrDefault(w => w.wareId == selectedWares.wareId);
            decimal totalPrice = (_currentSale.saleAmount * (ware.warePrice + ware.wareMarkup)) * (1 - ((decimal)ware.wareDiscount / 100)); 
            _currentSale.saleTotalPrice = totalPrice;

            if (_currentSale.saleId == 0)
            {
                DPEntities.GetContext().Sales.Add(_currentSale);
                //MessageBox.Show("ok");
            }
            try
            {
                DPEntities.GetContext().SaveChanges();
                SaleChange?.Invoke(this, EventArgs.Empty);
                this.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }
    }
}
