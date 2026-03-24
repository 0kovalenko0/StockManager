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
    /// Логика взаимодействия для AddEditPlan.xaml
    /// </summary>
    public partial class AddEditPlan : Window
    {
        public event EventHandler PlanChange;
        private Plan _currentPlan = new Plan();

        public AddEditPlan(Plan selectedPlan)
        {
            InitializeComponent();

            if (selectedPlan != null)
            {
                _currentPlan = selectedPlan;
                if(_currentPlan.planIsActive == true)
                    planCheckbox.IsChecked = true;
            }

            DataContext = _currentPlan;

            _currentPlan.planDate = new DateTime(2023, 06, 01);

            comboWares.ItemsSource = DPEntities.GetContext().Wares.ToList();
            comboSupplier.ItemsSource = DPEntities.GetContext().Supplier.ToList();
            comboWarehouse.ItemsSource = DPEntities.GetContext().Warehouse.ToList();

        }

        private void Button_Save_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();
            if (comboWares.SelectedItem == null)
                errors.AppendLine("Виберіть товар із списку.");
            if (comboSupplier.SelectedItem == null)
                errors.AppendLine("Виберіть постачальника із списку.");
            if (comboWarehouse.SelectedItem == null)
                errors.AppendLine("Виберіть склад із списку.");
            if (_currentPlan.planInterval <= 0)
                errors.AppendLine("Вкажіть коректне значення інтервалу.");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            if (planCheckbox.IsChecked == true)
            {
                _currentPlan.planIsActive = true;
            }
            else
                _currentPlan.planIsActive = false;

            if (_currentPlan.planId == 0)
            {
                DPEntities.GetContext().Plan.Add(_currentPlan);
                MessageBox.Show("ok");
            }

            try
            {
                DPEntities.GetContext().SaveChanges();
                PlanChange?.Invoke(this, EventArgs.Empty);
                this.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }
    }
}
