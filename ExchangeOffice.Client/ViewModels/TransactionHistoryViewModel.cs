using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;
using ExchangeOffice.Client.Commands;
using ExchangeOffice.Client.Extensions;
using ExchangeOffice.Client.Services;
using ExchangeOffice.Contracts.Dtos;
using ExchangeOffice.Contracts.Common;

namespace ExchangeOffice.Client.ViewModels
{
    public class TransactionHistoryViewModel : ViewModelBase
    {
        private readonly ExchangeOfficeServiceClient _serviceClient;
        private int _selectedUserId;
        private string _statusMessage;
        private ObservableCollection<TransactionDto> _transactions;
        private ObservableCollection<UserDto> _users;
        private DateTime _fromDate;
        private DateTime _toDate;

        public TransactionHistoryViewModel()
        {
            _serviceClient = new ExchangeOfficeServiceClient();
            Users = new ObservableCollection<UserDto>();
            Transactions = new ObservableCollection<TransactionDto>();
            _fromDate = DateTime.Today.AddDays(-30);
            _toDate = DateTime.Today;

            LoadUsersCommand = new RelayCommand(async _ => await LoadUsers());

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
                    _ = LoadTransactions();
                }
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public ObservableCollection<TransactionDto> Transactions
        {
            get => _transactions;
            set => SetProperty(ref _transactions, value);
        }

        public ObservableCollection<UserDto> Users
        {
            get => _users;
            set => SetProperty(ref _users, value);
        }

        public DateTime FromDate
        {
            get => _fromDate;
            set
            {
                if (SetProperty(ref _fromDate, value) && SelectedUserId > 0)
                {
                    _ = LoadTransactions();
                }
            }
        }

        public DateTime ToDate
        {
            get => _toDate;
            set
            {
                if (SetProperty(ref _toDate, value) && SelectedUserId > 0)
                {
                    _ = LoadTransactions();
                }
            }
        }

        public ICommand LoadUsersCommand { get; }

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

        private async System.Threading.Tasks.Task LoadTransactions()
        {
            try
            {
                StatusMessage = "Loading transactions...";
                ServiceResult<TransactionDto[]> result;

                if (FromDate <= ToDate)
                {
                    result = await _serviceClient.Client.GetTransactionsByDateRangeAsync(SelectedUserId, FromDate, ToDate);
                }
                else
                {
                    result = await _serviceClient.Client.GetTransactionsAsync(SelectedUserId);
                }

                if (result.IsSuccess)
                {
                    Transactions.Clear();
                    foreach (var transaction in result.Data)
                    {
                        Transactions.Add(transaction);
                    }
                    StatusMessage = $"Loaded {Transactions.Count} transactions";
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
    }
}
