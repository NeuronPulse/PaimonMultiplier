using PaimonMultiplier.Common.Data.Binout;
using PaimonMultiplier.Common.Data.Excel;
using PaimonMultiplier.Gameserver.Network;
using Microsoft.Extensions.Hosting;

namespace PaimonMultiplier.Gameserver;
internal class GameServer : IHostedService
{
    private readonly IGateway _gateway;

    public GameServer(IGateway gateway, ExcelTableCollection excelTables, BinDataCollection binDataCollection)
    {
        // Force eager initialization of data collections before starting the server
        _ = excelTables;
        _ = binDataCollection;

        _gateway = gateway;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await _gateway.Start();
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        await _gateway.Stop();
    }
}
