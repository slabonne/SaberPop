using SiraUtil.Affinity;

namespace SaberPop.Gameplay
{
    // Sur Quest via OpenXR, le jeu peut aussi lire X/A (ou Y/B) comme bouton « menu » et mettre en pause.
    // Pendant une map, on ignore la pause quand elle vient d'un bouton du mod.
    // Le vrai bouton menu (≡) met toujours en pause normalement.
    internal class PauseBlocker : IAffinity
    {
        private readonly SaberPopController _controller;

        public PauseBlocker(SaberPopController controller)
        {
            _controller = controller;
        }

        [AffinityPatch(typeof(PauseController), "HandleMenuButtonTriggered")]
        [AffinityPrefix]
        private bool SoloPausePrefix() => !_controller.IsModButtonPressed();

        [AffinityPatch(typeof(MultiplayerLocalActivePlayerInGameMenuController), "HandleMenuButtonTriggered")]
        [AffinityPrefix]
        private bool MultiplayerMenuPrefix() => !_controller.IsModButtonPressed();
    }
}
