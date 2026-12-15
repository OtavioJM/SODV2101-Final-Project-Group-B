using System.Globalization;

namespace MenuMate
{
    // One province or territory and the sales tax a café there charges.
    public class Province
    {
        public string Code { get; set; } = "AB";       // two letters, saved in settings.txt
        public string Name { get; set; } = "Alberta";
        public string TaxName { get; set; } = "GST";   // "GST" or "HST"
        public decimal TaxRate { get; set; } = 0.05m;  // 0.05 means 5%

        // What the dropdown shows, e.g. "Ontario (HST 13%)"
        public override string ToString()
        {
            return Name + " (" + TaxName + " " + FormatPercent(TaxRate) + ")";
        }

        // Turns a rate into text: 0.13 -> "13%", 0.05 -> "5%"
        public static string FormatPercent(decimal rate)
        {
            return (rate * 100).ToString("0.##", CultureInfo.InvariantCulture) + "%";
        }

        // Every province and territory, with its GST or HST rate (Canada Revenue Agency, 2026).
        public static readonly List<Province> All = new List<Province>
        {
            new Province { Code = "AB", Name = "Alberta",                   TaxName = "GST", TaxRate = 0.05m },
            new Province { Code = "BC", Name = "British Columbia",          TaxName = "GST", TaxRate = 0.05m },
            new Province { Code = "MB", Name = "Manitoba",                  TaxName = "GST", TaxRate = 0.05m },
            new Province { Code = "NB", Name = "New Brunswick",             TaxName = "HST", TaxRate = 0.15m },
            new Province { Code = "NL", Name = "Newfoundland and Labrador", TaxName = "HST", TaxRate = 0.15m },
            new Province { Code = "NT", Name = "Northwest Territories",     TaxName = "GST", TaxRate = 0.05m },
            new Province { Code = "NS", Name = "Nova Scotia",               TaxName = "HST", TaxRate = 0.14m },
            new Province { Code = "NU", Name = "Nunavut",                   TaxName = "GST", TaxRate = 0.05m },
            new Province { Code = "ON", Name = "Ontario",                   TaxName = "HST", TaxRate = 0.13m },
            new Province { Code = "PE", Name = "Prince Edward Island",      TaxName = "HST", TaxRate = 0.15m },
            new Province { Code = "QC", Name = "Quebec",                    TaxName = "GST", TaxRate = 0.05m },
            new Province { Code = "SK", Name = "Saskatchewan",              TaxName = "GST", TaxRate = 0.05m },
            new Province { Code = "YT", Name = "Yukon",                     TaxName = "GST", TaxRate = 0.05m }
        };

        // Finds a province by its code. An unknown code gives Alberta (the original 5% GST).
        public static Province Find(string code)
        {
            foreach (Province province in All)
            {
                if (province.Code == code)
                {
                    return province;
                }
            }
            return All[0];
        }
    }
}
