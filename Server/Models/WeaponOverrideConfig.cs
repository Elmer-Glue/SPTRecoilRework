using System.Text.Json;
using System.Text.Json.Serialization;

namespace SPTRecoilReworkServerMod.Models
{
    public class WeaponOverrideConfig
    {
        [JsonPropertyName("weaponId")]
        public string? WeaponId { get; set; }
        
        [JsonPropertyName("weaponIds")]
        public List<string>? WeaponIds { get; set; }
        
        [JsonPropertyName("overrideProperties")]
        public required JsonElement OverrideProperties { get; set; }
    }
}
