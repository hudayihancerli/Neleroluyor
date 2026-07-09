using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using NelerOluyor.Backend.Infrastructure.Interfaces;

namespace NelerOluyor.Backend.Infrastructure.Endpoints;

public abstract class EndpointBase : IEndpoint
{
    public abstract string RoutePrefix { get; }
    public virtual string[]? Tags => null;

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(RoutePrefix);
        
        if (Tags != null && Tags.Length > 0)
        {
            group.WithTags(Tags);
        }

        Configure(group);
    }

    public abstract void Configure(RouteGroupBuilder group);
}
