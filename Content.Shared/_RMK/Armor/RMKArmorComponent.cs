using Content.Shared._RMK.Damage;
using Content.Shared.Body.Part;
using Content.Shared.Dataset;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;


namespace Content.Shared._RMK.Armor;


/// <summary>
/// This is used for...
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class RMKArmorComponent : Component
{
    [DataField("armorMaxHealth"), AutoNetworkedField]
    public float ArmorMaxHealth = 100f;

    [DataField("armorHealth"), AutoNetworkedField]
    public float ArmorHealth;

    [DataField, AutoNetworkedField]
    public Dictionary<string, float> ArmorDamageCoefficients = new Dictionary<string, float>()
    {
        {"Blunt", 1.4f},
        {"Slash", 1.7f},
        {"Piercing", 1f},
        {"Heat", 1f},
        {"Caustic", 10f},
        {"Radiation", 0.1f}
    };

    [DataField, AutoNetworkedField]
    public Dictionary<ArmorMaterial, float> MaterialDamageCoefficients = new Dictionary<ArmorMaterial, float>()
    {
        {ArmorMaterial.Steel, 0.5f},
        {ArmorMaterial.Soft, 1f},
        {ArmorMaterial.Ceramic, 2f}
    };

    [DataField("armorMaterial"), AutoNetworkedField]
    public ArmorMaterial ArmorMaterial = ArmorMaterial.Soft;

    [DataField("protectionSets")]
    public TieredDamageModifierSet ProtectionSets = default!;

    [DataField("coverage"), Access(Other = AccessPermissions.ReadExecute)]
    public List<BodyPartType> ArmorCoverage = new();

    [DataField]
    public ProtoId<LocalizedDatasetPrototype> Messages;
}

[Serializable, NetSerializable]
public enum ArmorMaterial
{
    Steel,
    Soft,
    Ceramic,
}
