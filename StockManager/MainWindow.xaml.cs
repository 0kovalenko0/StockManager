using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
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

namespace StockManager
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private DateTime date { get; set; } = new DateTime(2023, 6, 1);
        public DateTime Date
        {
            get { return date; }
            set
            {
                date = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChangedEventHandler handler = this.PropertyChanged;
            if (handler != null)
            {
                var e = new PropertyChangedEventArgs(propertyName);
                handler(this, e);
            }
        }
        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            InitializeDataGrids();

            waresForecastComboBox.ItemsSource = DPEntities.GetContext().Wares.ToList();

        }

        //Wares

        private void AddWare_Click(object sender, RoutedEventArgs e)
        {
            AddEditWare addEditWare = new AddEditWare(null);
            addEditWare.WareChange += AddEditChange;
            addEditWare.Show();
        }

        private void EditWare_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridWares.SelectedItem != null)
            {
                Wares selectedWare = (Wares)dataGridWares.SelectedItem;
                AddEditWare addEditWare = new AddEditWare(selectedWare);
                addEditWare.WareChange += AddEditChange;
                addEditWare.Show();
            }
            else
            {
                MessageBox.Show("Будь ласка, виберіть товар для редагування.");
            }
        }

        private void DeleteWare_Click(object sender, RoutedEventArgs e)
        {
            var waresForRemoving = dataGridWares.SelectedItems.Cast<Wares>().ToList();

            if (MessageBox.Show($"Підтвердіть видалення  {waresForRemoving.Count()} елементів.", "Видалення", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    DPEntities.GetContext().Wares.RemoveRange(waresForRemoving);
                    DPEntities.GetContext().SaveChanges();
                    dataGridWares.ItemsSource = DPEntities.GetContext().Wares.ToList();
                    dataGridWares.Items.Refresh();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message.ToString());
                }
            }
        }

        //Warehouse

        private void AddWarehouse_Click(object sender, RoutedEventArgs e)
        {
            AddEditWarehouse addEditWarehouse = new AddEditWarehouse(null);
            addEditWarehouse.WarehouseChange += AddEditChange;
            addEditWarehouse.Show();
        }

        private void EditWarehouse_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridWarehouse.SelectedItem != null)
            {
                Warehouse selectedWarehouse = (Warehouse)dataGridWarehouse.SelectedItem;
                AddEditWarehouse addEditWarehouse = new AddEditWarehouse(selectedWarehouse);
                addEditWarehouse.WarehouseChange += AddEditChange;
                addEditWarehouse.Show();
            }
            else
            {
                MessageBox.Show("Будь ласка, виберіть склад для редагування.");
            }
        }

        private void DeleteWarehouse_Click(object sender, RoutedEventArgs e)
        {
            var warehousesForRemoving = dataGridWarehouse.SelectedItems.Cast<Warehouse>().ToList();

            if (MessageBox.Show($"Підтвердіть видалення  {warehousesForRemoving.Count()} елементів.", "Видалення", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    DPEntities.GetContext().Warehouse.RemoveRange(warehousesForRemoving);
                    DPEntities.GetContext().SaveChanges();
                    dataGridWarehouse.ItemsSource = DPEntities.GetContext().Warehouse.ToList();
                    dataGridWarehouse.Items.Refresh();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message.ToString());
                }
            }
        }

        //Supliers

        private void AddSupplier_Click(object sender, RoutedEventArgs e)
        {
            AddEditSupplier addEditSupplier = new AddEditSupplier(null);
            addEditSupplier.SupplierChange += AddEditChange;
            addEditSupplier.Show();
        }

        private void EditSupplier_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridSupplier.SelectedItem != null)
            {
                Supplier selectedSuppliers = (Supplier)dataGridSupplier.SelectedItem;
                AddEditSupplier addEditSupplier = new AddEditSupplier(selectedSuppliers);
                addEditSupplier.SupplierChange += AddEditChange;
                addEditSupplier.Show();
            }
            else
            {
                MessageBox.Show("Будь ласка, виберіть постачальника для редагування.");
            }
        }

        private void DeleteSupplier_Click(object sender, RoutedEventArgs e)
        {
            var suppliersForRemoving = dataGridSupplier.SelectedItems.Cast<Supplier>().ToList();

            if (MessageBox.Show($"Підтвердіть видалення  {suppliersForRemoving.Count()} елементів.", "Видалення", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    DPEntities.GetContext().Supplier.RemoveRange(suppliersForRemoving);
                    DPEntities.GetContext().SaveChanges();
                    dataGridSupplier.ItemsSource = DPEntities.GetContext().Supplier.ToList();
                    dataGridSupplier.Items.Refresh();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message.ToString());
                }
            }
        }

        //Sales

        private void AddSale_Click(object sender, RoutedEventArgs e)
        {
            AddEditSale addEditSale = new AddEditSale(null);
            addEditSale.SaleChange += AddEditChange;
            addEditSale.Show();
        }

        private void EditSale_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridSales.SelectedItem != null)
            {
                Sales selectedSale = (Sales)dataGridSales.SelectedItem;
                AddEditSale addEditSale = new AddEditSale(selectedSale);
                addEditSale.SaleChange += AddEditChange;
                addEditSale.Show();
            }
            else
            {
                MessageBox.Show("Будь ласка, виберіть продажу для редагування.");
            }
        }

        //Plan

        private void AddPlan_Click(object sender, RoutedEventArgs e)
        {
            AddEditPlan addEditPlan = new AddEditPlan(null);
            addEditPlan.PlanChange += AddEditChange;
            addEditPlan.Show();
        }

        private void EditPlan_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridPlan.SelectedItem != null)
            {
                Plan selectedPlan = (Plan)dataGridPlan.SelectedItem;
                AddEditPlan addEditPlan = new AddEditPlan(selectedPlan);
                addEditPlan.PlanChange += AddEditChange;
                addEditPlan.Show();
            }
            else
            {
                MessageBox.Show("Будь ласка, виберіть план для редагування.");
            }
        }

        //Order

        private void EditOrder_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridOrder.SelectedItem != null)
            {
                Order selectedOrder = (Order)dataGridOrder.SelectedItem;
                AddEditOrder addEditOrder = new AddEditOrder(selectedOrder);
                addEditOrder.OrderChange += AddEditChange;
                addEditOrder.Show();
            }
            else
            {
                MessageBox.Show("Будь ласка, виберіть замовлення для редагування.");
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = searchTextBox.Text.ToLower();


            if (string.IsNullOrWhiteSpace(searchText))
            {
                dataGridWares.ItemsSource = DPEntities.GetContext().Wares.ToList();
            }
            else
            {
                var filteredData = DPEntities.GetContext().Wares.Where(w => w.wareName.ToLower().StartsWith(searchText)).ToList();
                dataGridWares.ItemsSource = filteredData;
            }
        }

        private void SearchTextBox2_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = searchTextBox2.Text.ToLower();


            if (string.IsNullOrWhiteSpace(searchText))
            {
                dataGridSales.ItemsSource = DPEntities.GetContext().Sales.ToList();
            }
            else
            {
                var matchingWareIds = DPEntities.GetContext().Wares
                        .Where(ware => ware.wareName.ToLower().Contains(searchText))
                        .Select(ware => ware.wareId)
                        .ToList();

                var filteredData = DPEntities.GetContext().Sales
                    .Where(sale => matchingWareIds.Contains(sale.wareId))
                    .ToList();

                dataGridSales.ItemsSource = filteredData;
            }
        }

        public void AddEditChange(object sender, EventArgs e)
        {
            InitializeDataGrids();
        }
 
        private void InitializeDataGrids()
        {
            dataGridWares.ItemsSource = DPEntities.GetContext().Wares.ToList();
            dataGridWares.Items.Refresh();
            dataGridWarehouse.ItemsSource = DPEntities.GetContext().Warehouse.ToList();
            dataGridWarehouse.Items.Refresh();
            dataGridSupplier.ItemsSource = DPEntities.GetContext().Supplier.ToList();
            dataGridSupplier.Items.Refresh();
            dataGridSales.ItemsSource = DPEntities.GetContext().Sales.OrderByDescending(s => s.saleDate).ToList();
            dataGridSales.Items.Refresh();
            dataGridPlan.ItemsSource = DPEntities.GetContext().Plan.ToList();
            dataGridPlan.Items.Refresh();
            dataGridOrder.ItemsSource = DPEntities.GetContext().Order.ToList();
            dataGridPlan.Items.Refresh();
        }

        private void abcButton_Click(object sender, RoutedEventArgs e)
        {
            var salesData = DPEntities.GetContext().Sales.ToList();

            var groupedData = salesData.GroupBy(s => s.wareId)
                                       .Select(g => new { wareId = g.Key, totalAmount = g.Sum(s => s.saleTotalPrice) })
                                       .OrderByDescending(g => g.totalAmount)
                                       .ToList();

            var totalRevenue = groupedData.Sum(g => g.totalAmount);

            var revenueShares = groupedData.Select(g => g.totalAmount / totalRevenue).ToArray();

            var cumulativePercentage = new decimal[revenueShares.Length];
            decimal cumulativeSum = 0;

            for (int i = 0; i < revenueShares.Length; i++)
            {
                cumulativeSum += revenueShares[i];
                cumulativePercentage[i] = cumulativeSum;
            }

            var categoryA = new List<object>();
            var categoryB = new List<object>();
            var categoryC = new List<object>();

            for (int i = 0; i < cumulativePercentage.Length; i++)
            {
                var groupedItem = groupedData[i];
                var ware = DPEntities.GetContext().Wares.ToList().FirstOrDefault(w => w.wareId == groupedItem.wareId);

                var categoryItem = new
                {
                    ware.wareId,
                    ware.wareName,
                    groupedItem.totalAmount
                };

                if (cumulativePercentage[i] <= (decimal)0.8)
                {
                    categoryA.Add(categoryItem);
                }
                else if (cumulativePercentage[i] <= (decimal)0.95)
                {
                    categoryB.Add(categoryItem);
                }
                else
                {
                    categoryC.Add(categoryItem);
                }

            }

            dataGridA.ItemsSource = categoryA;
            dataGridB.ItemsSource = categoryB;
            dataGridC.ItemsSource = categoryC;
        }

        private void waresForecastComboBox_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if(waresForecastComboBox.SelectedItem is Wares selectedWare)
            {
                //MessageBox.Show($"Selected wareId: {selectedWare.wareId}");
                DateTime startDate = Date.AddDays(-7);
                DateTime[] dateArray = new DateTime[15];

                for (int i = 0; i < dateArray.Length; i++)
                {
                    dateArray[i] = startDate.AddDays(i);
                }

                double[] dataX1;
                dataX1 = dateArray.Take(7).Select(x => x.ToOADate()).ToArray();

                double[] dataY1 = new double[dataX1.Length];

                var sales = DPEntities.GetContext().Sales.ToList();

                for (int i = 0; i < dataX1.Length; i++)
                {
                    DateTime currentDate = DateTime.FromOADate(dataX1[i]);
                    double totalAmount = (double)sales
                        .Where(s => s.wareId == selectedWare.wareId && s.saleDate.Date == currentDate.Date)
                        .Sum(s => s.saleAmount);

                    dataY1[i] = totalAmount;
                }

                double[] dataX2;
                dataX2 = dateArray.Select(x => x.ToOADate()).ToArray();

                double gamma = 0.99;
                double lambda = 0.0025;

                double[] dataY2 = new double[dataX2.Length];
                dataY2[0] = dataY1[0];

                for (int i = 1; i < dataY2.Length; i++)
                {
                    if (i < dataY1.Length)
                    {
                        dataY2[i] = Math.Round(dataY1[i] * gamma + dataY2[i - 1] * lambda);
                    }
                    else
                    {
                        dataY2[i] = Math.Round(dataY2[i - 1] * gamma + dataY2[i - 1] * lambda);
                    }
                }

                WpfPlot1.Plot.Clear();
                WpfPlot1.Plot.AddScatter(dataX1, dataY1, label: "Продажі");
                WpfPlot1.Plot.AddScatter(dataX2, dataY2, label: "Прогноз");
                WpfPlot1.Plot.XAxis.DateTimeFormat(true);
                WpfPlot1.Plot.Legend();
                WpfPlot1.Refresh();
            }
        }

        

        private void dateButton_Click(object sender, RoutedEventArgs e)
        {
            Date = Date.AddDays(1);
            var plans = DPEntities.GetContext().Plan.ToList();

            foreach (var plan in plans)
            {
                if (plan.planIsActive)
                {
                    double totalAmount = (double)DPEntities.GetContext().Sales.ToList()
                        .Where(s => s.wareId == plan.wareId && s.saleDate.Date >= Date.AddDays(-7) && s.saleDate.Date <= Date)
                        .Sum(s => s.saleAmount);

                    double dj = totalAmount / plan.planInterval;

                    double dpj = dj * 0.99 + dj * 0.0025;

                    int wareAmount = DPEntities.GetContext().Wares
                        .Where(w => w.wareId == plan.wareId)
                        .Select(w => w.wareAmount)
                        .FirstOrDefault();

                    double rpj = Math.Round(wareAmount - dpj * 7);

                    int deliveryTime = DPEntities.GetContext().Supplier
                        .Where(w => w.supplierId == plan.supplierId)
                        .Select(w => w.supplierDeliveryTime)
                        .FirstOrDefault();

                    if (rpj/dpj <= deliveryTime)
                    {
                        CreateOrders(plan);
                    }

                }
            }
        }

        private void CreateOrders(Plan plan)
        {
            Order _currentOrder = new Order
            {
                planID = plan.planId,
                orderAmount = 33
            };

            int deliveryTime = DPEntities.GetContext().Supplier
                .Where(w => w.supplierId == plan.supplierId)
                .Select(w => w.supplierDeliveryTime)
                .FirstOrDefault();

            _currentOrder.orderDeliveryDate = Date.AddDays(deliveryTime);

            decimal price = DPEntities.GetContext().Wares
                .Where(w => w.wareId == plan.wareId)
                .Select(w => w.warePrice)
                .FirstOrDefault();

            _currentOrder.orderPrice = _currentOrder.orderAmount * price;
            _currentOrder.orderIsDelivered = false;
            _currentOrder.orderComment = "";
            _currentOrder.orderRating = 0;

            DPEntities.GetContext().Order.Add(_currentOrder);
            DPEntities.GetContext().SaveChanges();
            InitializeDataGrids();

        }
    }
}
