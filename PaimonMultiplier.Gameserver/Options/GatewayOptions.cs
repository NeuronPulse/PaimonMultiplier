using System.Net;

namespace PaimonMultiplier.Gameserver.Options;
internal record GatewayOptions
{
    public const string Section = "Gateway";

    public string Host { get; set; } = "0.0.0.0";
    public int Port { get; set; } = 22101;

    public IPEndPoint EndPoint => new(IPAddress.Parse(Host), Port);
}
