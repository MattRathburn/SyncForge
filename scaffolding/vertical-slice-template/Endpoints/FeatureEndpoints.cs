using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace SyncForge.Features.FeatureName.Endpoints;

public static class FeatureEndpoints
{
    public static void MapFeatureEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/feature/{id}", () => Results.Ok())
            .WithName("GetFeature");

        routes.MapPost("/feature", () => Results.Created("/feature/1", null))
            .WithName("CreateFeature");
    }
}
