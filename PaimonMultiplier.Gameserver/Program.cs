using PaimonMultiplier.Common.Data;
using PaimonMultiplier.Common.Data.Binout;
using PaimonMultiplier.Common.Data.Excel;
using PaimonMultiplier.Common.Data.Provider;
using PaimonMultiplier.Gameserver;
using PaimonMultiplier.Gameserver.Controllers.Dispatching;
using PaimonMultiplier.Gameserver.Game;
using PaimonMultiplier.Gameserver.Game.Entity;
using PaimonMultiplier.Gameserver.Game.Entity.Factory;
using PaimonMultiplier.Gameserver.Game.Entity.Listener;
using PaimonMultiplier.Gameserver.Game.Scene;
using PaimonMultiplier.Gameserver.Network;
using PaimonMultiplier.Gameserver.Network.Kcp;
using PaimonMultiplier.Gameserver.Network.Session;
using PaimonMultiplier.Gameserver.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

Console.Title = "PaimonMultiplier 4.3.50 - Game Server";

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

Console.WriteLine("PaimonMultiplier 4.3.50 - Game Server");

HostApplicationBuilder builder = Host.CreateApplicationBuilder();
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Trace);

builder.Services.Configure<GatewayOptions>(builder.Configuration.GetSection(GatewayOptions.Section));

// Resources
builder.Services.UseLocalAssets();
builder.Services.AddSingleton<DataHelper>();
builder.Services.AddSingleton<ExcelTableCollection>();
builder.Services.AddSingleton<BinDataCollection>();

// Game Logic
builder.Services.AddScoped<Player>();
builder.Services.AddScoped<SceneManager>();
builder.Services.AddScoped<EntityManager>();
builder.Services.AddScoped<EntityFactory>();
builder.Services.AddScoped<ClientActionManager>();

// Logic Listeners
builder.Services.AddScoped<IEntityEventListener, SessionEntityEventListener>();

// Network
builder.Services.AddScoped<NetCommandDispatcher>();
builder.Services.AddScoped<NetSession, KcpSession>();
builder.Services.AddSingleton<IGateway, KcpGateway>();
builder.Services.AddSingleton<NetSessionManager>();

builder.Services.AddHostedService<GameServer>();

await builder.Build().RunAsync();
