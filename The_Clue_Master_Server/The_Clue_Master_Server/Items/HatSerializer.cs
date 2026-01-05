
namespace QuickType.Hats

{
    using System;
    using System.Collections.Generic;

    using System.Globalization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    public partial class Hats
    {
        [JsonProperty("Items")]
        public List<Hat> Items { get; set; }
    }

    public partial class Hat : IPurchasableWithGold
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("goldPrice")]
        public long GoldPrice { get; set; }

        [JsonProperty("type")]
        public TypeEnum Type { get; set; }
        
        [JsonProperty("id")]
        public long Id { get; set; }
        public string GetItemName() => Name;
        public int GetPriceWithGold() => (int)GoldPrice;
    }

    public enum TypeEnum { Hat };

    public partial class Hats
    {
        public static Hats FromJson(string json) => JsonConvert.DeserializeObject<Hats>(json, Converter.Settings);
    }

    public static class Serialize
    {
        public static string ToJson(this Hats self) => JsonConvert.SerializeObject(self, Converter.Settings);
    }

    internal static class Converter
    {
        public static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            MetadataPropertyHandling = MetadataPropertyHandling.Ignore,
            DateParseHandling = DateParseHandling.None,
            Converters =
            {
                TypeEnumConverter.Singleton,
                new IsoDateTimeConverter { DateTimeStyles = DateTimeStyles.AssumeUniversal }
            },
        };
    }

    internal class TypeEnumConverter : JsonConverter
    {
        public override bool CanConvert(Type t) => t == typeof(TypeEnum) || t == typeof(TypeEnum?);

        public override object ReadJson(JsonReader reader, Type t, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;
            var value = serializer.Deserialize<string>(reader);
            if (value == "Hat")
            {
                return TypeEnum.Hat;
            }
            throw new Exception("Cannot unmarshal type TypeEnum");
        }

        public override void WriteJson(JsonWriter writer, object untypedValue, JsonSerializer serializer)
        {
            if (untypedValue == null)
            {
                serializer.Serialize(writer, null);
                return;
            }
            var value = (TypeEnum)untypedValue;
            if (value == TypeEnum.Hat)
            {
                serializer.Serialize(writer, "Hat");
                return;
            }
            throw new Exception("Cannot marshal type TypeEnum");
        }

        public static readonly TypeEnumConverter Singleton = new TypeEnumConverter();
    }
}
