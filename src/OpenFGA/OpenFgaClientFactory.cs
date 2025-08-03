using OpenFGA.Models;
using OpenFga.Sdk.Client;

namespace OpenFGA;

public static class OpenFgaClientFactory
{
    public static OpenFgaClient Create(OpenFgaServerInfo serverInfo)
    {
        var options = new ClientConfiguration
        {
            ApiUrl = serverInfo.ApiUrl,
            StoreId = serverInfo.StoreId
        };

        return new OpenFgaClient(options);
    }
}