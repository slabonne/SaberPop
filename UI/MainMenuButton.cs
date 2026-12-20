using System;
using BeatSaberMarkupLanguage;
using BeatSaberMarkupLanguage.MenuButtons;
using Zenject;

namespace SaberPop.UI
{
    // Bouton « SaberPop » dans la colonne Mods du menu principal, à côté de Trick Saber.
    internal class MainMenuButton : IInitializable, IDisposable
    {
        private readonly MenuButtons _menuButtons;
        private readonly SaberPopFlowCoordinator _flowCoordinator;
        private readonly MenuButton _button;

        public MainMenuButton(MenuButtons menuButtons, SaberPopFlowCoordinator flowCoordinator)
        {
            _menuButtons = menuButtons;
            _flowCoordinator = flowCoordinator;
            _button = new MenuButton("SaberPop", "Draw and holster your sabers with Y and B", ShowSettings);
        }

        public void Initialize() => _menuButtons.RegisterButton(_button);

        public void Dispose() => _menuButtons?.UnregisterButton(_button);

        private void ShowSettings()
        {
            BeatSaberUI.MainFlowCoordinator.PresentFlowCoordinator(_flowCoordinator);
        }
    }
}
