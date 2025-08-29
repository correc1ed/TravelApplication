using TravelApplication.Application.Features.Carts.Requests;
using TravelApplication.Application.Features.Carts.Responses;
using TravelApplication.Application.Features.Common;
using TravelApplication.Application.Interfaces.Services;

namespace TravelApplication.Infrastructure.Services;

public class PlaceService : IPlaceService
{
    public ExecutionResult DeletePlaceByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public ExecutionResult<GetPlaceResponse> GetPlaceByAddressAsync(string address)
    {
        throw new NotImplementedException();
    }

    public ExecutionResult<GetPlaceResponse> GetPlaceByCoordinateAsync(GetPlaceByCoordinateRequest coordinate)
    {
        throw new NotImplementedException();
    }

    public ExecutionResult<GetPlaceResponse> GetPlaceByNameAsync(string name)
    {
        throw new NotImplementedException();
    }

    public ExecutionResult PostCreatePlaceAsync(PostPlaceRequest request)
    {
        throw new NotImplementedException();
    }

    public ExecutionResult PutPlaceByIdAsync(Guid id, PutPlaceRequest request)
    {
        throw new NotImplementedException();
    }
}
