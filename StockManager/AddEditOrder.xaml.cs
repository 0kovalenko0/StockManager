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
    /// Логика взаимодействия для AddEditOrder.xaml
    /// </summary>
    public partial class AddEditOrder : Window
    {
        public event EventHandler OrderChange;
        //test
        private Order _currentOrder = new Order();

        public AddEditOrder(Order selectedOrder)
        {
            InitializeComponent();

            if (selectedOrder != null)
            {
                _currentOrder = selectedOrder;
                if (_currentOrder.orderIsDelivered == true)
                {
                    orderCheckbox.IsChecked = true;
                    orderCheckbox.IsHitTestVisible = false;
                }
            }

            DataContext = _currentOrder;

            comboPlan.ItemsSource = DPEntities.GetContext().Plan.ToList();

        }

        private void Button_Save_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();
            if (comboPlan.SelectedItem == null)
                errors.AppendLine("Виберіть план із списку.");
            if (_currentOrder.orderAmount <= 0)
                errors.AppendLine("Введіть коректний обсяг.");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            if (orderCheckbox.IsChecked == true)
            {
                _currentOrder.orderIsDelivered = true;
                Plan plan = DPEntities.GetContext().Plan.FirstOrDefault(p => p.planId == _currentOrder.planID);

                if (plan != null)
                {
                    // Получаем товар, связанный с планом
                    Wares ware = DPEntities.GetContext().Wares.FirstOrDefault(w => w.wareId == plan.wareId);

                    if (ware != null)
                    {
                        ware.wareAmount += _currentOrder.orderAmount;
                    }
                }
            }
            else
                _currentOrder.orderIsDelivered = false;

            try
            {
                DPEntities.GetContext().SaveChanges();
                OrderChange?.Invoke(this, EventArgs.Empty);
                this.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }
    }
}
