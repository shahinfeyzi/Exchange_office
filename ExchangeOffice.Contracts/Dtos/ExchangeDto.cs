namespace ExchangeOffice.Contracts.Dtos
{
    public class BuyCurrencyRequest
    {
        public int UserId { get; set; }
        public string CurrencyCode { get; set; }
        public decimal Amount { get; set; }
    }

    public class SellCurrencyRequest
    {
        public int UserId { get; set; }
        public string CurrencyCode { get; set; }
        public decimal Amount { get; set; }
    }

    public class ExchangeResultDto
    {
        public int UserId { get; set; }
        public string CurrencyCode { get; set; }
        public decimal Amount { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal AmountInPLN { get; set; }
        public System.DateTime TransactionDate { get; set; }
        public string TransactionType { get; set; }
    }
}
