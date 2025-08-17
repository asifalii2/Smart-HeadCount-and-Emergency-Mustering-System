using FypProject.Database.Tables;
using FypProject.Hubs;
using FypProject.Models;
using FypProject.Repositories.IRepository;
using FypProject.Utility.ApplicationProgrammingInterface;
using Microsoft.AspNetCore.SignalR;

namespace FypProject.API
{
    //public class FireDetectionEndpoints
    //{
    //    public static void MapFireDetectionEndpoints(this IEndpointRouteBuilder endpoints)
    //    {
    //        var group = endpoints.MapGroup("/api/firedetection")
    //            .WithTags("Fire Detection")
    //            .WithOpenApi();

    //        group.MapPost("/firebreakoutalert", FireBreakoutAlert)
    //            .WithName("FireBreakoutAlert")
    //            .WithSummary("Handle fire breakout alert")
    //            .WithDescription("Processes fire breakout alerts and notifies connected clients");

    //        group.MapPost("/emergencylevel", EmergencyLevel)
    //            .WithName("EmergencyLevel")
    //            .WithSummary("Set emergency level")
    //            .WithDescription("Sets the emergency level based on fire intensity");
    //    }

    //    private static async Task<IResult> FireBreakoutAlert(
    //    FireBreakOut breakOut,
    //    IHubContext<FaceTerminalHub> hubContext,
    //    IEmergencySystemSetup emergencySystem,
    //    IBuildingAreaSetup buildingArea)
    //    {
    //        var obj = new Protocol
    //        {
    //            startingTime = DateTime.UtcNow,
    //            ProtocolName = breakOut.breakoutPlace + "- Protocol",
    //            BuildingAreaId = breakOut.breakoutID
    //        };

    //        emergencySystem.StartProtocol(obj);

    //        var areaDTO = new BuildingAreaDTO
    //        {
    //            life = false,
    //            BuildingAreaId = breakOut.breakoutID
    //        };

    //        buildingArea.EditBuildingArea(areaDTO);

    //        await hubContext.Clients.All.SendAsync("FireBreakOutTest", breakOut);

    //        return Results.Ok(breakOut);
    //    }

    //    private static async Task<IResult> EmergencyLevel(
    //    FireBreakOut entityLevel,
    //    IHubContext<FaceTerminalHub> hubContext)
    //    {
    //        entityLevel.flameIntensity = 0;

    //        if (entityLevel != null && entityLevel.fireLevel != 0)
    //        {
    //            entityLevel.flameIntensity = entityLevel.fireLevel switch
    //            {
    //                1 => 33,
    //                2 => 66,
    //                _ => 99
    //            };
    //        }

    //        await hubContext.Clients.All.SendAsync("FireLevel", entityLevel);
    //        await hubContext.Clients.All.SendAsync("SmokeLevel", entityLevel);

    //        return Results.Ok(entityLevel);
    //    }
    //}

    //public class ValidationFilter<T> : IEndpointFilter where T : class
    //{
    //    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    //    {
    //        var argument = context.Arguments.OfType<T>().FirstOrDefault();

    //        if (argument is null)
    //        {
    //            return Results.BadRequest("Request body is required");
    //        }

    //        // Add your validation logic here
    //        if (argument is FireBreakOut fireBreakOut)
    //        {
    //            if (string.IsNullOrEmpty(fireBreakOut.breakoutPlace))
    //            {
    //                return Results.BadRequest("Breakout place is required");
    //            }

    //            if (fireBreakOut.breakoutID <= 0)
    //            {
    //                return Results.BadRequest("Valid breakout ID is required");
    //            }
    //        }

    //        return await next(context);
    //    }
    //}

}
