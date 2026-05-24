using System;

namespace ExchangeOffice.Data.Entities
{
    public class ExchangeRateSnapshot
    {
        public int Id { get; set; }
        public string CurrencyCode { get; set; }
        public decimal Rate { get; set; }
        public DateTime EffectiveDate { get; set; }
    }
}
