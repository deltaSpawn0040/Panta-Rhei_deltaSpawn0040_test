using Robust.Shared.Map;







namespace Content.Shared.Body
{
    public class OrganManipulator : EntitySystem, IOrganManipulator
    {
        public bool TryAddOrgan(EntityUid bodyHaver, EntityUid newOrgan)
        {
            var addEv = new BodySystem.WantOrganAddedEvent(bodyHaver, newOrgan);
            return addEv.succeeded;
        }

        public bool TryRemoveOrgan(EntityUid bodyHaver, EntityUid remOrgan, bool reparent = true, bool force = false, EntityCoordinates? destination = null, Angle? localRotation = null)
        {
            var remEv = new BodySystem.WantOrganRemovedEvent(bodyHaver, remOrgan, reparent, force, destination, localRotation);
            return TryRemoveOrgan(remEv);
        }

        public bool TryRemoveOrgan(BodySystem.WantOrganRemovedEvent remEv)
        {
            RaiseLocalEvent<BodySystem.WantOrganRemovedEvent>(remEv.bodyHaver, ref remEv);

            return remEv.succeeded;
        }
    }
}
