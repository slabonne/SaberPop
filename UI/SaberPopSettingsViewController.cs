using System.Collections.Generic;
using BeatSaberMarkupLanguage.Attributes;
using BeatSaberMarkupLanguage.Components.Settings;
using BeatSaberMarkupLanguage.ViewControllers;
using Zenject;

namespace SaberPop.UI
{
    // Écran des réglages ouvert depuis le bouton « SaberPop » du menu principal.
    // Même principe que Trick Saber : un BSMLResourceViewController avec une vue « scrollable-settings-container ».
    // Les valeurs viennent de SettingsHost, partagé avec l'onglet Mods.
    internal class SaberPopSettingsViewController : BSMLResourceViewController
    {
        [Inject] private readonly SettingsHost _host = null;

        public override string ResourceName => "SaberPop.UI.menu-view.bsml";

        [UIValue("enabled")]
        private bool Enabled
        {
            get => _host.Enabled;
            set
            {
                if (_host.Enabled == value)
                    return;
                _host.Enabled = value;
                NotifyPropertyChanged(nameof(ModEnabled));
                NotifyPropertyChanged(nameof(AutoDrawAvailable));
            }
        }

        [UIValue("ModEnabled")]
        private bool ModEnabled => _host.ModEnabled;

        [UIValue("start-choices")]
        private List<object> StartChoices => _host.StartChoices;

        [UIValue("start-sabers")]
        private string StartSabers
        {
            get => _host.StartSabers;
            set
            {
                if (_host.StartSabers == value)
                    return;
                _host.StartSabers = value;
                NotifyPropertyChanged(nameof(AutoDrawAvailable));
            }
        }

        [UIValue("AutoDrawAvailable")]
        private bool AutoDrawAvailable => _host.AutoDrawAvailable;

        [UIValue("keep-handle")]
        private bool KeepHandle { get => _host.KeepHandle; set => _host.KeepHandle = value; }

        [UIValue("curve-choices")]
        private List<object> CurveChoices => _host.CurveChoices;

        [UIValue("curve")]
        private string Curve { get => _host.Curve; set => _host.Curve = value; }

        [UIValue("duration")]
        private float Duration { get => _host.Duration; set => _host.Duration = value; }

        [UIValue("category-choices")]
        private List<object> CategoryChoices => _host.CategoryChoices;

        [UIComponent("style-list")]
        private ListSetting _styleList = null;

        [UIValue("sound-category")]
        private string SoundCategory
        {
            get => _host.SoundCategory;
            set
            {
                _host.ChangeCategory(value);
                _host.RefreshStyleList(_styleList);
            }
        }

        [UIValue("sound-choices")]
        private List<object> SoundChoices => _host.SoundChoices;

        [UIValue("sound-style")]
        private string SoundStyle { get => _host.SoundStyle; set => _host.SoundStyle = value; }

        [UIValue("vibration")]
        private bool Vibration { get => _host.Vibration; set => _host.Vibration = value; }

        [UIValue("auto-draw")]
        private bool AutoDraw { get => _host.AutoDraw; set => _host.AutoDraw = value; }

        [UIValue("auto-draw-lead")]
        private float AutoDrawLead { get => _host.AutoDrawLead; set => _host.AutoDrawLead = value; }

        [UIValue("volume")]
        private int Volume { get => _host.Volume; set => _host.Volume = value; }

        [UIAction("format-seconds")]
        private string FormatSeconds(float value) => _host.FormatSeconds(value);

        [UIAction("format-percent")]
        private string FormatPercent(int value) => _host.FormatPercent(value);
    }
}
