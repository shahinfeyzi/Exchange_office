using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using ExchangeOffice.Client.Commands;
using ExchangeOffice.Client.Extensions;
using ExchangeOffice.Client.Services;
using ExchangeOffice.Contracts.Dtos;
using ExchangeOffice.Contracts.Common;

namespace ExchangeOffice.Client.ViewModels
{
    public class BalanceViewModel : ViewModelBase
    {
        private readonly ExchangeOfficeServiceClient _serviceClient;
        private int _selectedUserId;
        private string _statusMessage;
        private ObservableCollection<BalanceDto> _balances;
        private ObservableCollection<UserDto> _users;
        private string _topUpCurrency;
        private decimal _topUpAmount;

        public BalanceViewModel()
        {
            _serviceClient = new ExchangeOfficeServiceClient();
            Users = new ObservableCollection<UserDto>();
            Balances = new ObservableCollection<BalanceDto>();
            LoadUsersCommand = new RelayCommand(async _ => await LoadUsers());
            TopUpCommand = new RelayCommand(async _ => await TopUpBalance(), _ => CanTopUp());

            // Load users on initialization
            _ = LoadUsers();
        }

        public int SelectedUserId
        {
            get => _selectedUserId;
            set
            {
                if (SetProperty(ref _selectedUserId, value) && value > 0)
                {
                    _ = LoadBalances();
                }
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public ObservableCollection<BalanceDto> Balances
        {
            get => _balances;
            set => SetProperty(ref _balances, value);
        }

        public ObservableCollection<UserDto> Users
        {
            get => _users;
            set => SetProperty(ref _users, value);
        }

        public string TopUpCurrency
        {
            get => _topUpCurrency;
            set => SetProperty(ref _topUpCurrency, value);
        }

        public decimal TopUpAmount
        {
            get => _topUpAmount;
            set => SetProperty(ref _topUpAmount, value);
        }

        public ICommand LoadUsersCommand { get; }
        public ICommand TopUpCommand { get; }

        private async System.Threading.Tasks.Task LoadUsers()
        {
            try
            {
                var selectedUserId = SelectedUserId;
                StatusMessage = "Loading users...";
                var result = await _serviceClient.Client.GetAllUsersAsync();

                if (result.IsSuccess)
                {
                    Users.Clear();
                    foreach (var user in result.Data)
                    {
                        Users.Add(user);
                    }
                    if (selectedUserId > 0)
                    {
                        SelectedUserId = selectedUserId;
                    }
                    StatusMessage = "Users loaded";
                }
                else
                {
                    StatusMessage = $"Error: {result.ErrorMessage}";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
            }
        }

        private async System.Threading.Tasks.Task LoadBalances()
        {
            try
            {
                StatusMessage = "Loading balances...";
                var result = await _serviceClient.Client.GetBalancesAsync(SelectedUserId);

                if (result.IsSuccess)
                {
                    Balances.Clear();
                    foreach (var balance in result.Data)
                    {
                        Balances.Add(balance);
                    }
                    StatusMessage = $"Loaded {Balances.Count} balances";
                }
                else
                {
                    StatusMessage = $"Error: {result.ErrorMessage}";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
            }
        }

        private async System.Threading.Tasks.Task TopUpBalance()
        {
            try
            {
                StatusMessage = "Topping up balance...";
                var request = new TopUpRequest
                {
                    UserId = SelectedUserId,
                    CurrencyCode = TopUpCurrency,
                    Amount = TopUpAmount
                };

                var result = await _serviceClient.Client.TopUpBalanceAsync(request);

                if (result.IsSuccess)
                {
                    StatusMessage = $"Successfully topped up {result.Data.CurrencyCode}: {result.Data.NewBalance}";
                    TopUpAmount = 0;
                    await LoadBalances();
                }
                else
                {
                    StatusMessage = $"Error: {result.ErrorMessage}";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
            }
        }

        private bool CanTopUp()
        {
            return SelectedUserId > 0 &&
                   !string.IsNullOrWhiteSpace(TopUpCurrency) &&
                   TopUpAmount > 0;
        }
    }
}
