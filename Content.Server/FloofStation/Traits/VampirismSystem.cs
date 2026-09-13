using Content.Server.Floofstation.Traits.Components;
using Content.Server._Floof.Vampire;
using Content.Shared.Body;
using Content.Shared.Body.Components;
using Content.Shared.Body.Systems;
using Content.Shared.Metabolism;
using Robust.Shared.Prototypes;
using Robust.Shared.GameObjects;
using Robust.Shared.Containers;



namespace Content.Server.Floofstation.Traits;

/// <summary>
/// Makes sure entities with <see cref="VampirismComponent"/> have BloodSuckerComponent and
/// sets their stomach's <see cref="StomachComponent"/> and <see cref="MetabolizerComponent"/>
/// SpecialDigestible and MetabolizerTypes fields (respectively) according to the fields of
/// <see cref="VampirismComponent"/>. Note: This implementation is not ideal.
/// </summary>
public sealed class VampirismSystem : EntitySystem
{
    [Dependency] private readonly BodySystem _bodySystem = default!;
    [Dependency] private readonly IPrototypeManager _prototypeManager = default!;
    [Dependency] private readonly SharedContainerSystem _container = default!;
    [Dependency] private readonly IOrganManipulator _organManipulator = default!;

    public override void Initialize()
    {
        SubscribeLocalEvent<VampirismComponent, MapInitEvent>(OnInitVampire);
    }

    private void OnInitVampire(Entity<VampirismComponent> ent, ref MapInitEvent args)
    {
        //Make sure the entity has the BloodSuckerComponent
        EnsureBloodSucker(ent);

        var entUid = ent.Owner;

        if (!TryFindStomachOrgan(entUid, out var originalStomachOrgan))
            return;

        if (originalStomachOrgan is not { })
            return;

        var newStomachOrgan = DuplicateEntity(originalStomachOrgan.Value);

        AddModifiedComponentsToNewStomachOrgan(newStomachOrgan, ent.Comp);

        TryReplaceStomach(entUid, originalStomachOrgan.Value, newStomachOrgan);
    }

    private void EnsureBloodSucker(Entity<VampirismComponent> uid)
    {
        if (HasComp<BloodSuckerComponent>(uid))
            return;

        AddComp(uid, new BloodSuckerComponent
        {
            Delay = uid.Comp.SuccDelay,
            // InjectWhenSucc = false, // The code for it is deprecated, might wanna make it inject something when (if?) it gets reworked
            UnitsToSucc = uid.Comp.UnitsToSucc,
            // WebRequired = false
        });
    }

    private EntityUid DuplicateEntity(EntityUid originalEnt)
    {
        var newEnt = Spawn();

        var srcCmps = EntityManager.GetComponents(originalEnt);
        var srcCmpsEnm = srcCmps.GetEnumerator();

        while (srcCmpsEnm.MoveNext())
        {
            EntityManager.CopyComponent(originalEnt, newEnt, srcCmpsEnm.Current);
        }

        return newEnt;
    }

    private void AddModifiedComponentsToNewStomachOrgan(EntityUid newStomach, VampirismComponent vampComp)
    {
        AddComp(newStomach, new StomachComponent
        {
            IsSpecialDigestibleExclusive = vampComp.IsSpecialDigestibleExclusive,
            SpecialDigestible = vampComp.SpecialDigestible,
        },
        true);

        var originalMetabolizerPrototypes = new HashSet<ProtoId<MetabolizerTypePrototype>>();
        var newMetabolizerPrototypes = vampComp.MetabolizerPrototypes;

        if (TryComp(newStomach, out MetabolizerComponent? originalMetabolizerComp))
        originalMetabolizerPrototypes = originalMetabolizerComp.MetabolizerTypes;

        if (!vampComp.IsSpecialDigestibleExclusive)
            if (originalMetabolizerPrototypes != null)
                newMetabolizerPrototypes.UnionWith(originalMetabolizerPrototypes);

        AddComp(newStomach, new MetabolizerComponent
        {
            MetabolizerTypes = vampComp.MetabolizerPrototypes
            },
        true);

    }

    private bool TryFindStomachOrgan(EntityUid bodyHaver, out EntityUid? stomachOrgan)
    {
        stomachOrgan = null;
        if (!TryComp(bodyHaver, out BodyComponent? bodyComp))
            return false;

        if (bodyComp.Organs is not { })
            return false;

        if (!_bodySystem.TryGetOrgansWithComponent<StomachComponent>(bodyHaver, out var stomachs))
            return false;

        stomachOrgan = stomachs[0];

        if (stomachOrgan is not { })
            return false;

        return true;
    }

    private bool TryReplaceStomach(EntityUid bodyHaver, EntityUid originalStomach, EntityUid newStomach)
    {
        if (!_organManipulator.TryAddOrgan(bodyHaver, newStomach))
            return false;

        if (!_organManipulator.TryRemoveOrgan(bodyHaver, originalStomach))
            return false;

        return true;
    }
}
