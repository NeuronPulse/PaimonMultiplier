using PaimonMultiplier.Gameserver.Game.Avatar;

namespace PaimonMultiplier.Gameserver.Game.Entity.Factory;
internal class EntityFactory
{
    private uint _entityIdSeed;

    public AvatarEntity CreateAvatar(GameAvatar gameAvatar, uint belongUid)
    {
        return new(gameAvatar, belongUid, ++_entityIdSeed, ++_entityIdSeed);
    }

    public DisguisedMonsterEntity CreateDisguisedMonster(GameAvatar gameAvatar, uint belongUid)
    {
        return new(gameAvatar, belongUid, ++_entityIdSeed, ++_entityIdSeed);
    }
}
