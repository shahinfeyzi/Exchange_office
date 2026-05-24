namespace ExchangeOffice.Contracts.Dtos
{
    public class BalanceDto
    {
        public string CurrencyCode { get; set; }
        public decimal Amount { get; set; }
    }

    public class TopUpRequest
    {
        public int UserId { get; set; }
        public string CurrencyCode { get; set; }
        public decimal Amount { get; set; }
    }

    public class TopUpResponse
    {
        public int UserId { get; set; }
        public string CurrencyCode { get; set; }
        public decimal NewBalance { get; set; }
    }
}
