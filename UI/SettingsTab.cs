using System;
using BeatSaberMarkupLanguage.GameplaySetup;
using Zenject;

namespace SaberPop.UI
{
    // Onglet « SaberPop » dans le panneau de gauche quand on choisit une map (onglet Mods).
    internal class SettingsTab : IInitializable, IDisposable
    {
        private const string TabName = "SaberPop";

        private readonly GameplaySetup _gameplaySetup;
        private readonly SettingsHost _host;

        public SettingsTab(GameplaySetup gameplaySetup, SettingsHost host)
        {
            _gameplaySetup = gameplaySetup;
            _host = host;
        }

        public void Initialize() => _gameplaySetup.AddTab(TabName, SettingsHost.Resource, _host);

        public void Dispose() => _gameplaySetup?.RemoveTab(TabName);
    }
}
