using PaimonMultiplier.Gameserver.Controllers.Attributes;
using PaimonMultiplier.Gameserver.Controllers.Result;
using PaimonMultiplier.Gameserver.Game;
using PaimonMultiplier.Gameserver.Game.Scene;
using PaimonMultiplier.Protocol;

namespace PaimonMultiplier.Gameserver.Controllers;

[NetController]
internal class MultiplayerController : ControllerBase
{
    // CmdType.GetWorldMpInfoReq / GetPlayerMpModeAvailabilityReq
    // are not available in the 4.3.50 protocol.
    // Uncomment when upgrading to a newer game version.
}
