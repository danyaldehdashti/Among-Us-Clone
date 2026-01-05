
namespace QuickType.Sets
{
    using System;
    using System.Collections.Generic;

    using System.Globalization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    public partial class Sets
    {
        [JsonProperty("Items")]
        public List<Set> Items { get; set; }
    }

    public partial class Set : IPurchasableWithGold
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("goldPrice")]
        public long GoldPrice { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("id")]
        public long Id { get; set; }
        public string GetItemName() => Name;
        public int GetPriceWithGold() => (int)GoldPrice;
    }

    public partial class Sets
    {
        public static Sets FromJson(string json) => JsonConvert.DeserializeObject<Sets>(json, Converter.Settings);
    }

    public static class Serialize
    {
        public static string ToJson(this Sets self) => JsonConvert.SerializeObject(self, Converter.Settings);
    }

    internal static class Converter
    {
        public static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            MetadataPropertyHandling = MetadataPropertyHandling.Ignore,
            DateParseHandling = DateParseHandling.None,
            Converters =
            {
                new IsoDateTimeConverter { DateTimeStyles = DateTimeStyles.AssumeUniversal }
            },
        };
    }
}
