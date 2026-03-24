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
    /// Логика взаимодействия для AddEditSupplier.xaml
    /// </summary>
    public partial class AddEditSupplier : Window
    {
        public event EventHandler SupplierChange;

        private Supplier _currentSupplier = new Supplier();

        public AddEditSupplier(Supplier selectedSupplier)
        {
            InitializeComponent();

            if (selectedSupplier != null)
                _currentSupplier = selectedSupplier;

            DataContext = _currentSupplier;

        }

        private void Button_Save_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();
            if (string.IsNullOrEmpty(_currentSupplier.supplierName))
                errors.AppendLine("Введіть коректне найменування постачальника.");
            if (_currentSupplier.supplierDeliveryTime <= 0)
                errors.AppendLine("Введіть коректне значення часу доставки.");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            if (_currentSupplier.supplierId == 0)
            {
                DPEntities.GetContext().Supplier.Add(_currentSupplier);
                MessageBox.Show("ok");
            }
            try
            {
                DPEntities.GetContext().SaveChanges();
                SupplierChange?.Invoke(this, EventArgs.Empty);
                this.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }
    }
}
