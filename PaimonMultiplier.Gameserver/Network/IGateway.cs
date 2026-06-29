namespace PaimonMultiplier.Gameserver.Network;
internal interface IGateway
{
    Task Start();
    Task Stop();
}
