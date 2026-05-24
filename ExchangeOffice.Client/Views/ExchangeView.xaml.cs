using System.Windows.Controls;
using System.Windows.Input;
using ExchangeOffice.Contracts.Dtos;

namespace ExchangeOffice.Client.Views
{
    public partial class ExchangeView : UserControl
    {
        public ExchangeView()
        {
            InitializeComponent();
        }

        private void DataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is DataGrid dataGrid && dataGrid.SelectedItem is ExchangeRateDto rate)
            {
                var viewModel = DataContext as ViewModels.ExchangeViewModel;
                if (viewModel != null)
                {
                    viewModel.SelectCurrency(rate);
                }
            }
        }
    }
}
