using PaimonMultiplier.Common.Constants;
using PaimonMultiplier.Common.Data.Binout;
using PaimonMultiplier.Common.Data.Binout.Ability;
using PaimonMultiplier.Common.Extensions;

namespace PaimonMultiplier.Gameserver.Helpers;

internal static class AbilityHelper
{
    public static AbilityControlBlock BuildAbilityControlBlock(BinDataCollection binData, uint avatarId)
    {
        AbilityControlBlock block = new();
        AvatarConfig avatarConfig = binData.GetAvatarConfig(avatarId);

        uint defaultOverrideHash = "Default".GetStableHash();
        foreach (string abilityName in AvatarConstants.CommonAbilities)
        {
            block.AbilityEmbryoList.Add(new AbilityEmbryo
            {
                AbilityId = (uint)(block.AbilityEmbryoList.Count + 1),
                AbilityNameHash = abilityName.GetStableHash(),
                AbilityOverrideNameHash = defaultOverrideHash
            });
        }

        foreach (AbilityData ability in avatarConfig.Abilities)
        {
            block.AbilityEmbryoList.Add(new AbilityEmbryo
            {
                AbilityId = (uint)(block.AbilityEmbryoList.Count + 1),
                AbilityNameHash = ability.AbilityName.GetStableHash(),
                AbilityOverrideNameHash = ability.GetAbilityOverride().GetStableHash()
            });
        }

        return block;
    }
}
