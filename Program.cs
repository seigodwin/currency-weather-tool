using System.Net.Http;
using System.Text.Json;

const string weatherUrl =
    "https://api.open-meteo.com/v1/forecast?latitude=51.5074&longitude=-0.1278" +
    "&current=temperature_2m,wind_speed_10m&timezone=auto";

using var httpClient = new HttpClient
{
    Timeout = Timeout.InfiniteTimeSpan
};

using var cancellationSource = new CancellationTokenSource(TimeSpan.FromSeconds(10));
Console.CancelKeyPress += (_, eventArgs) =>
{
    eventArgs.Cancel = true;
    cancellationSource.Cancel();
    Console.WriteLine("Cancellation requested. Finishing the current operation...");
};

try
{
    Console.WriteLine("Loading the current weather for London...");

    using HttpResponseMessage response = await httpClient.GetAsync(weatherUrl, cancellationSource.Token);
    response.EnsureSuccessStatusCode();

    await using Stream responseStream = await response.Content.ReadAsStreamAsync(cancellationSource.Token);
    using JsonDocument document = await JsonDocument.ParseAsync(responseStream, cancellationToken: cancellationSource.Token);
    JsonElement current = document.RootElement.GetProperty("current");

    double temperature = current.GetProperty("temperature_2m").GetDouble();
    double windSpeed = current.GetProperty("wind_speed_10m").GetDouble();
    string temperatureUnit = document.RootElement.GetProperty("current_units").GetProperty("temperature_2m").GetString() ?? "°C";
    string windSpeedUnit = document.RootElement.GetProperty("current_units").GetProperty("wind_speed_10m").GetString() ?? "km/h";

    Console.WriteLine($"Temperature: {temperature} {temperatureUnit}");
    Console.WriteLine($"Wind speed: {windSpeed} {windSpeedUnit}");
}
catch (OperationCanceledException) when (cancellationSource.IsCancellationRequested)
{
    Console.WriteLine("The request was cancelled or timed out.");
}
catch (HttpRequestException exception)
{
    Console.Error.WriteLine($"The weather service could not be reached: {exception.Message}");
}
catch (JsonException exception)
{
    Console.Error.WriteLine($"The weather service returned an unexpected response: {exception.Message}");
}
