namespace ExchangeOffice.Contracts.Dtos
{
    public class ExchangeRateDto
    {
        public string CurrencyCode { get; set; }
        public decimal Rate { get; set; }
        public System.DateTime EffectiveDate { get; set; }
    }

    public class HistoricalRateDto
    {
        public string CurrencyCode { get; set; }
        public decimal Rate { get; set; }
        public System.DateTime Date { get; set; }
    }
}
