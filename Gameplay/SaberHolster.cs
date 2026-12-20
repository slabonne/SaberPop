using System.Collections.Generic;
using SaberPop.Configuration;
using UnityEngine;
using UnityEngine.XR;

namespace SaberPop.Gameplay
{
    // Gère un sabre : lecture du bouton, animation de sortie/rangement, son, et ce qui doit être caché.
    internal class SaberHolster
    {
        private const float RescanInterval = 0.25f;

        private readonly XRNode _node;
        private readonly AudioClip _igniteClip;
        private readonly AudioClip _retractClip;
        private readonly PluginConfig _config;
        private readonly AudioSource _audio;

        // Traînées et halos qu'on a éteints nous-mêmes, pour les rallumer à la sortie.
        private readonly HashSet<Behaviour> _disabledByUs = new HashSet<Behaviour>();
        private readonly List<SaberTrail> _trailBuffer = new List<SaberTrail>();
        private readonly List<TubeBloomPrePassLight> _bloomBuffer = new List<TubeBloomPrePassLight>();

        // Halos lumineux de la lame : couleur et largeur d'origine, pour les faire apparaître progressivement.
        private readonly Dictionary<TubeBloomPrePassLight, (Color Color, float Width)> _blooms =
            new Dictionary<TubeBloomPrePassLight, (Color, float)>();
        private bool _bloomsAtRest = true;   // vrai quand les halos sont dans leur état d'origine

        // Flash à l'allumage : surbrillance et halo élargi pendant FlashDuration secondes.
        private const float FlashDuration = 0.12f;
        private const float FlashBrightness = 2.5f;   // multiplicateur de luminosité au début du flash
        private const float FlashWidth = 2.2f;        // multiplicateur de largeur du halo au début du flash
        private float _flashTimer;

        private SaberVisual _visual;
        private float _progress;      // 0 = rangé, 1 = sorti
        private bool _prevPressed = true; // évite un déclenchement si le bouton est tenu au lancement
        private float _rescanTimer;

        public Saber Saber { get; }

        // Vrai dès que le joueur a demandé la sortie : le sabre coupe tout de suite, sans attendre la fin de l'animation.
        public bool Drawn { get; private set; }

        public SaberHolster(Saber saber, XRNode node, AudioClip igniteClip, AudioClip retractClip, PluginConfig config)
        {
            Saber = saber;
            _node = node;
            _igniteClip = igniteClip;
            _retractClip = retractClip;
            _config = config;

            if (saber != null)
            {
                var go = new GameObject("SaberPopAudio");
                go.transform.SetParent(saber.transform, false);
                _audio = go.AddComponent<AudioSource>();
                _audio.playOnAwake = false;
                _audio.spatialBlend = 0.6f;
                _audio.rolloffMode = AudioRolloffMode.Linear;
                _audio.minDistance = 1f;
                _audio.maxDistance = 20f;
            }

            // Option « Sabers at song start » : Hidden (In, rangés) ou Drawn (Out, déjà sortis) au lancement de la map.
            Drawn = config.StartSabers == PluginConfig.StartOut;
            _progress = Drawn ? 1f : 0f;
            ApplySaberEnabled();
        }

        public void Tick(bool paused, float duration)
        {
            if (Saber == null)
                return;

            bool pressed = ReadButton();
            if (!paused && pressed && !_prevPressed)
                Toggle();
            _prevPressed = pressed;

            float target = Drawn ? 1f : 0f;
            if (!Mathf.Approximately(_progress, target))
                _progress = Mathf.MoveTowards(_progress, target, Time.deltaTime / duration);

            _rescanTimer -= Time.deltaTime;
            if (_rescanTimer <= 0f || _visual == null || !_visual.IsValid)
            {
                _rescanTimer = RescanInterval;
                FindModel();
                _visual?.Rescan();
                CollectBlooms();
                if (_progress < 1f)
                    HideEffects();
            }

            if (_progress >= 1f && _disabledByUs.Count > 0)
                RestoreEffects();

            if (_flashTimer > 0f)
                _flashTimer -= Time.deltaTime;

            float t = BladeAmount();
            _visual?.Apply(t, _config.KeepHandleVisible);
            UpdateBlooms(t);
        }

        // Sort le sabre s'il est rangé (utilisé par la sortie auto).
        public void Draw()
        {
            if (Saber != null && !Drawn)
                Toggle();
        }

        private void Toggle()
        {
            Drawn = !Drawn;
            ApplySaberEnabled();
            PlayHaptics();
            if (Drawn)
                _flashTimer = FlashDuration;

            if (!Drawn)
                HideEffects();

            if (_audio != null && _config.SoundVolume > 0f)
            {
                _audio.Stop();
                _audio.clip = Drawn ? _igniteClip : _retractClip;
                _audio.volume = Mathf.Clamp01(_config.SoundVolume);
                _audio.pitch = _node == XRNode.LeftHand ? 0.97f : 1.03f;
                _audio.Play();
            }
        }

        // Petite vibration dans la manette : plus forte à la sortie qu'au rangement.
        private void PlayHaptics()
        {
            if (!_config.Vibration)
                return;
            InputDevice device = InputDevices.GetDeviceAtXRNode(_node);
            if (device.isValid)
                device.SendHapticImpulse(0, Drawn ? 0.6f : 0.35f, Drawn ? 0.15f : 0.1f);
        }

        // Saber.enabled = false coupe les étincelles, traces sur les murs et chocs entre sabres.
        // La coupe des blocs est bloquée à part, par CutBlocker.
        private void ApplySaberEnabled()
        {
            if (Saber != null)
                Saber.enabled = Drawn;
        }

        private bool ReadButton() => IsButtonPressed(_node);

        // Toujours Y (manette gauche) et B (manette droite) : secondaryButton sur les manettes Quest.
        public static bool IsButtonPressed(XRNode node)
        {
            InputDevice device = InputDevices.GetDeviceAtXRNode(node);
            return device.isValid
                && device.TryGetFeatureValue(CommonUsages.secondaryButton, out bool value)
                && value;
        }

        // Le modèle visible (sabre de base ou custom) est le SaberModelController, enfant du Saber.
        private void FindModel()
        {
            if (_visual != null && _visual.IsValid)
                return;
            var smc = Saber.GetComponentInChildren<SaberModelController>(true);
            if (smc == null)
                return;
            _visual = new SaberVisual(smc.transform);
        }

        // Part de lame sortie (0 → 1), selon la courbe choisie dans le menu. Elle s'applique dans le sens du mouvement :
        // « rapide puis lent » veut dire que la lame part vite et freine, à la sortie comme au rangement.
        private float BladeAmount()
        {
            if (_progress <= 0f)
                return 0f;
            if (Drawn)
                return Ease(_progress, _config.AnimationCurve);
            return 1f - Ease(1f - _progress, _config.AnimationCurve);
        }

        // Repère les halos de la lame et retient leur couleur et largeur d'origine.
        private void CollectBlooms()
        {
            Saber.GetComponentsInChildren(true, _bloomBuffer);
            foreach (var bloom in _bloomBuffer)
            {
                if (bloom != null && !_blooms.ContainsKey(bloom))
                    _blooms[bloom] = (bloom.color, bloom.width);
            }
        }

        // Le halo s'allume en même temps que la lame grandit (au lieu d'apparaître d'un coup à la fin),
        // avec un flash plus brillant et plus large juste après l'allumage.
        private void UpdateBlooms(float t)
        {
            float flash = _flashTimer > 0f ? _flashTimer / FlashDuration : 0f;
            bool atRest = t >= 1f && flash <= 0f;
            if (atRest && _bloomsAtRest)
                return;

            float brightness = t * (1f + (FlashBrightness - 1f) * flash);
            float widthScale = 1f + (FlashWidth - 1f) * flash;

            List<TubeBloomPrePassLight> gone = null;
            foreach (var pair in _blooms)
            {
                var bloom = pair.Key;
                if (bloom == null)
                {
                    (gone ?? (gone = new List<TubeBloomPrePassLight>())).Add(bloom);
                    continue;
                }

                var (color, width) = pair.Value;
                if (atRest)
                {
                    bloom.color = color;
                    bloom.width = width;
                    continue;
                }

                bloom.enabled = t > 0f;
                bloom.color = new Color(color.r, color.g, color.b, color.a * brightness);
                bloom.width = width * widthScale;
            }

            if (gone != null)
                foreach (var bloom in gone)
                    _blooms.Remove(bloom);

            _bloomsAtRest = atRest;
        }

        public const string CurveFastSlow = "Fast then slow";
        public const string CurveLinear = "Linear";
        public const string CurveSlowFast = "Slow then fast";
        public static readonly string[] Curves = { CurveFastSlow, CurveLinear, CurveSlowFast };

        // x : avancement du mouvement (0 → 1), renvoie la part de lame déjà sortie (ou rentrée).
        private static float Ease(float x, string curve)
        {
            x = Mathf.Clamp01(x);
            switch (curve)
            {
                case CurveLinear:
                    return x;
                case CurveSlowFast:
                    return x * x * x * x;
                default:
                    float inv = 1f - x;
                    return 1f - inv * inv * inv * inv;
            }
        }

        // Éteint les traînées pendant l'animation : elles ne suivent pas l'échelle du modèle.
        // Les halos, eux, sont gérés par UpdateBlooms.
        private void HideEffects()
        {
            Saber.GetComponentsInChildren(true, _trailBuffer);
            foreach (var trail in _trailBuffer)
                DisableBehaviour(trail);
        }

        private void DisableBehaviour(Behaviour behaviour)
        {
            if (behaviour != null && behaviour.enabled)
            {
                behaviour.enabled = false;
                _disabledByUs.Add(behaviour);
            }
        }

        private void RestoreEffects()
        {
            foreach (var behaviour in _disabledByUs)
            {
                if (behaviour != null)
                    behaviour.enabled = true;
            }
            _disabledByUs.Clear();
        }

        public void Dispose()
        {
            if (_audio != null)
                Object.Destroy(_audio.gameObject);
        }
    }
}
