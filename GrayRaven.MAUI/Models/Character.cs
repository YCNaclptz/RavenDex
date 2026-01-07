using Newtonsoft.Json;

namespace GrayRaven.MAUI.Models
{
    public class Character
    {
        [JsonProperty("name")]
        public string Name { get; set; } = string.Empty;

        [JsonProperty("title")]
        public string Title { get; set; } = string.Empty;

        [JsonProperty("rank")]
        public string Rank { get; set; } = string.Empty;

        [JsonProperty("class")]
        public string Class { get; set; } = string.Empty;

        [JsonProperty("element")]
        public string Element { get; set; } = string.Empty;

        [JsonProperty("weapon")]
        public string Weapon { get; set; } = string.Empty;

        [JsonProperty("signature")]
        public string Signature { get; set; } = string.Empty;

        [JsonProperty("faction")]
        public string Faction { get; set; } = string.Empty;

        [JsonProperty("gift")]
        public string Gift { get; set; } = string.Empty;

        [JsonProperty("serviceTime")]
        public string ServiceTime { get; set; } = string.Empty;

        [JsonProperty("mentalAge")]
        public string MentalAge { get; set; } = string.Empty;

        [JsonProperty("activationDate")]
        public string ActivationDate { get; set; } = string.Empty;

        [JsonProperty("height")]
        public string Height { get; set; } = string.Empty;

        [JsonProperty("weight")]
        public string Weight { get; set; } = string.Empty;

        [JsonProperty("vitalFluidType")]
        public string VitalFluidType { get; set; } = string.Empty;
    }
}
