using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Linq;
using ExchangeOffice.Client.Commands;
using ExchangeOffice.Client.Extensions;
using ExchangeOffice.Client.Services;
using ExchangeOffice.Contracts.Dtos;
using ExchangeOffice.Contracts.Common;

namespace ExchangeOffice.Client.ViewModels
{
    public class UserManagementViewModel : ViewModelBase
    {
        private readonly ExchangeOfficeServiceClient _serviceClient;
        private string _newUsername;
        private string _statusMessage;
        private ObservableCollection<UserDto> _users;

        public UserManagementViewModel()
        {
            _serviceClient = new ExchangeOfficeServiceClient();
            Users = new ObservableCollection<UserDto>();
            LoadUsersCommand = new RelayCommand(async _ => await LoadUsers());
            RegisterUserCommand = new RelayCommand(async _ => await RegisterUser(), _ => !string.IsNullOrWhiteSpace(NewUsername));

            // Load users on initialization
            _ = LoadUsers();
        }

        public string NewUsername
        {
            get => _newUsername;
            set
            {
                SetProperty(ref _newUsername, value);
                ((RelayCommand)RegisterUserCommand).RaiseCanExecuteChanged();
            }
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

        public ICommand LoadUsersCommand { get; }
        public ICommand RegisterUserCommand { get; }

        private async System.Threading.Tasks.Task LoadUsers()
        {
            try
            {
                StatusMessage = "Loading users...";
                var result = await _serviceClient.Client.GetAllUsersAsync();

                if (result.IsSuccess)
                {
                    Users.Clear();
                    foreach (var user in result.Data)
                    {
                        Users.Add(user);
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

        private async System.Threading.Tasks.Task RegisterUser()
        {
            try
            {
                StatusMessage = "Registering user...";
                var request = new RegisterUserRequest { Username = NewUsername };
                var result = await _serviceClient.Client.RegisterUserAsync(request);

                if (result.IsSuccess)
                {
                    StatusMessage = $"User '{result.Data.Username}' registered with ID: {result.Data.UserId}";
                    NewUsername = string.Empty;
                    await LoadUsers();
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
