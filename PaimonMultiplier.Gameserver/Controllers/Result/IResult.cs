using System.Diagnostics.CodeAnalysis;
using PaimonMultiplier.Gameserver.Network;

namespace PaimonMultiplier.Gameserver.Controllers.Result;
internal interface IResult
{
    bool NextPacket([MaybeNullWhen(false)] out NetPacket packet);
}
