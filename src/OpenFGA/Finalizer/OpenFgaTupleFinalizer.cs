using KubeOps.Abstractions.Finalizer;
using Microsoft.Extensions.Logging;
using OpenFGA.Entities;
using OpenFGA.Extensions;

namespace OpenFGA.Finalizer;

public class OpenFgaTupleFinalizer(ILogger<OpenFgaTupleFinalizer> logger) : IEntityFinalizer<V1OpenFgaTuple>
{
    public async Task FinalizeAsync(V1OpenFgaTuple entity, CancellationToken cancellationToken)
    {
        using var client = OpenFgaClientFactory.Create(entity.Spec.Server);
        if (await client.CheckIfTupleExistsAsync(entity.Spec.Tuple, cancellationToken))
        {
            if (await client.DeleteTupleAsync(entity, cancellationToken))
            {
                logger.LogInformation("Successfully deleted tuple {Tuple} in store {StoreId}.", entity.Spec.Tuple,
                    entity.Spec.Server.StoreId);
            }
            else
            {
                logger.LogError("Failed to delete tuple {Tuple} in store {StoreId}.", entity.Spec.Tuple,
                    entity.Spec.Server.StoreId);
            }
        }
    }
}