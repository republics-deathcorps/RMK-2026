namespace Content.Shared._RMK.Overlays;

/// <summary>
/// This is used for...
/// </summary>
[RegisterComponent]
public partial class SiberiaTintComponent : Component
{
    [DataField]
    public virtual Vector3 Tint { get; set; } = new(0.667f, 0.957f, 1f);

    [DataField]
    public virtual float Strength { get; set; } = 0.35f;


}
