using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace PrintFlow.Representation.Services;

internal static class ApiResponses
{
    private static async Task<List<string>> ReadDetailsAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        List<string> details = [];
        try
        {
            await using Stream stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using JsonDocument document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
            JsonElement root = document.RootElement;
            if(root.TryGetProperty("errors", out JsonElement errors))
            {
                foreach(JsonProperty field in errors.EnumerateObject())
                {
                    details.AddRange(field.Value.EnumerateArray().Select(static message => message.GetString() ?? ""));
                }
            }
            else if(root.TryGetProperty("detail", out JsonElement detail))
            {
                details.Add(detail.GetString() ?? "");
            }
        }
        catch(JsonException)
        {
            //Not a ProblemDetails body: the status message is enough.
        }
        catch(InvalidOperationException)
        {
            //Unexpected JSON shape: the status message is enough.
        }
        return details;
    }

    public static async Task<T> ReadAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        await EnsureSuccessAsync(response, cancellationToken);
        return await response.Content.ReadFromJsonAsync<T>(ApiJson.Options, cancellationToken) ?? throw new ApiRequestException(
            message: "Сервер повернув порожню відповідь.",
            statusCode: response.StatusCode,
            details: []
        );
    }
    public static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if(response.IsSuccessStatusCode)
        {
            return;
        }
        List<string> details = await ReadDetailsAsync(response, cancellationToken);
        string message = response.StatusCode switch
        {
            HttpStatusCode.BadRequest => "Перевірте введені дані.",
            HttpStatusCode.Unauthorized => "Потрібно увійти в систему.",
            HttpStatusCode.Forbidden => "Недостатньо прав для цієї дії.",
            HttpStatusCode.NotFound => "Запис не знайдено.",
            HttpStatusCode.Conflict => "Дію не виконано через конфлікт даних.",
            _ => $"Помилка сервера ({(int)response.StatusCode}).",
        };
        throw new ApiRequestException(message, response.StatusCode, details);
    }
    public static ApiRequestException Unavailable(HttpRequestException exception)
    {
        return new ApiRequestException("API недоступне.", HttpStatusCode.ServiceUnavailable, [exception.Message]);
    }
}