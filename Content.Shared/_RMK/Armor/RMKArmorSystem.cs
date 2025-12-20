using Content.Shared._RMK.Damage;
using Content.Shared.Body.Systems;
using Content.Shared.Clothing.Components;
using Content.Shared.Damage;
using Content.Shared.Inventory;


namespace Content.Shared._RMK.Armor;


/// <summary>
/// This handles...
/// </summary>
public sealed class RMKArmorSystem : EntitySystem
{
    [Dependency] private readonly SharedBodySystem _body = default!;
    /// <inheritdoc/>
    public override void Initialize()
    {
        SubscribeLocalEvent<RMKArmorComponent, InventoryRelayedEvent<DamageModifyEvent>>(OnDamageModify);
        SubscribeLocalEvent<RMKArmorComponent, MapInitEvent>(OnInit);
    }

    private void OnInit(EntityUid uid, RMKArmorComponent comp, ref MapInitEvent args)
    {
        if(comp.ArmorHealth == 0)
            comp.ArmorHealth = comp.ArmorMaxHealth;
    }

    private void OnDamageModify(EntityUid uid, RMKArmorComponent comp, InventoryRelayedEvent<DamageModifyEvent> args)
    {


        if (comp.ArmorHealth <= 0)
            return;
        var armorDamage = 0f;



        var damage = args.Args.Damage.DamageDict;
        var armorPen = args.Args.Damage.ArmorPenetration;
        var (partType, _) = _body.ConvertTargetBodyPart(args.Args.TargetPart);
        Logger.Debug($"target part: {partType}");

        if (comp.ArmorCoverage.Contains(partType))
        {
            foreach (var (type, value) in damage)
            {
                if (!comp.ProtectionSets.TieredReduction.ContainsKey(type))
                    continue;
                if (value < 0)
                    continue;

                var reduction = 0f;
                switch (comp.ArmorMaterial)
                {
                    case ArmorMaterial.Soft:
                    {
                        if (armorPen > (int) comp.ProtectionSets.TieredReduction[type])
                            reduction = 1f;

                        else if (armorPen > ((int) comp.ProtectionSets.TieredReduction[type] / 2) &&
                            armorPen < (int) comp.ProtectionSets.TieredReduction[type])
                        {
                            reduction = 1f - (0.5f * (comp.ArmorHealth / comp.ArmorMaxHealth));
                        }

                        else if (armorPen < (int) comp.ProtectionSets.TieredReduction[type])
                        {
                            reduction = 0.5f;
                        }

                        break;
                    }

                    case ArmorMaterial.Steel:
                    {
                        if (armorPen > (int) comp.ProtectionSets.TieredReduction[type])
                        {
                            reduction = 0.75f;
                        }

                        else if (armorPen > ((int) comp.ProtectionSets.TieredReduction[type] / 2) &&
                            armorPen < ((int) comp.ProtectionSets.TieredReduction[type]))
                        {
                            reduction = 1f - (0.75f * (comp.ArmorHealth / comp.ArmorMaxHealth));
                        }

                        else if (armorPen < ((int) comp.ProtectionSets.TieredReduction[type]))
                        {
                            reduction = 0f;
                        }

                        break;
                    }

                }

                armorDamage += (float) value * comp.ArmorDamageCoefficients[type];
                damage[type] = Math.Max(0f, (float) value * reduction * comp.MaterialDamageCoefficients[comp.ArmorMaterial]);
                Logger.Debug(
                    $"Снизил дамаг {type}, умножив на {reduction}, выходящий урон - {damage[type]}, тип брони: {comp.ArmorMaterial}");

            }

            comp.ArmorHealth = Math.Max(0, comp.ArmorHealth - armorDamage);
            Dirty(uid, comp);
        }


    }
}
