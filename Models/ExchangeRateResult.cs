using System.Collections.Generic;
namespace FinanceApp.Models
{
    public class ExchangeRateResult
    {
        public string Result { get; set; }
        public string Base_Code { get; set; }

        public Dictionary<string, double> Conversion_Rates {get; set; }
    }
}