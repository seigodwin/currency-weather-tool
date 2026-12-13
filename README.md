# CurrencyAndWeather

## Submission

- GitHub repository: https://github.com/zhuwaafrica/zhuwa-academy-api
- Working implementation: `CurrencyAndWeather/Program.cs`
- Project target: .NET 10

This console tool calls the public [Open-Meteo forecast API](https://open-meteo.com/)
and displays the current temperature and wind speed for London.

## Setup and usage

1. Install the .NET 10 SDK.
2. Clone the repository and open a terminal in the repository root.
3. Run the application:

```text
dotnet run --project CurrencyAndWeather/CurrencyAndWeather.csproj
```

The machine must have Internet access because the application uses the live
Open-Meteo API. No API key or additional configuration is required.

Expected output includes the current temperature and wind speed. Values change
because they come from a live service.

## Asynchronous programming

`HttpClient.GetAsync` and the response-reading operations are asynchronous because
network I/O can take an unpredictable amount of time. Using `await` lets the
application remain responsive while the request is in progress, without blocking a
thread that could do other work.

The cancellation token supports both `Ctrl+C` and a ten-second timeout. Network
failures, cancellation, timeouts, HTTP errors, and malformed API responses are
handled without an unhandled exception.

Async code is unnecessary for work that is purely local and completes immediately,
such as formatting a few values or writing a short message to the console. It is
also not a performance improvement by itself for CPU-bound calculations; those
should remain synchronous unless they need to be moved to another thread or can be
split into independent operations.

## Architecture and design

This is a small single-project console application. `Program.cs` owns the
application flow: it creates one `HttpClient`, sends the request asynchronously,
parses the JSON response, and writes the result. A cancellation token is shared by
the HTTP request and JSON stream parsing. `Ctrl+C` cancels the operation, and a
ten-second cancellation timeout prevents an indefinitely hanging request.

The implementation uses the Open-Meteo API directly rather than introducing a
service layer because there is only one endpoint and one consumer. HTTP, network,
cancellation, and JSON errors are handled at the application boundary so the
console process exits with a useful message instead of an unhandled exception.

## Testing and verification

The tool was verified with the following command:

```text
dotnet run --project CurrencyAndWeather/CurrencyAndWeather.csproj
```

This is an external API integration, so the smoke test requires network access and
returns live values. There are no automated unit tests in this small submission;
the JSON and HTTP behavior is intentionally exercised against the public service.

## Assumptions and known limitations

- The location is fixed to London using latitude and longitude in the request URL.
- Temperature is reported in the API's default Celsius unit and wind speed in the
  API's default kilometers-per-hour unit.
- The application depends on Open-Meteo availability and a working Internet
  connection.
- The ten-second timeout is a practical console default and is not configurable.
- The program reports errors but does not retry transient failures or cache the
  previous successful response.
