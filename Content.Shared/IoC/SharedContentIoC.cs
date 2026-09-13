using Content.Shared._Floof.Humanoid;
using Content.Shared.Humanoid.Markings;
using Content.Shared.Localizations;
using Content.Shared.Body;

namespace Content.Shared.IoC
{
    public static class SharedContentIoC
    {
        public static void Register(IDependencyCollection deps)
        {
            deps.Register<MarkingManager, MarkingManager>();
            deps.Register<ContentLocalizationManager, ContentLocalizationManager>();

            // Begin Euphoria additions
            deps.Register<IHumanoidProfileMigrationsManager, HumanoidProfileMigrationsManager>();
            IoCManager.Register<IOrganManipulator, OrganManipulator>();
            // End Euphoria additions
        }
    }
}
