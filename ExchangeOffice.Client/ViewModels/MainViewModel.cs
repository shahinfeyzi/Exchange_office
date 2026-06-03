using System.Collections.ObjectModel;
using System.Windows.Input;
using ExchangeOffice.Client.Commands;

namespace ExchangeOffice.Client.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private ViewModelBase _currentViewModel;
        private string _statusMessage;

        public MainViewModel()
        {
            // Initialize view models
            ReportsViewModel = new ViewModels.ReportsViewModel();
            UserManagementViewModel = new ViewModels.UserManagementViewModel();
            BalanceViewModel = new ViewModels.BalanceViewModel();
            ExchangeViewModel = new ViewModels.ExchangeViewModel();
            TransactionHistoryViewModel = new ViewModels.TransactionHistoryViewModel();
            
            // Set default view
            CurrentViewModel = ReportsViewModel;
            StatusMessage = "Welcome to Exchange Office";
        }

        public ViewModelBase CurrentViewModel
        {
            get => _currentViewModel;
            set => SetProperty(ref _currentViewModel, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public ReportsViewModel ReportsViewModel { get; }
        public UserManagementViewModel UserManagementViewModel { get; }
        public BalanceViewModel BalanceViewModel { get; }
        public ExchangeViewModel ExchangeViewModel { get; }
        public TransactionHistoryViewModel TransactionHistoryViewModel { get; }

        public ICommand ShowReportsCommand => new RelayCommand(param => CurrentViewModel = ReportsViewModel);
        public ICommand ShowUserManagementCommand => new RelayCommand(param => CurrentViewModel = UserManagementViewModel);
        public ICommand ShowBalanceCommand => new RelayCommand(param => CurrentViewModel = BalanceViewModel);
        public ICommand ShowExchangeCommand => new RelayCommand(param => CurrentViewModel = ExchangeViewModel);
        public ICommand ShowTransactionHistoryCommand => new RelayCommand(param => CurrentViewModel = TransactionHistoryViewModel);
    }
}
