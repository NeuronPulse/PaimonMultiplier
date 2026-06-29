using PaimonMultiplier.Common.Data.Binout;
using PaimonMultiplier.Gameserver.Game.Avatar;
using PaimonMultiplier.Gameserver.Helpers;
using PaimonMultiplier.Protocol;

namespace PaimonMultiplier.Gameserver.Game.Entity;

internal class DisguisedMonsterEntity : SceneEntity
{
    public override ProtEntityType EntityType => ProtEntityType.Monster;

    public uint Uid { get; }
    public uint WeaponEntityId { get; }
    public GameAvatar GameAvatar { get; }

    public DisguisedMonsterEntity(GameAvatar gameAvatar, uint uid, uint entityId, uint weaponEntityId)
        : base(entityId)
    {
        Uid = uid;
        WeaponEntityId = ((uint)ProtEntityType.Weapon << 24) + weaponEntityId;
        GameAvatar = gameAvatar;
        Properties = gameAvatar.Properties;
        FightProperties = gameAvatar.FightProperties;
    }

    public AbilityControlBlock BuildAbilityControlBlock(BinDataCollection binData)
    {
        return AbilityHelper.BuildAbilityControlBlock(binData, GameAvatar.AvatarId);
    }

    public override SceneEntityInfo AsInfo()
    {
        SceneEntityInfo info = base.AsInfo();

        info.Monster = new SceneMonsterInfo
        {
            MonsterId = 210101001,
            ConfigId = 1,
            AuthorityPeerId = Uid,
            EntityDisguiseInfo = new EntityDisguiseInfo
            {
                AvatarId = GameAvatar.AvatarId,
                CostumeId = 0,
                FlycloakId = GameAvatar.WearingFlycloakId,
                SkillDepotId = GameAvatar.SkillDepotId,
                WeaponId = GameAvatar.WeaponId,
                WeaponCostumeId = 0
            }
        };

        return info;
    }
}