using System;
using System.Linq;
using ExchangeOffice.Contracts.Interfaces;
using ExchangeOffice.Contracts.Dtos;
using ExchangeOffice.Contracts.Common;
using ExchangeOffice.Service.Validators;
using ExchangeOffice.Service.Mapping;
using ExchangeOffice.Service.Providers;
using ExchangeOffice.Data.Repositories;
using ExchangeOffice.Data.Entities;

namespace ExchangeOffice.Service
{
    public class ExchangeOfficeService : IExchangeOfficeService
    {
        private readonly IUserRepository _userRepository;
        private readonly ICurrencyBalanceRepository _balanceRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly IExchangeRateProvider _exchangeRateProvider;

        public ExchangeOfficeService()
        {
            _userRepository = new UserRepository();
            _balanceRepository = new CurrencyBalanceRepository();
            _transactionRepository = new TransactionRepository();

            // Use NBPExchangeRateProvider directly - no database storage
            _exchangeRateProvider = new NbpExchangeRateProvider();
        }

        public ExchangeOfficeService(IUserRepository userRepository, ICurrencyBalanceRepository balanceRepository,
            ITransactionRepository transactionRepository, IExchangeRateProvider exchangeRateProvider)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _balanceRepository = balanceRepository ?? throw new ArgumentNullException(nameof(balanceRepository));
            _transactionRepository = transactionRepository ?? throw new ArgumentNullException(nameof(transactionRepository));
            _exchangeRateProvider = exchangeRateProvider ?? throw new ArgumentNullException(nameof(exchangeRateProvider));
        }

        public string GetTestMessage()
        {
            return "Exchange Office Service is running successfully!";
        }

        public ServiceResult<RegisterUserResponse> RegisterUser(RegisterUserRequest request)
        {
            try
            {
                // Validate request
                var validationErrors = UserValidator.ValidateRegisterUserRequest(request);
                if (validationErrors.Any())
                {
                    return ServiceResult<RegisterUserResponse>.ValidationFailure(validationErrors);
                }

                // Check if username already exists
                if (_userRepository.ExistsByUsername(request.Username))
                {
                    return ServiceResult<RegisterUserResponse>.Failure("Username already exists");
                }

                // Create user
                var userEntity = UserMapper.ToEntity(request);
                var createdUser = _userRepository.Create(userEntity);

                // Return response
                var response = new RegisterUserResponse
                {
                    UserId = createdUser.Id,
                    Username = createdUser.Username
                };

                return ServiceResult<RegisterUserResponse>.Success(response);
            }
            catch (Exception ex)
            {
                return ServiceResult<RegisterUserResponse>.Failure($"Error registering user: {ex.Message}");
            }
        }

        public ServiceResult<UserDto> GetUser(int userId)
        {
            try
            {
                // Validate user ID
                var validationErrors = UserValidator.ValidateUserId(userId);
                if (validationErrors.Any())
                {
                    return ServiceResult<UserDto>.ValidationFailure(validationErrors);
                }

                // Get user
                var user = _userRepository.GetById(userId);
                if (user == null)
                {
                    return ServiceResult<UserDto>.Failure("User not found");
                }

                // Return DTO
                var userDto = UserMapper.ToDto(user);
                return ServiceResult<UserDto>.Success(userDto);
            }
            catch (Exception ex)
            {
                return ServiceResult<UserDto>.Failure($"Error retrieving user: {ex.Message}");
            }
        }

        public ServiceResult<UserDto[]> GetAllUsers()
        {
            try
            {
                // Get all users
                var users = _userRepository.GetAll();

                // Convert to DTO array
                var userDtos = UserMapper.ToDtoArray(users);

                return ServiceResult<UserDto[]>.Success(userDtos);
            }
            catch (Exception ex)
            {
                return ServiceResult<UserDto[]>.Failure($"Error retrieving users: {ex.Message}");
            }
        }

        public ServiceResult<BalanceDto[]> GetBalances(int userId)
        {
            try
            {
                // Validate user ID
                var validationErrors = BalanceValidator.ValidateUserId(userId);
                if (validationErrors.Any())
                {
                    return ServiceResult<BalanceDto[]>.ValidationFailure(validationErrors);
                }

                // Check if user exists
                var user = _userRepository.GetById(userId);
                if (user == null)
                {
                    return ServiceResult<BalanceDto[]>.Failure("User not found");
                }

                // Get balances
                var balances = _balanceRepository.GetByUserId(userId);

                // Convert to DTO array
                var balanceDtos = BalanceMapper.ToDtoArray(balances);

                return ServiceResult<BalanceDto[]>.Success(balanceDtos);
            }
            catch (Exception ex)
            {
                return ServiceResult<BalanceDto[]>.Failure($"Error retrieving balances: {ex.Message}");
            }
        }

        public ServiceResult<TopUpResponse> TopUpBalance(TopUpRequest request)
        {
            try
            {
                // Validate request
                var validationErrors = BalanceValidator.ValidateTopUpRequest(request);
                if (validationErrors.Any())
                {
                    return ServiceResult<TopUpResponse>.ValidationFailure(validationErrors);
                }

                // Check if user exists
                var user = _userRepository.GetById(request.UserId);
                if (user == null)
                {
                    return ServiceResult<TopUpResponse>.Failure("User not found");
                }

                // Get existing balance
                var existingBalance = _balanceRepository.GetByUserAndCurrency(request.UserId, request.CurrencyCode);

                CurrencyBalance updatedBalance;
                if (existingBalance != null)
                {
                    // Update existing balance
                    existingBalance.Amount += request.Amount;
                    updatedBalance = _balanceRepository.Update(existingBalance);
                }
                else
                {
                    // Create new balance
                    var newBalance = BalanceMapper.ToEntity(request);
                    updatedBalance = _balanceRepository.Create(newBalance);
                }

                // Return response
                var response = BalanceMapper.ToTopUpResponse(updatedBalance);
                return ServiceResult<TopUpResponse>.Success(response);
            }
            catch (Exception ex)
            {
                return ServiceResult<TopUpResponse>.Failure($"Error topping up balance: {ex.Message}");
            }
        }

        public ServiceResult<ExchangeRateDto> GetCurrentRate(string currencyCode)
        {
            return _exchangeRateProvider.GetCurrentRate(currencyCode);
        }

        public ServiceResult<ExchangeRateDto[]> GetCurrentRates()
        {
            return _exchangeRateProvider.GetCurrentRates();
        }

        public ServiceResult<HistoricalRateDto> GetHistoricalRate(string currencyCode, DateTime date)
        {
            return _exchangeRateProvider.GetHistoricalRate(currencyCode, date);
        }

        public ServiceResult<HistoricalRateDto[]> GetHistoricalRates(string currencyCode, DateTime fromDate, DateTime toDate)
        {
            return _exchangeRateProvider.GetHistoricalRates(currencyCode, fromDate, toDate);
        }

        public ServiceResult<ExchangeResultDto> BuyCurrency(BuyCurrencyRequest request)
        {
            try
            {
                // Validate request
                var validationErrors = ExchangeValidator.ValidateBuyCurrencyRequest(request);
                if (validationErrors.Any())
                {
                    return ServiceResult<ExchangeResultDto>.ValidationFailure(validationErrors);
                }

                // Check if user exists
                var user = _userRepository.GetById(request.UserId);
                if (user == null)
                {
                    return ServiceResult<ExchangeResultDto>.Failure("User not found");
                }

                // Get current exchange rate
                var rateResult = _exchangeRateProvider.GetCurrentRate(request.CurrencyCode);
                if (!rateResult.IsSuccess)
                {
                    return ServiceResult<ExchangeResultDto>.Failure(rateResult.ErrorMessage);
                }

                var exchangeRate = rateResult.Data.Rate;
                var amountInPLN = request.Amount * exchangeRate;

                // Get user's PLN balance
                var plnBalance = _balanceRepository.GetByUserAndCurrency(request.UserId, "PLN");
                if (plnBalance == null || plnBalance.Amount < amountInPLN)
                {
                    return ServiceResult<ExchangeResultDto>.Failure($"Insufficient PLN balance. Required: {amountInPLN:F2} PLN");
                }

                // Update balances
                plnBalance.Amount -= amountInPLN;
                _balanceRepository.Update(plnBalance);

                var targetBalance = _balanceRepository.GetByUserAndCurrency(request.UserId, request.CurrencyCode);
                if (targetBalance != null)
                {
                    targetBalance.Amount += request.Amount;
                    _balanceRepository.Update(targetBalance);
                }
                else
                {
                    targetBalance = new CurrencyBalance
                    {
                        UserId = request.UserId,
                        CurrencyCode = request.CurrencyCode.ToUpper(),
                        Amount = request.Amount
                    };
                    _balanceRepository.Create(targetBalance);
                }

                // Record transaction
                var transaction = TransactionMapper.CreateBuyTransaction(request.UserId, request.CurrencyCode,
                    request.Amount, exchangeRate, amountInPLN);
                _transactionRepository.Create(transaction);

                // Return result
                var result = TransactionMapper.ToExchangeResult(transaction, "Buy");
                return ServiceResult<ExchangeResultDto>.Success(result);
            }
            catch (Exception ex)
            {
                return ServiceResult<ExchangeResultDto>.Failure($"Error buying currency: {ex.Message}");
            }
        }

        public ServiceResult<ExchangeResultDto> SellCurrency(SellCurrencyRequest request)
        {
            try
            {
                // Validate request
                var validationErrors = ExchangeValidator.ValidateSellCurrencyRequest(request);
                if (validationErrors.Any())
                {
                    return ServiceResult<ExchangeResultDto>.ValidationFailure(validationErrors);
                }

                // Check if user exists
                var user = _userRepository.GetById(request.UserId);
                if (user == null)
                {
                    return ServiceResult<ExchangeResultDto>.Failure("User not found");
                }

                // Get current exchange rate
                var rateResult = _exchangeRateProvider.GetCurrentRate(request.CurrencyCode);
                if (!rateResult.IsSuccess)
                {
                    return ServiceResult<ExchangeResultDto>.Failure(rateResult.ErrorMessage);
                }

                var exchangeRate = rateResult.Data.Rate;
                var amountInPLN = request.Amount * exchangeRate;

                // Get user's currency balance
                var sourceBalance = _balanceRepository.GetByUserAndCurrency(request.UserId, request.CurrencyCode);
                if (sourceBalance == null || sourceBalance.Amount < request.Amount)
                {
                    return ServiceResult<ExchangeResultDto>.Failure($"Insufficient {request.CurrencyCode} balance. Required: {request.Amount:F2} {request.CurrencyCode}");
                }

                // Update balances
                sourceBalance.Amount -= request.Amount;
                _balanceRepository.Update(sourceBalance);

                var plnBalance = _balanceRepository.GetByUserAndCurrency(request.UserId, "PLN");
                if (plnBalance != null)
                {
                    plnBalance.Amount += amountInPLN;
                    _balanceRepository.Update(plnBalance);
                }
                else
                {
                    plnBalance = new CurrencyBalance
                    {
                        UserId = request.UserId,
                        CurrencyCode = "PLN",
                        Amount = amountInPLN
                    };
                    _balanceRepository.Create(plnBalance);
                }

                // Record transaction
                var transaction = TransactionMapper.CreateSellTransaction(request.UserId, request.CurrencyCode,
                    request.Amount, exchangeRate, amountInPLN);
                _transactionRepository.Create(transaction);

                // Return result
                var result = TransactionMapper.ToExchangeResult(transaction, "Sell");
                return ServiceResult<ExchangeResultDto>.Success(result);
            }
            catch (Exception ex)
            {
                return ServiceResult<ExchangeResultDto>.Failure($"Error selling currency: {ex.Message}");
            }
        }

        public ServiceResult<TransactionDto[]> GetTransactions(int userId)
        {
            try
            {
                // Validate user ID
                var validationErrors = BalanceValidator.ValidateUserId(userId);
                if (validationErrors.Any())
                {
                    return ServiceResult<TransactionDto[]>.ValidationFailure(validationErrors);
                }

                // Check if user exists
                var user = _userRepository.GetById(userId);
                if (user == null)
                {
                    return ServiceResult<TransactionDto[]>.Failure("User not found");
                }

                // Get transactions
                var transactions = _transactionRepository.GetByUserId(userId);

                // Convert to DTO array
                var transactionDtos = TransactionDtoMapper.ToDtoArray(transactions);

                return ServiceResult<TransactionDto[]>.Success(transactionDtos);
            }
            catch (Exception ex)
            {
                return ServiceResult<TransactionDto[]>.Failure($"Error retrieving transactions: {ex.Message}");
            }
        }

        public ServiceResult<TransactionDto[]> GetTransactionsByDateRange(int userId, DateTime fromDate, DateTime toDate)
        {
            try
            {
                // Validate user ID
                var validationErrors = BalanceValidator.ValidateUserId(userId);
                if (validationErrors.Any())
                {
                    return ServiceResult<TransactionDto[]>.ValidationFailure(validationErrors);
                }

                // Validate date range
                if (fromDate > toDate)
                {
                    return ServiceResult<TransactionDto[]>.Failure("From date cannot be after to date");
                }

                // Check if user exists
                var user = _userRepository.GetById(userId);
                if (user == null)
                {
                    return ServiceResult<TransactionDto[]>.Failure("User not found");
                }

                // Get transactions
                var transactions = _transactionRepository.GetByUserIdAndDateRange(userId, fromDate, toDate);

                // Convert to DTO array
                var transactionDtos = TransactionDtoMapper.ToDtoArray(transactions);

                return ServiceResult<TransactionDto[]>.Success(transactionDtos);
            }
            catch (Exception ex)
            {
                return ServiceResult<TransactionDto[]>.Failure($"Error retrieving transactions: {ex.Message}");
            }
        }

        public ServiceResult<TransactionDto[]> GetAllTransactions()
        {
            try
            {
                var transactions = _transactionRepository.GetAll();
                var transactionDtos = TransactionDtoMapper.ToDtoArray(transactions);
                return ServiceResult<TransactionDto[]>.Success(transactionDtos);
            }
            catch (Exception ex)
            {
                return ServiceResult<TransactionDto[]>.Failure($"Error retrieving all transactions: {ex.Message}");
            }
        }
    }
}