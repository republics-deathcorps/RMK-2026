namespace Content.Server._RMK.Parrying.Components;

/// <summary>
/// This is used for...
/// </summary>
[RegisterComponent]
public sealed partial class ParryWeaponComponent : Component
{
    [DataField]
    public float ParryParalyzeMultiplier = 1f;

}
