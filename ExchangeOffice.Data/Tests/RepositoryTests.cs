using System;
using System.Linq;
using ExchangeOffice.Data.Repositories;
using ExchangeOffice.Data.Entities;

namespace ExchangeOffice.Data.Tests
{
    public class RepositoryTests
    {
        public static void TestAll()
        {
            Console.WriteLine("Testing Repositories...");
            
            // Test UserRepository
            using (var userRepo = new UserRepository())
            {
                Console.WriteLine("\n--- Testing UserRepository ---");
                
                // Get all users
                var users = userRepo.GetAll().ToList();
                Console.WriteLine($"Found {users.Count} users");
                
                foreach (var user in users)
                {
                    Console.WriteLine($"User: {user.Id} - {user.Username} (Created: {user.CreatedAt})");
                }
                
                if (users.Any())
                {
                    var firstUser = users.First();
                    var userById = userRepo.GetById(firstUser.Id);
                    Console.WriteLine($"Retrieved user by ID: {userById?.Username}");
                    
                    var userByUsername = userRepo.GetByUsername(firstUser.Username);
                    Console.WriteLine($"Retrieved user by username: {userByUsername?.Username}");
                }
            }
            
            // Test CurrencyBalanceRepository
            using (var balanceRepo = new CurrencyBalanceRepository())
            {
                Console.WriteLine("\n--- Testing CurrencyBalanceRepository ---");
                
                if (true) // We know we have user ID 1 from sample data
                {
                    var balances = balanceRepo.GetByUserId(1).ToList();
                    Console.WriteLine($"Found {balances.Count} balances for user 1");
                    
                    foreach (var balance in balances)
                    {
                        Console.WriteLine($"Balance: {balance.CurrencyCode} - {balance.Amount}");
                    }
                }
            }
            
            // Test TransactionRepository
            using (var transactionRepo = new TransactionRepository())
            {
                Console.WriteLine("\n--- Testing TransactionRepository ---");
                
                var transactions = transactionRepo.GetByUserId(1).ToList();
                Console.WriteLine($"Found {transactions.Count} transactions for user 1");
                
                foreach (var trans in transactions.Take(3))
                {
                    Console.WriteLine($"Transaction: {trans.Type} - {trans.SourceAmount} {trans.SourceCurrency} -> {trans.TargetAmount} {trans.TargetCurrency}");
                }
            }
            
            // Test ExchangeRateSnapshotRepository
            using (var rateRepo = new ExchangeRateSnapshotRepository())
            {
                Console.WriteLine("\n--- Testing ExchangeRateSnapshotRepository ---");
                
                var currentRates = rateRepo.GetCurrentRates().ToList();
                Console.WriteLine($"Found {currentRates.Count} current exchange rates");
                
                foreach (var rate in currentRates)
                {
                    Console.WriteLine($"Rate: {rate.CurrencyCode} = {rate.Rate} PLN (Effective: {rate.EffectiveDate:yyyy-MM-dd})");
                }
            }
            
            Console.WriteLine("\nRepository tests completed successfully!");
        }
    }
}
