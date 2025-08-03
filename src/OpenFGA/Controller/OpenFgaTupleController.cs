using KubeOps.Abstractions.Controller;
using KubeOps.Abstractions.Finalizer;
using KubeOps.Abstractions.Rbac;
using Microsoft.Extensions.Logging;
using OpenFGA.Entities;
using OpenFGA.Extensions;
using OpenFGA.Finalizer;

namespace OpenFGA.Controller;

[EntityRbac(typeof(V1OpenFgaTuple), Verbs = RbacVerb.All)]
public class OpenFgaTupleController(ILogger<OpenFgaTupleController> logger, EntityFinalizerAttacher<OpenFgaTupleFinalizer, V1OpenFgaTuple> finalizer) : IEntityController<V1OpenFgaTuple>
{
    public async Task ReconcileAsync(V1OpenFgaTuple entity, CancellationToken cancellationToken)
    {
        using var client = OpenFgaClientFactory.Create(entity.Spec.Server);

        if (await client.CheckIfTupleExistsAsync(entity.Spec.Tuple, cancellationToken))
        {
            logger.LogDebug("Tuple {Tuple} already exists in store {StoreId}.", entity.Spec.Tuple, entity.Spec.Server.StoreId);
            return;
        }

        if (await client.WriteTupleAsync(entity, cancellationToken))
        {
            await finalizer(entity, cancellationToken);
            logger.LogInformation("Successfully created tuple {Tuple} in store {StoreId}.", entity.Spec.Tuple, entity.Spec.Server.StoreId);
        }
        else
        {
            logger.LogError("Failed to create tuple {Tuple} in store {StoreId}.", entity.Spec.Tuple, entity.Spec.Server.StoreId);
        }
    }

    public Task DeletedAsync(V1OpenFgaTuple entity, CancellationToken cancellationToken)
    {
        logger.LogInformation("Deleted entity with Spec {Spec}.", entity.Spec);
        return Task.CompletedTask;
    }
}