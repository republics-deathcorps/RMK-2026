using System.Linq;
using Content.Shared._RMK.Damage;
using Content.Shared.Body.Part;
using Content.Shared.Body.Systems;
using Content.Shared.Clothing.Components;
using Content.Shared.Damage;
using Content.Shared.Examine;
using Content.Shared.Inventory;
using Content.Shared.Rounding;
using Content.Shared.Verbs;
using Robust.Shared.Prototypes;
using Robust.Shared.Utility;


namespace Content.Shared._RMK.Armor;


/// <summary>
/// This handles...
/// </summary>
public sealed class RMKArmorSystem : EntitySystem
{
    [Dependency] private readonly SharedBodySystem _body = default!;
    [Dependency] private readonly ExamineSystemShared _examine = default!;
    [Dependency] private readonly IPrototypeManager _protos = default!;
    /// <inheritdoc/>
    public override void Initialize()
    {
        SubscribeLocalEvent<RMKArmorComponent, InventoryRelayedEvent<DamageModifyEvent>>(OnDamageModify);
        SubscribeLocalEvent<RMKArmorComponent, MapInitEvent>(OnInit);
        SubscribeLocalEvent<RMKArmorComponent, GetVerbsEvent<ExamineVerb>>(OnExamine);
    }

    private void OnInit(EntityUid uid, RMKArmorComponent comp, ref MapInitEvent args)
    {
        if(comp.ArmorHealth == 0)
            comp.ArmorHealth = comp.ArmorMaxHealth;
    }

    private void OnExamine(EntityUid uid, RMKArmorComponent comp, GetVerbsEvent<ExamineVerb> args)
    {
        if (!comp.ProtectionSets.TieredReduction.Any())
            return;

        var examineMarkup = GetArmorExamine(comp);

        _examine.AddDetailedExamineVerb(args, comp, examineMarkup,
            Loc.GetString("armor-examinable-verb-text"), "/Textures/Interface/VerbIcons/dot.svg.192dpi.png",
            Loc.GetString("armor-examinable-verb-message"));

    }

    private FormattedMessage GetArmorExamine(RMKArmorComponent comp)
    {
        var msg = new FormattedMessage();
        var armorMaterial = Loc.GetString("armor-material-type-" + comp.ArmorMaterial.ToString().ToLower());
        if (_protos.TryIndex(comp.Messages, out var proto) && proto.Values != null && proto.Values.Count != 0)
        {
            var percent = GetDamagePercent(comp);
            var level = ContentHelpers.RoundToNearestLevels(percent, 1, proto.Values.Count - 1);
            msg.AddMarkupOrThrow(Loc.GetString(proto.Values[level]));
            msg.PushNewline();
        }
        msg.AddMarkupOrThrow(Loc.GetString("rmk-armor-examine", ("material", armorMaterial)));

        var coverage = comp.ArmorCoverage;
        var armorSets = comp.ProtectionSets;

        foreach (var tieredArmor in armorSets.TieredReduction)
        {
            msg.PushNewline();
            var armorType = Loc.GetString("armor-damage-type-" + tieredArmor.Key.ToLower());
            var armorClass = Loc.GetString("armor-class-type-" + comp.ProtectionSets.TieredReduction[tieredArmor.Key].ToString().ToLower());
            msg.AddMarkupOrThrow(Loc.GetString("armor-examine-output", ("class", armorClass), ("type", armorType)));
        }

        foreach (var coveragePart in coverage.Where(coveragePart => coveragePart != BodyPartType.Other))
        {
            msg.PushNewline();

            var bodyPartType = Loc.GetString("armor-coverage-type-" + coveragePart.ToString().ToLower());
            msg.AddMarkupOrThrow(Loc.GetString("rmk-armor-coverage-value", ("type", bodyPartType)));
        }


        return msg;

    }

    private float GetDamagePercent(RMKArmorComponent comp)
    {

        var damage = comp.ArmorHealth;
        var threshold = comp.ArmorMaxHealth;

        return (1 - (damage / threshold));
    }

    private void OnDamageModify(EntityUid uid, RMKArmorComponent comp, InventoryRelayedEvent<DamageModifyEvent> args)
    {

        if (comp.ArmorHealth <= 0)
            return;
        if (args.Args.Damage.GetTotal() <= 0)
            return;
        var armorDamage = 0f;


        var damage = args.Args.Damage.DamageDict;
        var armorPen = args.Args.Damage.ArmorPenetration;
        var (partType, _) = _body.ConvertTargetBodyPart(args.Args.TargetPart);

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

                armorDamage += ((float) value * comp.ArmorDamageCoefficients[type]) / 2;
                damage[type] = Math.Max(0f, (float) value * reduction * comp.MaterialDamageCoefficients[comp.ArmorMaterial]);

            }

            comp.ArmorHealth = Math.Max(0, comp.ArmorHealth - armorDamage);
            Dirty(uid, comp);
        }


    }
}
