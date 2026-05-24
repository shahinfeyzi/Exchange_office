using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using ExchangeOffice.Contracts.Interfaces;
using ExchangeOffice.Contracts.Dtos;
using ExchangeOffice.Contracts.Common;
using ExchangeOffice.Service.Models.Nbp;
using Newtonsoft.Json;

namespace ExchangeOffice.Service.Providers
{
    public class NbpExchangeRateProvider : IExchangeRateProvider
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://api.nbp.pl/api/exchangerates";

        public NbpExchangeRateProvider()
        {
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
        }

        public ServiceResult<ExchangeRateDto> GetCurrentRate(string currencyCode)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(currencyCode))
                {
                    return ServiceResult<ExchangeRateDto>.Failure("Currency code is required");
                }

                // Try table A first, then B if not found
                var result = GetCurrentRateFromTable(currencyCode, "A");
                if (!result.IsSuccess)
                {
                    result = GetCurrentRateFromTable(currencyCode, "B");
                }

                return result;
            }
            catch (Exception ex)
            {
                return ServiceResult<ExchangeRateDto>.Failure($"Error getting current rate: {ex.Message}");
            }
        }

        public ServiceResult<ExchangeRateDto[]> GetCurrentRates()
        {
            try
            {
                var rates = new List<ExchangeRateDto>();

                // Get rates from both tables A and B
                var tableAResult = GetCurrentRatesFromTable("A");
                if (tableAResult.IsSuccess)
                {
                    rates.AddRange(tableAResult.Data);
                }

                var tableBResult = GetCurrentRatesFromTable("B");
                if (tableBResult.IsSuccess)
                {
                    rates.AddRange(tableBResult.Data);
                }

                if (!rates.Any())
                {
                    return ServiceResult<ExchangeRateDto[]>.Failure("No exchange rates available");
                }

                return ServiceResult<ExchangeRateDto[]>.Success(rates.ToArray());
            }
            catch (Exception ex)
            {
                return ServiceResult<ExchangeRateDto[]>.Failure($"Error getting current rates: {ex.Message}");
            }
        }

        public ServiceResult<HistoricalRateDto> GetHistoricalRate(string currencyCode, DateTime date)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(currencyCode))
                {
                    return ServiceResult<HistoricalRateDto>.Failure("Currency code is required");
                }

                // Try table A first, then B if not found
                var result = GetHistoricalRateFromTable(currencyCode, date, "A");
                if (!result.IsSuccess)
                {
                    result = GetHistoricalRateFromTable(currencyCode, date, "B");
                }

                return result;
            }
            catch (Exception ex)
            {
                return ServiceResult<HistoricalRateDto>.Failure($"Error getting historical rate: {ex.Message}");
            }
        }

        public ServiceResult<HistoricalRateDto[]> GetHistoricalRates(string currencyCode, DateTime fromDate, DateTime toDate)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(currencyCode))
                {
                    return ServiceResult<HistoricalRateDto[]>.Failure("Currency code is required");
                }

                if (fromDate > toDate)
                {
                    return ServiceResult<HistoricalRateDto[]>.Failure("From date cannot be after to date");
                }

                // Limit to reasonable range (NBP API limits)
                if ((toDate - fromDate).TotalDays > 367)
                {
                    return ServiceResult<HistoricalRateDto[]>.Failure("Date range cannot exceed 367 days");
                }

                // Try table A first, then B if not found
                var result = GetHistoricalRatesFromTable(currencyCode, fromDate, toDate, "A");
                if (!result.IsSuccess)
                {
                    result = GetHistoricalRatesFromTable(currencyCode, fromDate, toDate, "B");
                }

                return result;
            }
            catch (Exception ex)
            {
                return ServiceResult<HistoricalRateDto[]>.Failure($"Error getting historical rates: {ex.Message}");
            }
        }

        private ServiceResult<ExchangeRateDto> GetCurrentRateFromTable(string currencyCode, string table)
        {
            try
            {
                var url = $"{BaseUrl}/rates/{table}/{currencyCode}/";
                var response = _httpClient.GetAsync(url).Result;

                if (!response.IsSuccessStatusCode)
                {
                    return ServiceResult<ExchangeRateDto>.Failure($"Currency {currencyCode} not found in table {table}");
                }

                var json = response.Content.ReadAsStringAsync().Result;
                var rate = JsonConvert.DeserializeObject<NbpRateSeries>(json);

                if (rate == null)
                {
                    return ServiceResult<ExchangeRateDto>.Failure("No rate data available");
                }

                var exchangeRate = new ExchangeRateDto
                {
                    CurrencyCode = rate.Code,
                    Rate = rate.Rates.First().Mid,
                    EffectiveDate = DateTime.Parse(rate.Rates.First().EffectiveDate)
                };

                return ServiceResult<ExchangeRateDto>.Success(exchangeRate);
            }
            catch (Exception ex)
            {
                return ServiceResult<ExchangeRateDto>.Failure($"Error fetching rate from table {table}: {ex.Message}");
            }
        }

        private ServiceResult<ExchangeRateDto[]> GetCurrentRatesFromTable(string table)
        {
            try
            {
                var url = $"{BaseUrl}/tables/{table}/";
                var response = _httpClient.GetAsync(url).Result;

                if (!response.IsSuccessStatusCode)
                {
                    return ServiceResult<ExchangeRateDto[]>.Failure($"Failed to fetch rates from table {table}");
                }

                var json = response.Content.ReadAsStringAsync().Result;
                var tables = JsonConvert.DeserializeObject<NbpTable[]>(json);

                if (tables == null || !tables.Any())
                {
                    return ServiceResult<ExchangeRateDto[]>.Failure("No table data available");
                }

                var rates = tables.First().Rates.Select(r => new ExchangeRateDto
                {
                    CurrencyCode = r.Code,
                    Rate = r.Mid,
                    EffectiveDate = DateTime.Parse(tables.First().EffectiveDate)
                }).ToArray();

                return ServiceResult<ExchangeRateDto[]>.Success(rates);
            }
            catch (Exception ex)
            {
                return ServiceResult<ExchangeRateDto[]>.Failure($"Error fetching rates from table {table}: {ex.Message}");
            }
        }

        private ServiceResult<HistoricalRateDto> GetHistoricalRateFromTable(string currencyCode, DateTime date, string table)
        {
            try
            {
                var url = $"{BaseUrl}/rates/{table}/{currencyCode}/{date:yyyy-MM-dd}/";
                var response = _httpClient.GetAsync(url).Result;

                if (!response.IsSuccessStatusCode)
                {
                    return ServiceResult<HistoricalRateDto>.Failure($"No rate found for {currencyCode} on {date:yyyy-MM-dd} in table {table}");
                }

                var json = response.Content.ReadAsStringAsync().Result;
                var rate = JsonConvert.DeserializeObject<NbpRateSeries>(json);

                if (rate == null)
                {
                    return ServiceResult<HistoricalRateDto>.Failure("No rate data available");
                }

                var historicalRate = new HistoricalRateDto
                {
                    CurrencyCode = rate.Code,
                    Rate = rate.Rates.First().Mid,
                    Date = DateTime.Parse(rate.Rates.First().EffectiveDate)
                };

                return ServiceResult<HistoricalRateDto>.Success(historicalRate);
            }
            catch (Exception ex)
            {
                return ServiceResult<HistoricalRateDto>.Failure($"Error fetching historical rate from table {table}: {ex.Message}");
            }
        }

        private ServiceResult<HistoricalRateDto[]> GetHistoricalRatesFromTable(string currencyCode, DateTime fromDate, DateTime toDate, string table)
        {
            try
            {
                var url = $"{BaseUrl}/rates/{table}/{currencyCode}/{fromDate:yyyy-MM-dd}/{toDate:yyyy-MM-dd}/";
                var response = _httpClient.GetAsync(url).Result;

                if (!response.IsSuccessStatusCode)
                {
                    return ServiceResult<HistoricalRateDto[]>.Failure($"No rates found for {currencyCode} in specified date range in table {table}");
                }

                var json = response.Content.ReadAsStringAsync().Result;
                var rate = JsonConvert.DeserializeObject<NbpRateSeries>(json);

                if (rate == null)
                {
                    return ServiceResult<HistoricalRateDto[]>.Failure("No rate data available");
                }

                var historicalRates = rate.Rates.Select(r => new HistoricalRateDto
                {
                    CurrencyCode = rate.Code,
                    Rate = r.Mid,
                    Date = DateTime.Parse(r.EffectiveDate)
                }).OrderByDescending(r => r.Date).ToArray();

                return ServiceResult<HistoricalRateDto[]>.Success(historicalRates);
            }
            catch (Exception ex)
            {
                return ServiceResult<HistoricalRateDto[]>.Failure($"Error fetching historical rates from table {table}: {ex.Message}");
            }
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
}
