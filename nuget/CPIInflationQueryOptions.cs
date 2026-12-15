using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.CPIInflation
{
    /// <summary>
    /// Query options for the CPI Inflation API
    /// </summary>
    public class CPIInflationQueryOptions
    {
        /// <summary>
        /// Optional date in YYYY-MM format for historical lookup. Omit for current data.
        /// </summary>
        [JsonProperty("date")]
        public string Date { get; set; }

        /// <summary>
        /// Optional category filter: all, core (all items less food and energy), food, foodHome, foodAway, housing, shelter, rent, energy, gasoline, electricity, apparel, transportation, medical, recreation, education. category=all also returns the figures under categories.all, which every plan can read
        /// </summary>
        [JsonProperty("category")]
        public string Category { get; set; }
    }
}
