using Mvc2.Api.Core;

public class GetWeather : IRequest<string>
{
    public string City { get; set; } = default!;
}

public class GetWeatherHandler : IRequestHandler<GetWeather, string>
{
    public Task<string> Handle(GetWeather request, CancellationToken ct)
    {
        return Task.FromResult($"Weather for {request.City}");
    }
}
