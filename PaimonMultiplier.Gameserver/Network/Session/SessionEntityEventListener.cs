using PaimonMultiplier.Common.Constants;
using PaimonMultiplier.Gameserver.Game.Entity;
using PaimonMultiplier.Gameserver.Game.Entity.Listener;
using PaimonMultiplier.Protocol;

namespace PaimonMultiplier.Gameserver.Network.Session;
internal class SessionEntityEventListener(NetSession session) : IEntityEventListener
{
    private readonly NetSession _session = session;

    public async ValueTask OnAvatarFightPropChanged(AvatarEntity entity, uint key, float value)
    {
        await _session.NotifyAsync(CmdType.AvatarFightPropUpdateNotify, new AvatarFightPropUpdateNotify
        {
            AvatarGuid = entity.GameAvatar.Guid,
            FightPropMap = {{key, value}}
        });
    }

    public async ValueTask OnEntitySpawned(SceneEntity entity, VisionType visionType)
    {
        await _session.NotifyAsync(CmdType.SceneEntityAppearNotify, new SceneEntityAppearNotify
        {
            AppearType = visionType,
            EntityList = { entity.AsInfo() }
        });
    }
}
