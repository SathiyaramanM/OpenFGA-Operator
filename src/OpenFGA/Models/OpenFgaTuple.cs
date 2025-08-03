using OpenFga.Sdk.Client.Model;

namespace OpenFGA.Models;

public record OpenFgaTuple(string User, string Relation, string Object)
{
    public ClientTupleKey ToClientTupleKey() => new()
    {
        User = User,
        Relation = Relation,
        Object = Object
    };

    public ClientTupleKeyWithoutCondition ToClientTupleKeyWithoutCondition() => new()
    {
        User = User,
        Relation = Relation,
        Object = Object
    };
}