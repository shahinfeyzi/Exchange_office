using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using ExchangeOffice.Client.Commands;
using ExchangeOffice.Client.Extensions;
using ExchangeOffice.Client.Services;
using ExchangeOffice.Contracts.Dtos;

namespace ExchangeOffice.Client.ViewModels
{
    public class ReportsViewModel : ViewModelBase
    {
        private readonly ExchangeOfficeServiceClient _serviceClient;
        private string _statusMessage;
        
        // General stats
        private decimal _totalVolumePln;
        private int _totalTransactions;
        private int _totalUsers;
        
        // Currency-specific stats
        private decimal _usdVolume;
        private decimal _eurVolume;
        private decimal _gbpVolume;
        private decimal _chfVolume;
        
        // Percentage bindings for progress bars (0 to 100)
        private double _usdPercent;
        private double _eurPercent;
        private double _gbpPercent;
        private double _chfPercent;

        private ObservableCollection<TransactionDto> _allTransactions;

        public ReportsViewModel()
        {
            _serviceClient = new ExchangeOfficeServiceClient();
            AllTransactions = new ObservableCollection<TransactionDto>();
            LoadReportsCommand = new RelayCommand(async _ => await LoadReports());

            // Auto-load reports
            _ = LoadReports();
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public decimal TotalVolumePln
        {
            get => _totalVolumePln;
            set => SetProperty(ref _totalVolumePln, value);
        }

        public int TotalTransactions
        {
            get => _totalTransactions;
            set => SetProperty(ref _totalTransactions, value);
        }

        public int TotalUsers
        {
            get => _totalUsers;
            set => SetProperty(ref _totalUsers, value);
        }

        public decimal UsdVolume
        {
            get => _usdVolume;
            set => SetProperty(ref _usdVolume, value);
        }

        public decimal EurVolume
        {
            get => _eurVolume;
            set => SetProperty(ref _eurVolume, value);
        }

        public decimal GbpVolume
        {
            get => _gbpVolume;
            set => SetProperty(ref _gbpVolume, value);
        }

        public decimal ChfVolume
        {
            get => _chfVolume;
            set => SetProperty(ref _chfVolume, value);
        }

        public double UsdPercent
        {
            get => _usdPercent;
            set => SetProperty(ref _usdPercent, value);
        }

        public double EurPercent
        {
            get => _eurPercent;
            set => SetProperty(ref _eurPercent, value);
        }

        public double GbpPercent
        {
            get => _gbpPercent;
            set => SetProperty(ref _gbpPercent, value);
        }

        public double ChfPercent
        {
            get => _chfPercent;
            set => SetProperty(ref _chfPercent, value);
        }

        public ObservableCollection<TransactionDto> AllTransactions
        {
            get => _allTransactions;
            set => SetProperty(ref _allTransactions, value);
        }

        public ICommand LoadReportsCommand { get; }

        private async Task LoadReports()
        {
            try
            {
                StatusMessage = "Loading dashboard analytics...";
                
                // 1. Get all users to find total user count
                var usersResult = await _serviceClient.Client.GetAllUsersAsync();
                if (usersResult.IsSuccess)
                {
                    TotalUsers = usersResult.Data.Length;
                }

                // 2. Get all transactions
                var txResult = await _serviceClient.Client.GetAllTransactionsAsync();
                if (txResult.IsSuccess)
                {
                    var allTx = txResult.Data;
                    
                    AllTransactions.Clear();
                    foreach (var tx in allTx.Take(15)) // Show top 15 recent transactions in dashboard
                    {
                        AllTransactions.Add(tx);
                    }

                    TotalTransactions = allTx.Length;

                    // Calculate Total FX Volume in PLN (exchanges: Buy/Sell, excluding Top-Ups)
                    // Note: Buy/Sell transaction amounts are recorded as SourceAmount or TargetAmount
                    var exchangeTx = allTx.Where(t => t.Type == "Buy" || t.Type == "Sell").ToList();
                    
                    // In DTO: Type 2 is Buy, Type 3 is Sell
                    // Buy: Source = PLN, Target = EUR/USD. SourceAmount is PLN amount.
                    // Sell: Source = EUR/USD, Target = PLN. TargetAmount is PLN amount.
                    decimal plnVolume = 0;
                    foreach (var tx in exchangeTx)
                    {
                        if (tx.Type == "Buy") // Buy (ex: PLN to USD)
                        {
                            plnVolume += tx.SourceAmount; // PLN spent
                        }
                        else if (tx.Type == "Sell") // Sell (ex: USD to PLN)
                        {
                            plnVolume += tx.TargetAmount; // PLN earned
                        }
                    }
                    TotalVolumePln = plnVolume;

                    // Calculate volumes per currency
                    UsdVolume = GetVolumeForCurrency(exchangeTx, "USD");
                    EurVolume = GetVolumeForCurrency(exchangeTx, "EUR");
                    GbpVolume = GetVolumeForCurrency(exchangeTx, "GBP");
                    ChfVolume = GetVolumeForCurrency(exchangeTx, "CHF");

                    // Calculate percentages for progress bars
                    decimal sumVolumes = UsdVolume + EurVolume + GbpVolume + ChfVolume;
                    if (sumVolumes > 0)
                    {
                        UsdPercent = (double)(UsdVolume / sumVolumes * 100);
                        EurPercent = (double)(EurVolume / sumVolumes * 100);
                        GbpPercent = (double)(GbpVolume / sumVolumes * 100);
                        ChfPercent = (double)(ChfVolume / sumVolumes * 100);
                    }
                    else
                    {
                        UsdPercent = EurPercent = GbpPercent = ChfPercent = 0;
                    }

                    StatusMessage = "Dashboard analytics updated successfully";
                }
                else
                {
                    StatusMessage = $"Error loading transactions: {txResult.ErrorMessage}";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Analytics error: {ex.Message}";
            }
        }

        private decimal GetVolumeForCurrency(System.Collections.Generic.List<TransactionDto> txs, string currencyCode)
        {
            decimal vol = 0;
            foreach (var tx in txs)
            {
                if (tx.Type == "Buy" && tx.TargetCurrency == currencyCode) // Buy this currency
                {
                    vol += tx.TargetAmount; // Amount of USD/EUR bought
                }
                else if (tx.Type == "Sell" && tx.SourceCurrency == currencyCode) // Sell this currency
                {
                    vol += tx.SourceAmount; // Amount of USD/EUR sold
                }
            }
            return vol;
        }
    }
}
