using SiraUtil.Affinity;

namespace SaberPop.Gameplay
{
    // Empêche un sabre rangé de couper les blocs et les bombes.
    // Le patch n'existe que pendant une map (SiraUtil le retire ensuite).
    internal class CutBlocker : IAffinity
    {
        private readonly SaberPopController _controller;

        public CutBlocker(SaberPopController controller)
        {
            _controller = controller;
        }

        [AffinityPatch(typeof(NoteCutter), nameof(NoteCutter.Cut))]
        [AffinityPrefix]
        private bool CutPrefix(Saber saber)
        {
            return _controller.CanCut(saber);
        }
    }
}
