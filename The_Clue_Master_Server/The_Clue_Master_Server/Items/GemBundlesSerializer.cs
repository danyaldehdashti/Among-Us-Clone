

namespace QuickType.GemBundles
{
    using System;
    using System.Collections.Generic;

    using System.Globalization;
    using MongoDB.Driver;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    public partial class GemBundles
    {
        [JsonProperty("Items")]
        public List<GemBundle> Items { get; set; }
    }

    public partial class GemBundle : IPurchasableWithGold
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("gemsObtained")]
        public long GemsObtained { get; set; }

        [JsonProperty("goldPrice")]
        public long GoldPrice { get; set; }

        [JsonProperty("id")]
        public long Id { get; set; }

        public string GetItemName() => Name;
        

        public int GetPriceWithGold() => (int)GoldPrice;
    }

    public partial class GemBundles
    {
        public static GemBundles FromJson(string json) => JsonConvert.DeserializeObject<GemBundles>(json, Converter.Settings);
    }

    public static class Serialize
    {
        public static string ToJson(this GemBundles self) => JsonConvert.SerializeObject(self, Converter.Settings);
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