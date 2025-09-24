using System.Text.Json.Serialization;
using AkkaCrypto.App.Models.Base;

namespace AkkaCrypto.App.Models;

public class InstrumentMessage : BaseChannelMessage<InstrumentData>
{
}

public class InstrumentData
{
    [JsonPropertyName("assets")]
    public List<Asset> Assets { get; set; } = new();

    [JsonPropertyName("pairs")]
    public List<TradingPair> Pairs { get; set; } = new();
}

public class Asset : IStatusModel
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("precision")]
    public int Precision { get; set; }

    [JsonPropertyName("precision_display")]
    public int PrecisionDisplay { get; set; }

    [JsonPropertyName("borrowable")]
    public bool Borrowable { get; set; }

    [JsonPropertyName("collateral_value")]
    public decimal CollateralValue { get; set; }

    [JsonPropertyName("class")]
    public string Class { get; set; } = string.Empty;

    [JsonPropertyName("margin_rate")]
    public decimal MarginRate { get; set; }
}

public class TradingPair : IStatusModel
{
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;

    [JsonPropertyName("base")]
    public string Base { get; set; } = string.Empty;

    [JsonPropertyName("quote")]
    public string Quote { get; set; } = string.Empty;

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("qty_precision")]
    public int QtyPrecision { get; set; }

    [JsonPropertyName("qty_increment")]
    public decimal QtyIncrement { get; set; }

    [JsonPropertyName("price_precision")]
    public int PricePrecision { get; set; }

    [JsonPropertyName("cost_precision")]
    public int CostPrecision { get; set; }

    [JsonPropertyName("marginable")]
    public bool Marginable { get; set; }
}