using Content.Server._RMK.Parrying.Components;
using Content.Server.Hands.Systems;
using Content.Server.IdentityManagement;
using Content.Server.Popups;
using Content.Shared._Goobstation.Weapons.SmartGun;
using Content.Shared.Damage;
using Content.Shared.Hands;
using Content.Shared.Hands.Components;
using Content.Shared.Input;
using Content.Shared.Popups;
using Content.Shared.Stunnable;
using Content.Shared.Weapons.Melee;
using Content.Shared.Weapons.Melee.Events;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Input.Binding;
using Robust.Shared.Player;
using Robust.Shared.Timing;

namespace Content.Server._RMK.Parrying.Systems;

/// <summary>
/// This handles parrying with melee weapons.
/// </summary>
public sealed class ParrySystem : EntitySystem
{

    [Dependency] private readonly HandsSystem _hands = default!;
    [Dependency] private readonly SharedPopupSystem _popup = default!;
    [Dependency] private readonly IGameTiming _gameTiming = default!;
    [Dependency] private readonly SharedStunSystem _stun = default!;
    [Dependency] private readonly SharedAudioSystem _audio = default!;
    [Dependency] private readonly IdentitySystem _identity = default!;
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<ParrierComponent, BeforeDamageChangedEvent>(OnDamageAttempt);
        SubscribeLocalEvent<ParryWeaponComponent, AttemptMeleeEvent>(AttemptMelee);

        CommandBinds.Builder
            .Bind(ContentKeyFunctions.Parry, InputCmdHandler.FromDelegate(HandleParry, handle: false))
            .Register<ParrySystem>();
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        var eq = EntityQueryEnumerator<ParrierComponent>();
        while (eq.MoveNext(out var uid, out var par))
        {
            if (!uid.IsValid())
                continue;

            if (par.Parrying)
            {
                if (!(_gameTiming.CurTime - par.LastParry >= par.ParryDuration))
                    continue;
                DisableParry(uid, par);

            }

            else if (!par.CanParry)

            {

                if (!(_gameTiming.CurTime - par.LastParry >= par.ParryCooldown))
                    continue;
                par.CanParry = true;
                _popup.PopupEntity(Loc.GetString("parry-ready"), uid);

            }

        }
    }

    public void OnDamageAttempt(EntityUid uid, ParrierComponent comp, ref BeforeDamageChangedEvent args)
    {
        if (!comp.Parrying)
            return;
        if (args.Origin is not { Valid: true } attacker || !HasComp<MeleeWeaponComponent>(attacker))
            return;
        if (!HasComp<ParryWeaponComponent>(_hands.GetActiveItem(uid)) && comp.Parrying)
        {
            _popup.PopupEntity(Loc.GetString("parry-no-weapon"), uid, PopupType.SmallCaution);
            return;
        }
        args.Cancelled = true;
        _audio.PlayPvs(comp.ParrySound, uid);
        _stun.TryStun(args.Origin.Value, TimeSpan.FromSeconds(1), true);
        _popup.PopupEntity(Loc.GetString("parry-successful", ("name", _identity.GetEntityIdentity(uid)), ("attacker", _identity.GetEntityIdentity(attacker))), uid, PopupType.LargeCaution);
        if (TryComp<MeleeWeaponComponent>(_hands.GetActiveItem(uid), out var weapcomp))
            weapcomp.NextAttack += comp.ParryUnready;
        DisableParry(uid, comp);


    }

    public void EnableParry(EntityUid uid, ParrierComponent comp)
    {
        if (!comp.CanParry || !HasComp<ParryWeaponComponent>(_hands.GetActiveItem(comp.Owner)))
        {
            _popup.PopupEntity(Loc.GetString("parry-unable"), uid, PopupType.SmallCaution);
            return;
        }


        comp.Parrying = true;
        comp.CanParry = false;
        comp.LastParry = _gameTiming.CurTime;
        _popup.PopupEntity(Loc.GetString("parry-rise", ("name", _identity.GetEntityIdentity(uid))), uid, PopupType.Medium);
    }

    public void DisableParry(EntityUid uid, ParrierComponent comp)
    {
        if (!comp.Parrying)
            return;
        comp.Parrying = false;
    }

    public void ToggleParry(EntityUid uid, ParrierComponent comp)
    {
        if (comp.Parrying)
            DisableParry(uid, comp);
        else
        {
            EnableParry(uid, comp);
            _popup.PopupEntity(Loc.GetString("parry-lower", ("name", _identity.GetEntityIdentity(uid))), uid, PopupType.Small);
        }
    }

    public void HandleParry(ICommonSession? session)
    {
        if (session is not { } playerSession)
            return;

        if (playerSession.AttachedEntity is not { Valid: true } playerEnt || !Exists(playerEnt))
            return;
        if (!TryComp<ParrierComponent>(playerEnt, out var comp))
            return;
        if (HasComp<StunnedComponent>(playerEnt))
            return;

        ToggleParry(playerEnt, comp);
    }

    public void AttemptMelee(EntityUid user, ParryWeaponComponent comp, ref AttemptMeleeEvent args)
    {
        if (TryComp<ParrierComponent>(user, out var par) && par.Parrying)
        {
            args.Cancelled = true;
            _popup.PopupEntity("attack-failed-parry", user, PopupType.MediumCaution);
        }
    }

}

