using PaimonMultiplier.Common.Data.Binout;
using PaimonMultiplier.Gameserver.Controllers;
using PaimonMultiplier.Gameserver.Game.Avatar;
using PaimonMultiplier.Gameserver.Helpers;
using PaimonMultiplier.Protocol;

namespace PaimonMultiplier.Gameserver.Game.Entity;
internal class AvatarEntity : SceneEntity
{
    public override ProtEntityType EntityType => ProtEntityType.Avatar;

    public uint Uid { get; }
    public uint WeaponEntityId { get; }
    public GameAvatar GameAvatar { get; }

    public AvatarEntity(GameAvatar gameAvatar, uint uid, uint entityId, uint weaponEntityId) : base(entityId)
    {
        Uid = uid;
        WeaponEntityId = ((uint)ProtEntityType.Weapon << 24) + weaponEntityId; // temporary solution, need real weapon entity object.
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

        info.Avatar = new()
        {
            Uid = Uid,
            AvatarId = GameAvatar.AvatarId,
            Guid = GameAvatar.Guid,
            PeerId = 1,
            EquipIdList = { GameAvatar.WeaponId },
            SkillDepotId = GameAvatar.SkillDepotId,
            Weapon = new SceneWeaponInfo
            {
                EntityId = WeaponEntityId,
                GadgetId = 50000000 + GameAvatar.WeaponId,
                ItemId = GameAvatar.WeaponId,
                Guid = GameAvatar.WeaponGuid,
                Level = 1,
                PromoteLevel = 0,
                AbilityInfo = new()
            },
            CoreProudSkillLevel = 0,
            InherentProudSkillList = { 832301 },
            SkillLevelMap =
            {
                { 10832, 1 },
                { 10835, 1 },
                { 10831, 1 }
            },
            ProudSkillExtraLevelMap =
            {
                { 8331, 0 },
                { 8332, 0 },
                { 8339, 0 }
            },
            TeamResonanceList = { 10301 },
            WearingFlycloakId = GameAvatar.WearingFlycloakId,
            BornTime = GameAvatar.BornTime,
            CostumeId = 0,
            AnimHash = 0
        };

        return info;
    }
}
