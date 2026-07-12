using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Mvc;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Backend.Infrastructure;
using NelerOluyor.Shared.Models;
using System;

namespace NelerOluyor.Backend.Features.Auth.GenerateUsername;

public class GenerateUsernameEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/auth/generate-username", HandleAsync)
           .RequireRateLimiting("AuthLimit")
           .AllowAnonymous()
           .WithTags("Authentication")
           .WithName("GenerateUsername")
           .WithSummary("Rastgele bir kullanıcı adı üretir")
           .Produces<HypermediaWrapper<object>>(StatusCodes.Status200OK);
    }

    private IResult HandleAsync(
        [FromServices] IResponseHelper responseHelper,
        HttpContext context, 
        LinkGenerator linkGenerator)
    {
        var random = new Random();
        var username = $"user_{random.Next(10000, 99999)}";
        
        var resource = new HypermediaWrapper<object>(new { Username = username, Message = "Username generated." });
        resource.Links.Add(new LinkResource("self", linkGenerator.GetPathByName(context, "GenerateUsername")!, "GET"));
        resource.Links.Add(new LinkResource("register", linkGenerator.GetPathByName(context, "Register")!, "POST"));
        
        return responseHelper.Success(resource);
    }
}
