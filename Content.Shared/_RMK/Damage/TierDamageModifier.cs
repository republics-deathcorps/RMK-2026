using Content.Shared.Damage.Prototypes;
using Robust.Shared.Serialization;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom.Prototype.Dictionary;


namespace Content.Shared._RMK.Damage;


/// <summary>
/// This is used for...
/// </summary>
[DataDefinition]

[Serializable, NetSerializable]
[Virtual]
public partial class TieredDamageModifierSet
{

    [DataField("tieredReduction", customTypeSerializer: typeof(PrototypeIdDictionarySerializer<ArmorClass, DamageTypePrototype>))]
    public Dictionary<string, ArmorClass> TieredReduction = new();

}

public enum ArmorClass : byte
{
    First = 10,
    Second = 20,
    Third = 30,
    Fourth = 40,
    Fifth = 50,
    Sixth = 60
}
