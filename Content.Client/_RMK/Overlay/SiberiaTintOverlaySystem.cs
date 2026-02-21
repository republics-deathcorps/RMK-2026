using Content.Shared._RMK.Overlays;
using Robust.Client.Graphics;
using Robust.Client.Player;
using Robust.Shared.Configuration;
using Robust.Shared.Player;

namespace Content.Client._RMK.Overlays;

public sealed class SiberiaTintOverlaySystem : EntitySystem
{
    [Dependency] private readonly IOverlayManager _overlayMan = default!;
    [Dependency] private readonly IConfigurationManager _cfg = default!;
    [Dependency] private readonly ISharedPlayerManager _playerMan = default!;

    private ColorTintOverlay _overlay = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<SiberiaTintComponent, ComponentInit>(OnInit);
        SubscribeLocalEvent<SiberiaTintComponent, ComponentShutdown>(OnShutdown);
        SubscribeLocalEvent<SiberiaTintComponent, LocalPlayerAttachedEvent>(OnPlayerAttached);
        SubscribeLocalEvent<SiberiaTintComponent, LocalPlayerDetachedEvent>(OnPlayerDetached);

        _overlay = new();
    }

    private void OnInit(EntityUid uid, SiberiaTintComponent component, ComponentInit args)
    {
        if (uid != _playerMan.LocalEntity)
            return;

        _overlayMan.AddOverlay(_overlay);
    }

    private void OnShutdown(EntityUid uid, SiberiaTintComponent component, ComponentShutdown args)
    {
        if (uid != _playerMan.LocalEntity)
            return;

        _overlayMan.RemoveOverlay(_overlay);
    }

    private void OnPlayerAttached(EntityUid uid, SiberiaTintComponent component, LocalPlayerAttachedEvent args)
    {

        _overlayMan.AddOverlay(_overlay);
    }

    private void OnPlayerDetached(EntityUid uid, SiberiaTintComponent component, LocalPlayerDetachedEvent args)
    {
        _overlayMan.RemoveOverlay(_overlay);
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);


        var uid = _playerMan.LocalEntity;
        if (uid == null
            || !TryComp<SiberiaTintComponent>(uid, out var comp))
            return;

        // 1/3 = 0.333...
        // intensity = min + (power / max)
        // intensity = intensity / 0.333
        // intensity = clamp intensity min, max


        UpdateShader(comp.Tint, comp.Strength);
    }

    private void UpdateShader(Vector3? color, float? intensity)
    {
        while (_overlayMan.HasOverlay<ColorTintOverlay>())
            _overlayMan.RemoveOverlay(_overlay);

        if (color != null)
            _overlay.Tint = color;
        if (intensity != null)
            _overlay.Strength = intensity;

        _overlayMan.AddOverlay(_overlay);
    }
}

