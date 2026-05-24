using System.Collections.Generic;
using Newtonsoft.Json;

namespace ExchangeOffice.Service.Models.Nbp
{
    public class NbpRate
    {
        [JsonProperty("currency")]
        public string Currency { get; set; }
        
        [JsonProperty("code")]
        public string Code { get; set; }
        
        [JsonProperty("mid")]
        public decimal Mid { get; set; }
    }

    public class NbpTable
    {
        [JsonProperty("table")]
        public string Table { get; set; }
        
        [JsonProperty("no")]
        public string No { get; set; }
        
        [JsonProperty("effectiveDate")]
        public string EffectiveDate { get; set; }
        
        [JsonProperty("rates")]
        public List<NbpRate> Rates { get; set; }
    }

    public class NbpRateSeries
    {
        [JsonProperty("table")]
        public string Table { get; set; }
        
        [JsonProperty("currency")]
        public string Currency { get; set; }
        
        [JsonProperty("code")]
        public string Code { get; set; }
        
        [JsonProperty("rates")]
        public List<NbpRateDetail> Rates { get; set; }
    }

    public class NbpRateDetail
    {
        [JsonProperty("no")]
        public string No { get; set; }
        
        [JsonProperty("effectiveDate")]
        public string EffectiveDate { get; set; }
        
        [JsonProperty("mid")]
        public decimal Mid { get; set; }
    }
}
