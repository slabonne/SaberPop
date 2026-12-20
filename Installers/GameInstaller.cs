using SaberPop.Configuration;
using SaberPop.Gameplay;
using Zenject;

namespace SaberPop.Installers
{
    internal class GameInstaller : Installer
    {
        private readonly PluginConfig _config;

        public GameInstaller(PluginConfig config)
        {
            _config = config;
        }

        public override void InstallBindings()
        {
            if (!_config.Enabled)
                return;

            Container.BindInterfacesAndSelfTo<SaberPopController>().AsSingle();
            Container.BindInterfacesTo<CutBlocker>().AsSingle();
            Container.BindInterfacesTo<PauseBlocker>().AsSingle();
        }
    }
}
