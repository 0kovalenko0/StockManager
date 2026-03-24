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
    /// Логика взаимодействия для AddEditWarehouse.xaml
    /// </summary>
    public partial class AddEditWarehouse : Window
    {
        public event EventHandler WarehouseChange;

        private Warehouse _currentWarehouse = new Warehouse();

        public AddEditWarehouse(Warehouse selectedWarehouse)
        {
            InitializeComponent();

            if (selectedWarehouse != null)
                _currentWarehouse = selectedWarehouse;

            DataContext = _currentWarehouse;
        }

        private void button_Save_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();
            if (string.IsNullOrEmpty(_currentWarehouse.warehouseName))
                errors.AppendLine("warehousename");
            if (_currentWarehouse.warehouseCapacity < 0)
                errors.AppendLine("warehcapacity");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            if (_currentWarehouse.warehouseId == 0)
            {
                DPEntities.GetContext().Warehouse.Add(_currentWarehouse);
                MessageBox.Show("ok");
            }
            try
            {
                DPEntities.GetContext().SaveChanges();
                WarehouseChange?.Invoke(this, EventArgs.Empty);
                this.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }
    }
}
