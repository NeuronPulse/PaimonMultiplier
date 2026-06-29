using PaimonMultiplier.SDK.Handlers;

Console.Title = "PaimonMultiplier | SDK Server";

Console.WriteLine(@"                                                             
                            .. .^!7?7!J^                                                            
                         :777!7P?~^...!.                                                            
                        .57^:..75J!:.^^          .........                                          
                         .?~:::^YB!:~?..^~~~~~~~^^~~~~~~~!!!:                                       
                          .7!^^^~P~~55!~~^^^^~~~~!!7JJ7~:^!Y^                                       
                            ~?^:~55?7?577JYY5YJJ?7!7J?777YY:                                        
                          .^~7YJ~!Y!!?57^:...           ...::^~~^.                                  
                        .!!~~!5J!7Y7^.             .....       .^77~.                               
               77~     ~7^~!?7~!!:                      .~^.      .^77^.                            
              !7:!?:  7J!7??Y!.                          5GY?^.      .^77^.                         
   :!7!~!!~~~!7^::7J.  ...~Y:                            5##BBPJ7~^     .^!7!^..                    
    :~!!~^^:^:::~?~     .7?.                            :B###BB##BY^        .^~!7?GJ                
       .^!!~^::77.     ^Y~                             .P########J :~:           !5:                
          .:!7Y!      !7...                           .75PB######!   ^~        .JY.                 
            .::    .^~. ..                     ^:         .:7P###~    .!.  ..:7Y~                   
      ~7777!!Y .7!!^.  .  .                    ?J:            ^P#!     .!: ~5P7:.....~7.            
      .::^~~!? :?    ..  ..      !~            ?:.^^.      :.  .JJ       ~~  .:^~~~~^7P             
                7.  .:   .      ~77            ?.  .^~^.    :.   .        ^7        .5Y             
                .~.^^    .     ^? ^!          .Y!:.   .^!!~::!             ^?      ^P#B~  ^~        
                  7!     :    .Y^..~7 .~.   :^!5~   :^:   .^!7~             ~J   ^YB###Y ?##P.      
                 .7      :    ~~ .^~!7?^!7^:...!!  ?&##P^.    ^.             ^?  J#####P?####7      
                 ~       ..   7.  :J7~.  .:^~~~~^  :YGPJ??:...:7              ~7 .G###BG#####J      
                ^.        ^   ! ..5&&#:  .......       ::^....:5.              Y^ !###B#B####7      
               .~         .:. ~ .!~77:    .. .   .^  ..........P!              .Y :B#BBBGGB#B.      
               ~:           !??!~^:...    : .::..::. ........ .GY               7~~B###BB##B!       
               ?.           ^BJ:.......  ....   ..       ..  :P#5               :55#######BJ.:~!.   
               7~           :P. ......   :.      .         .?B##5               .G######BBBGB##&7   
               .?~.         .P:                  .      .^YB####?....::::....::^5##########B##BJ.   
                 :!!~~^^^:^^^?PY7~^^^^^^^^^^^^^^: ^!!77?YY55YYJJ?????7!!~^^~~~~!!7?JJJYYYYJJ7^.     
                     ...........^~^^^^^:::::::::. ......                                            
                               ...                                   .......                        
                                        ....                       ......                         
                                         ...                ..............                         ");

Console.WriteLine("PaimonMultiplier | SDK Server");

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Trace);

string sdkHost = builder.Configuration["Server:Host"] ?? "127.0.0.1";
int sdkPort = int.Parse(builder.Configuration["Server:SdkPort"] ?? "8888");

builder.WebHost.UseUrls($"http://*:{sdkPort}");

WebApplication app = builder.Build();

RegionHandler regionHandler = new(sdkHost, sdkPort);

app.MapGet("/query_region_list", regionHandler.OnQueryRegionList);
app.MapGet("/query_cur_region", regionHandler.OnQueryCurRegion);

app.MapPost("/account/risky/api/check",                     AuthHandler.OnCaptchaRequest);
app.MapPost("/{product_name}/mdk/shield/api/login",         AuthHandler.OnPasswordLogin);
app.MapPost("/{product_name}/combo/granter/login/v2/login", AuthHandler.OnGranterLogin);
    
await app.RunAsync();
