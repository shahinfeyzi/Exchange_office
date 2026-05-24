namespace ExchangeOffice.Data.Entities
{
    public class CurrencyBalance
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string CurrencyCode { get; set; }
        public decimal Amount { get; set; }
    }
}
