using Robust.Shared.Map;

namespace Content.Shared.Body
{
    public interface IOrganManipulator
    {
        public bool TryAddOrgan(EntityUid bodyHaver, EntityUid newOrgan);

        public bool TryRemoveOrgan(EntityUid bodyHaver, EntityUid remOrgan, bool reparent = true, bool force = false, EntityCoordinates? destination = null, Angle? localRotation = null);

        public bool TryRemoveOrgan(BodySystem.WantOrganRemovedEvent remEv);
    }
}
