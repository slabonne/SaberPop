using System.Collections.Generic;
using System.ComponentModel;
using BeatSaberMarkupLanguage.Attributes;
using BeatSaberMarkupLanguage.Components.Settings;
using SaberPop.Gameplay;
using SaberPop.Configuration;
using UnityEngine;

namespace SaberPop.UI
{
    // Valeurs affichées par settings.bsml, partagées par l'onglet Mods et le bouton du menu principal.
    internal class SettingsHost : INotifyPropertyChanged
    {
        // Prévient BSML quand une valeur affichée change (ex. « Sortie auto » grisée si les sabres démarrent sortis).
        public event PropertyChangedEventHandler PropertyChanged;

        // Chaque abonné est prévenu à part : si une vue BSML abonnée n'existe plus ou n'est pas encore prête
        // (ex. l'onglet Mods), son erreur ne doit pas casser l'écran qui change la valeur.
        private void Notify(string name)
        {
            var handlers = PropertyChanged;
            if (handlers == null)
                return;
            var args = new PropertyChangedEventArgs(name);
            foreach (PropertyChangedEventHandler handler in handlers.GetInvocationList())
            {
                try
                {
                    handler(this, args);
                }
                catch (System.Exception ex)
                {
                    Plugin.Log.Debug($"Ignored error while refreshing '{name}': {ex.Message}");
                }
            }
        }

        public const string Resource = "SaberPop.UI.settings.bsml";

        private readonly PluginConfig _config;

        public SettingsHost(PluginConfig config)
        {
            _config = config;
        }

        [UIValue("enabled")]
        internal bool Enabled
        {
            get => _config.Enabled;
            set
            {
                // BSML réapplique la valeur actuelle en construisant l'écran : rien à faire dans ce cas.
                if (_config.Enabled == value)
                    return;
                _config.Enabled = value;
                Notify(nameof(ModEnabled));
                Notify(nameof(AutoDrawAvailable));
            }
        }

        // Tous les autres réglages sont grisés quand le mod est désactivé.
        [UIValue("ModEnabled")]
        internal bool ModEnabled => _config.Enabled;

        private const string ChoiceStartIn = "Hidden";
        private const string ChoiceStartOut = "Drawn";

        [UIValue("start-choices")]
        internal List<object> StartChoices { get; } = new List<object> { ChoiceStartIn, ChoiceStartOut };

        [UIValue("start-sabers")]
        internal string StartSabers
        {
            get => _config.StartSabers == PluginConfig.StartOut ? ChoiceStartOut : ChoiceStartIn;
            set
            {
                string start = value == ChoiceStartOut ? PluginConfig.StartOut : PluginConfig.StartIn;
                if (_config.StartSabers == start)
                    return;
                _config.StartSabers = start;
                Notify(nameof(AutoDrawAvailable));
            }
        }

        // La sortie auto n'a de sens que si les sabres démarrent rangés (Hidden).
        [UIValue("AutoDrawAvailable")]
        internal bool AutoDrawAvailable => _config.Enabled && _config.StartSabers != PluginConfig.StartOut;

        [UIValue("keep-handle")]
        internal bool KeepHandle
        {
            get => _config.KeepHandleVisible;
            set => _config.KeepHandleVisible = value;
        }

        [UIValue("curve-choices")]
        internal List<object> CurveChoices { get; } = new List<object>(Gameplay.SaberHolster.Curves);

        [UIValue("curve")]
        internal string Curve
        {
            get => _config.AnimationCurve;
            set => _config.AnimationCurve = value;
        }

        [UIValue("duration")]
        internal float Duration
        {
            get => _config.AnimationDuration;
            set => _config.AnimationDuration = Mathf.Round(value * 10f) / 10f;
        }

        // Deux listes : la catégorie (Lightsaber, Light Blade, Saber, Sword, Heavy Sword), puis le style dans cette catégorie.
        [UIValue("category-choices")]
        internal List<object> CategoryChoices { get; } = new List<object>(SoundLibrary.Categories);

        [UIComponent("style-list")]
        private ListSetting _styleList = null;

        [UIValue("sound-category")]
        internal string SoundCategory
        {
            get => SoundLibrary.CategoryOf(_config.SoundStyle);
            set
            {
                ChangeCategory(value);
                RefreshStyleList(_styleList);
            }
        }

        // Change de catégorie : prend le premier style de la nouvelle catégorie et le fait entendre.
        internal void ChangeCategory(string category)
        {
            if (SoundLibrary.CategoryOf(_config.SoundStyle) == category)
                return;
            var names = SoundLibrary.NamesIn(category);
            if (names.Count == 0)
                return;
            SoundStyle = (string)names[0];
        }

        // Remplit la liste des styles avec ceux de la catégorie choisie.
        internal void RefreshStyleList(ListSetting list)
        {
            if (list == null)
                return;
            list.Values = SoundLibrary.NamesIn(SoundLibrary.CategoryOf(_config.SoundStyle));
            list.Value = _config.SoundStyle;
        }

        [UIValue("sound-choices")]
        internal List<object> SoundChoices => SoundLibrary.NamesIn(SoundLibrary.CategoryOf(_config.SoundStyle));

        // Un seul style pour les deux sons : on fait entendre le son de sortie quand on le change.
        [UIValue("sound-style")]
        internal string SoundStyle
        {
            get => _config.SoundStyle;
            set
            {
                _config.SoundStyle = value;
                PlayPreview(Gameplay.SoundLibrary.GetOpen(value));
            }
        }

        // Fait entendre le son choisi dans le menu.
        private AudioSource _preview;

        internal void PlayPreview(AudioClip clip)
        {
            if (clip == null)
                return;
            if (_preview == null)
            {
                var go = new GameObject("SaberPopPreview");
                _preview = go.AddComponent<AudioSource>();
                _preview.playOnAwake = false;
                _preview.spatialBlend = 0f;
            }
            _preview.Stop();
            _preview.clip = clip;
            _preview.volume = Mathf.Clamp01(_config.SoundVolume);
            _preview.Play();
        }

        [UIValue("vibration")]
        internal bool Vibration
        {
            get => _config.Vibration;
            set => _config.Vibration = value;
        }

        [UIValue("auto-draw")]
        internal bool AutoDraw
        {
            get => _config.AutoDraw;
            set => _config.AutoDraw = value;
        }

        [UIValue("auto-draw-lead")]
        internal float AutoDrawLead
        {
            get => _config.AutoDrawLead;
            set => _config.AutoDrawLead = Mathf.Round(value * 10f) / 10f;
        }

        [UIValue("volume")]
        internal int Volume
        {
            get => Mathf.RoundToInt(_config.SoundVolume * 100f);
            set => _config.SoundVolume = Mathf.Clamp01(value / 100f);
        }

        [UIAction("format-seconds")]
        internal string FormatSeconds(float value) => value.ToString("0.0") + " s";

        [UIAction("format-percent")]
        internal string FormatPercent(int value) => value + " %";
    }
}
