using IPA;
using IPA.Config;
using IPA.Config.Stores;
using SaberPop.Configuration;
using SaberPop.Installers;
using SiraUtil.Zenject;
using IPALogger = IPA.Logging.Logger;

namespace SaberPop
{
    [Plugin(RuntimeOptions.SingleStartInit)]
    public class Plugin
    {
        internal static IPALogger Log { get; private set; }

        [Init]
        public Plugin(IPALogger logger, Config config, Zenjector zenjector)
        {
            Log = logger;
            PluginConfig.Instance = config.Generated<PluginConfig>();

            zenjector.UseLogger(logger);
            zenjector.Install(Location.App, container => container.BindInstance(PluginConfig.Instance).AsSingle());
            zenjector.Install<MenuInstaller>(Location.Menu);
            zenjector.Install<GameInstaller>(Location.Player);

            Log.Info("SaberPop loaded (v0.8.0).");
        }

        [OnEnable]
        public void OnEnable() => Log.Debug("SaberPop enabled.");

        [OnDisable]
        public void OnDisable() => Log.Debug("SaberPop disabled.");
    }
}
