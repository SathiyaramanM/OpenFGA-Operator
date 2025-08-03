using OpenFGA.Entities;
using OpenFGA.Models;
using OpenFga.Sdk.Client;
using OpenFga.Sdk.Client.Model;

namespace OpenFGA.Extensions;

public static class OpenFgaClientExtensions
{
    public static async Task<bool> CheckIfTupleExistsAsync(this OpenFgaClient openFgaClient, OpenFgaTuple tuple, CancellationToken cancellationToken)
    {
        var readRequest = tuple.ToClientReadRequest();
        var readResponse = await openFgaClient.Read(readRequest, cancellationToken: cancellationToken);
        return readResponse.Tuples.Count > 0;
    }

    public static async Task<bool> WriteTupleAsync(this OpenFgaClient openFgaClient, V1OpenFgaTuple entity, CancellationToken cancellationToken)
    {
        var writeRequest = new ClientWriteRequest { Writes = [entity.Spec.Tuple.ToClientTupleKey()] };
        var writeResponse = await openFgaClient.Write(writeRequest, cancellationToken: cancellationToken);
        return writeResponse.Writes is [{ Status: ClientWriteStatus.SUCCESS }];
    }

    public static async Task<bool> DeleteTupleAsync(this OpenFgaClient openFgaClient, V1OpenFgaTuple entity, CancellationToken cancellationToken)
    {
        var deleteRequest = new ClientWriteRequest { Deletes = [entity.Spec.Tuple.ToClientTupleKeyWithoutCondition()] };
        var deleteResponse = await openFgaClient.Write(deleteRequest, cancellationToken: cancellationToken);
        return deleteResponse.Deletes is [{ Status: ClientWriteStatus.SUCCESS }];
    }

    private static ClientReadRequest ToClientReadRequest(this OpenFgaTuple tuple) => new()
    {
        User = tuple.User,
        Relation = tuple.Relation,
        Object = tuple.Object
    };
}