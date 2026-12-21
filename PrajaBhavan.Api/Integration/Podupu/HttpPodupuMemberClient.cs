namespace PrajaBhavan.Api.Integration.Podupu;

using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.Extensions.Options;
using PrajaBhavan.Api.Configuration;

/// <summary>Calls Podupu Sangam integration API (configure when endpoints are ready).</summary>
public sealed class HttpPodupuMemberClient : IPodupuMemberClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    private readonly HttpClient _httpClient;
    private readonly PodupuSangamOptions _options;

    public HttpPodupuMemberClient(HttpClient httpClient, IOptions<PodupuSangamOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<IReadOnlyList<PodupuMemberSearchItem>> SearchMembersAsync(
        string query,
        CancellationToken cancellationToken = default)
    {
        var q = Uri.EscapeDataString(query.Trim());
        using var request = CreateRequest(HttpMethod.Get, $"/api/integration/members/search?q={q}");
        using var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var items = await JsonSerializer.DeserializeAsync<List<PodupuMemberSearchItem>>(stream, JsonOptions, cancellationToken);
        return items ?? [];
    }

    public async Task<PodupuMemberSnapshot?> GetMemberAsync(
        int memberId,
        CancellationToken cancellationToken = default)
    {
        using var request = CreateRequest(HttpMethod.Get, $"/api/integration/members/{memberId}");
        using var response = await _httpClient.SendAsync(request, cancellationToken);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        return await JsonSerializer.DeserializeAsync<PodupuMemberSnapshot>(stream, JsonOptions, cancellationToken);
    }

    private HttpRequestMessage CreateRequest(HttpMethod method, string relativePath)
    {
        var baseUrl = _options.BaseUrl.TrimEnd('/');
        var request = new HttpRequestMessage(method, $"{baseUrl}{relativePath}");
        if (!string.IsNullOrWhiteSpace(_options.IntegrationApiKey))
        {
            request.Headers.Add("X-Integration-Api-Key", _options.IntegrationApiKey);
        }

        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        return request;
    }
}