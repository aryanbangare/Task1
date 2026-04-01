using Microsoft.AspNetCore.Http.HttpResults;

using Task1.core.Dtos;
using Task1.core.Request;
using Task1.service.Service;
namespace Task1.Endpoint
{
    public static class StateEndpoint
    {
        public static IEndpointRouteBuilder MapStateGroup(this IEndpointRouteBuilder endpoints)
        {

            return endpoints
                .MapGroup("states");
        }
        public static IEndpointRouteBuilder MapStateEndpoint(this IEndpointRouteBuilder endpoint)
        {
            ArgumentNullException.ThrowIfNull(endpoint);
            IEndpointRouteBuilder StateGroup = StateEndpoint.MapStateGroup(endpoint);
            StateGroup.MapGet("", GetState);
            StateGroup.MapPost("", StateRequest);
            return endpoint;

        }
        private static Ok<IEnumerable<StateDto>> GetState(StateService StateService)
        {
            IEnumerable<StateDto> states = StateService.GetStateList();
            return TypedResults.Ok(states);
        }
        private static IResult StateRequest(StateService StateService, List<StateRequest> request)
        {
            var result = StateService.SaveState(request);
            return result is not null
                ? TypedResults.Ok(result)
                : TypedResults.BadRequest("Failed to create State.");

        }  
    }
}
