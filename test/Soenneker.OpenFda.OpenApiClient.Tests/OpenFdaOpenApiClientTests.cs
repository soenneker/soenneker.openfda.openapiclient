using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Soenneker.OpenFda.OpenApiClient.Tests;

public sealed class OpenFdaOpenApiClientTests
{
    [Test]
    public async Task BuildsLabelSearch()
    {
        using var adapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider());
        var client = new OpenFdaOpenApiClient(adapter);
        var request = client.Drug.LabelJson.ToGetRequestInformation(config =>
        {
            config.QueryParameters.Search = "aspirin";
            config.QueryParameters.Limit = 3;
        });
        request.PathParameters["baseurl"] = adapter.BaseUrl!;
        await Assert.That(request.URI.GetLeftPart(System.UriPartial.Path)).IsEqualTo("https://api.fda.gov/drug/label.json");
        await Assert.That(request.URI.Query).Contains("search=aspirin");
        await Assert.That(request.URI.Query).Contains("limit=3");
    }
}
