using System.Text.Json;
using PaimonMultiplier.SDK.Models;

namespace PaimonMultiplier.SDK.Handlers;

public static class AuthHandler
{
    public static IResult OnPasswordLogin()
    {
        // TODO: account system

        ShieldApiAuthResponse response = new()
        {
            Data = new()
            {
                Account = new()
                {
                    AreaCode = "**",
                    Country = "RU",
                    Email = "PaimonMultiplier",
                    IsEmailVerify = "1",
                    Token = "mostsecuretokenever",
                    Uid = "1337"
                }
            }
        };

        return JsonStringResult(JsonSerializer.Serialize(response));
    }

    public static async Task<IResult> OnGranterLogin(HttpRequest httpRequest)
    {
        GranterLoginRequest? request = await httpRequest.ReadFromJsonAsync<GranterLoginRequest>();
        if (request is null) return Results.BadRequest();

        GranterLoginRequest.RequestData? data = JsonSerializer.Deserialize<GranterLoginRequest.RequestData>(request.Data);
        if (data is null) return Results.BadRequest();

        var response = new
        {
            retcode = 0,
            message = "OK",
            data = new
            {
                combo_id = 1,
                open_id = data.OpenId,
                combo_token = data.Token,
                data = "{\"guest\":false}",
                heartbeat = false,
                account_type = 1,
                fatigue_remind = (string?)null
            }
        };

        return JsonStringResult(JsonSerializer.Serialize(response));
    }

    public static IResult OnCaptchaRequest() =>
        JsonStringResult("""{"data":{"id":"06611ed14c3131a676b19c0d34c0644b","action":"ACTION_NONE","geetest":null},"message":"OK","retcode":0}""");

    private static IResult JsonStringResult(string jsonString) =>
        TypedResults.Text(jsonString, "application/json");
}
