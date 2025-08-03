using k8s.Models;
using KubeOps.Abstractions.Entities;
using OpenFGA.Models;

namespace OpenFGA.Entities;

[KubernetesEntity(Group = "openfga.example.com", ApiVersion = "v1", Kind = "OpenFgaTuple")]
public class V1OpenFgaTuple : CustomKubernetesEntity<V1OpenFgaTuple.V1OpenFgaTupleSpec>
{
    public record V1OpenFgaTupleSpec
    {
        public OpenFgaServerInfo Server { get; set; } = null!;
        public OpenFgaTuple Tuple { get; set; } = null!;
    }
}