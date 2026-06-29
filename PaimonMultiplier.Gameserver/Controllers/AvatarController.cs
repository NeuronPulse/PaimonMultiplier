using PaimonMultiplier.Gameserver.Controllers.Attributes;
using PaimonMultiplier.Gameserver.Controllers.Result;
using PaimonMultiplier.Gameserver.Game.Scene;
using PaimonMultiplier.Gameserver.Network.Session;
using PaimonMultiplier.Protocol;

namespace PaimonMultiplier.Gameserver.Controllers;

[NetController]
internal class AvatarController : ControllerBase
{
    [NetCommand(CmdType.ChangeAvatarReq)]
    public async ValueTask<IResult> OnChangeAvatarReq(SceneManager sceneManager)
    {
        ChangeAvatarReq request = Packet!.DecodeBody<ChangeAvatarReq>();

        await sceneManager.ReplaceCurrentAvatarAsync(request.Guid);

        return Response(CmdType.ChangeAvatarRsp, new ChangeAvatarRsp
        {
            CurGuid = request.Guid
        });
    }

    [NetCommand(CmdType.SetUpAvatarTeamReq)]
    public async ValueTask<IResult> OnSetUpAvatarTeamReq(NetSession session, SceneManager sceneManager)
    {
        SetUpAvatarTeamReq request = Packet!.DecodeBody<SetUpAvatarTeamReq>();

        AvatarTeam newTeam = new();
        newTeam.AvatarGuidList.AddRange(request.AvatarTeamGuidList);
        await session.NotifyAsync(CmdType.AvatarTeamUpdateNotify, new AvatarTeamUpdateNotify
        {
            AvatarTeamMap = { { request.TeamId, newTeam } }
        });

        await sceneManager.ChangeTeamAvatarsAsync(request.AvatarTeamGuidList.ToArray());

        SetUpAvatarTeamRsp response = new()
        {
            CurAvatarGuid = request.CurAvatarGuid,
            TeamId = request.TeamId,
        };
        response.AvatarTeamGuidList.AddRange(request.AvatarTeamGuidList);

        return Response(CmdType.SetUpAvatarTeamRsp, response);
    }
}
