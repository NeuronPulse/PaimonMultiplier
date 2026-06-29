using System.Text.Json.Serialization;
using PaimonMultiplier.Common.Data.Binout.Ability;

namespace PaimonMultiplier.Common.Data.Binout;
public class AvatarConfig
{
    [JsonPropertyName("abilities")]
    public List<AbilityData> Abilities { get; set; }

    public AvatarConfig()
    {
        Abilities = new();
    }
}
