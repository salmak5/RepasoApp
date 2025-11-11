using System.Text.Json.Serialization;

namespace RepasoApp.Models;

public class ProductModel
{
    //[JsonPropertyName("id")]
    //public string Id { get; set; }
    
    [JsonPropertyName("ref")]
    public string Ref { get; set; }
    [JsonPropertyName("color")]
    public string Color { get; set; }
    [JsonPropertyName("peso")]
    public decimal Peso { get; set; }
    [JsonPropertyName("diametro")]
    public decimal Diametro { get; set; }
    
}