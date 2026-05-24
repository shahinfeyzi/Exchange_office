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
    public class ExchangeViewModel : ViewModelBase
    {
        private readonly ExchangeOfficeServiceClient _serviceClient;
        private int _selectedUserId;
        private string _statusMessage;
        private ObservableCollection<UserDto> _users;
        private ObservableCollection<ExchangeRateDto> _currentRates;
        private string _exchangeCurrency;
        private decimal _exchangeAmount;
        private string _exchangeType;
        private string _plnPreview;
        private decimal _currentRate;

        public ExchangeViewModel()
        {
            _serviceClient = new ExchangeOfficeServiceClient();
            Users = new ObservableCollection<UserDto>();
            CurrentRates = new ObservableCollection<ExchangeRateDto>();
            ExchangeType = "Buy";

            LoadUsersCommand = new RelayCommand(async _ => await LoadUsers());
            LoadRatesCommand = new RelayCommand(async _ => await LoadCurrentRates());
            ExchangeCommand = new RelayCommand(async _ => await ExecuteExchange(), _ => CanExchange());

            // Load users and rates on initialization
            _ = LoadUsers();
            _ = LoadCurrentRates();
        }

        public int SelectedUserId
        {
            get => _selectedUserId;
            set => SetProperty(ref _selectedUserId, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public ObservableCollection<UserDto> Users
        {
            get => _users;
            set => SetProperty(ref _users, value);
        }

        public ObservableCollection<ExchangeRateDto> CurrentRates
        {
            get => _currentRates;
            set => SetProperty(ref _currentRates, value);
        }

        public string ExchangeCurrency
        {
            get => _exchangeCurrency;
            set => SetProperty(ref _exchangeCurrency, value);
        }

        public decimal ExchangeAmount
        {
            get => _exchangeAmount;
            set
            {
                SetProperty(ref _exchangeAmount, value);
                UpdatePreview();
            }
        }

        public string ExchangeType
        {
            get => _exchangeType;
            set
            {
                SetProperty(ref _exchangeType, value);
                UpdatePreview();
            }
        }

        public string PlnPreview
        {
            get => _plnPreview;
            set => SetProperty(ref _plnPreview, value);
        }

        public ICommand LoadUsersCommand { get; }
        public ICommand LoadRatesCommand { get; }
        public ICommand ExchangeCommand { get; }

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
                    SelectedUserId = selectedUserId;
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

        private async System.Threading.Tasks.Task LoadCurrentRates()
        {
            try
            {
                StatusMessage = "Loading current rates...";
                var result = await _serviceClient.Client.GetCurrentRatesAsync();

                if (result.IsSuccess)
                {
                    CurrentRates.Clear();
                    foreach (var rate in result.Data)
                    {
                        CurrentRates.Add(rate);
                    }
                    StatusMessage = "Current rates loaded";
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

        private async System.Threading.Tasks.Task ExecuteExchange()
        {
            try
            {
                if (ExchangeType == "Buy")
                {
                    StatusMessage = "Buying currency...";
                    var request = new BuyCurrencyRequest
                    {
                        UserId = SelectedUserId,
                        CurrencyCode = ExchangeCurrency,
                        Amount = ExchangeAmount
                    };

                    var result = await _serviceClient.Client.BuyCurrencyAsync(request);
                    if (result.IsSuccess)
                    {
                        StatusMessage = $"Successfully bought {result.Data.Amount} {result.Data.CurrencyCode} for {result.Data.AmountInPLN:F2} PLN";
                        ExchangeAmount = 0;
                    }
                    else
                    {
                        StatusMessage = $"Error: {result.ErrorMessage}";
                    }
                }
                else // Sell
                {
                    StatusMessage = "Selling currency...";
                    var request = new SellCurrencyRequest
                    {
                        UserId = SelectedUserId,
                        CurrencyCode = ExchangeCurrency,
                        Amount = ExchangeAmount
                    };

                    var result = await _serviceClient.Client.SellCurrencyAsync(request);
                    if (result.IsSuccess)
                    {
                        StatusMessage = $"Successfully sold {result.Data.Amount} {result.Data.CurrencyCode} for {result.Data.AmountInPLN:F2} PLN";
                        ExchangeAmount = 0;
                    }
                    else
                    {
                        StatusMessage = $"Error: {result.ErrorMessage}";
                    }
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
            }
        }

        private bool CanExchange()
        {
            return SelectedUserId > 0 &&
                   !string.IsNullOrWhiteSpace(ExchangeCurrency) &&
                   ExchangeAmount > 0 &&
                   !string.IsNullOrWhiteSpace(ExchangeType);
        }

        public void SelectCurrency(ExchangeRateDto rate)
        {
            ExchangeCurrency = rate.CurrencyCode;
            _currentRate = rate.Rate;
            UpdatePreview();
        }

        private void UpdatePreview()
        {
            if (ExchangeAmount > 0 && _currentRate > 0)
            {
                if (ExchangeType == "Buy")
                {
                    // Buying: amount * rate = PLN spent
                    var plnAmount = ExchangeAmount * _currentRate;
                    PlnPreview = $"You will spend {plnAmount:F2} PLN to buy {ExchangeAmount} {ExchangeCurrency}";
                }
                else
                {
                    // Selling: amount / rate = PLN received
                    var plnAmount = ExchangeAmount / _currentRate;
                    PlnPreview = $"You will receive {plnAmount:F2} PLN for selling {ExchangeAmount} {ExchangeCurrency}";
                }
            }
            else
            {
                PlnPreview = "Enter amount and select currency to see preview";
            }
        }
    }
}
