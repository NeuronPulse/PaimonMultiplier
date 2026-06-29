using System.Text.Json;
using PaimonMultiplier.Common.Security;
using PaimonMultiplier.Protocol;
using Google.Protobuf;

namespace PaimonMultiplier.SDK.Handlers;

public class RegionHandler
{
    private const string CLIENT_CUSTOM_CONFIG = "{\"sdkenv\":\"2\",\"checkdevice\":\"false\",\"loadPatch\":\"false\",\"showexception\":\"false\",\"regionConfig\":\"pm|fk|add\",\"downloadMode\":\"0\"}";

    private readonly string _queryRegionListRsp;
    private readonly string _queryCurRegionRsp;

    public RegionHandler(string host, int sdkPort)
    {
        _queryRegionListRsp = BuildQueryRegionListResponse(host, sdkPort);
        _queryCurRegionRsp = BuildQueryCurrentRegionResponse(host);
    }

    public IResult OnQueryRegionList() => TypedResults.Text(_queryRegionListRsp, "text/plain");
    public IResult OnQueryCurRegion() => TypedResults.Text(_queryCurRegionRsp, "application/json");

    private static string BuildQueryCurrentRegionResponse(string host) => $"{{\"ip\":\"{host}\"}}";

    private static string BuildQueryRegionListResponse(string host, int sdkPort)
    {
        byte[] clientCustomConfigEncrypted = MhySecurity.Xor(CLIENT_CUSTOM_CONFIG, MhySecurity.InitialKey);

        QueryRegionListHttpRsp rsp = new()
        {
            ClientCustomConfigEncrypted = ByteString.CopyFrom(clientCustomConfigEncrypted),
            ClientSecretKey = ByteString.CopyFrom(MhySecurity.InitialKeyEc2b),
            EnableLoginPc = true,
            RegionList =
            {
                new RegionSimpleInfo
                {
                    Type = "DEV_PUBLIC",
                    DispatchUrl = $"http://{host}:{sdkPort}/query_cur_region",
                    Name = "os_russia",
                    Title = "PaimonMultiplier"
                }
            },
            Retcode = 0
        };

        return Convert.ToBase64String(rsp.ToByteArray());
    }
}
