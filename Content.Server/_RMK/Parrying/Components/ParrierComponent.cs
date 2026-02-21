using Robust.Shared.Audio;

namespace Content.Server._RMK.Parrying.Components;

/// <summary>
/// This is used for...
/// </summary>
[RegisterComponent]
public sealed partial class ParrierComponent : Component
{
    [DataField]
    public bool Parrying = false;

    [DataField]
    public bool CanParry;

    [DataField]
    public TimeSpan LastParry = TimeSpan.Zero;

    [DataField]
    public TimeSpan ParryDuration = TimeSpan.FromSeconds(2f);

    [DataField]
    public TimeSpan ParryCooldown = TimeSpan.FromSeconds(3f);

    [DataField]
    public SoundSpecifier? ParrySound = new SoundPathSpecifier("/Audio/_RMK/Weapons/parry.ogg");

    [DataField]
    public TimeSpan ParryUnready = TimeSpan.FromSeconds(1);
}
