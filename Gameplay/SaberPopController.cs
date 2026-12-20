using System;
using SaberPop.Configuration;
using SiraUtil.Logging;
using UnityEngine;
using UnityEngine.XR;
using Zenject;

namespace SaberPop.Gameplay
{
    // Cœur du mod : au début de chaque map les deux sabres sont rangés.
    // Y (ou X) sur la manette gauche sort ou range le sabre gauche, B (ou A) à droite le sabre droit.
    internal class SaberPopController : IInitializable, ITickable, IDisposable
    {
        private readonly SaberManager _saberManager;
        private readonly PluginConfig _config;
        private readonly SiraLog _log;
        private readonly IGamePause _gamePause;
        private readonly AudioTimeSyncController _audioTime;
        private readonly IReadonlyBeatmapData _beatmapData;

        // Sortie auto : moment (temps de la chanson, en s) où sortir chaque sabre. Infini = jamais.
        private float _autoLeftTime = float.PositiveInfinity;
        private float _autoRightTime = float.PositiveInfinity;

        private SaberHolster _left;
        private SaberHolster _right;
        private AudioClip _igniteClip;
        private AudioClip _retractClip;

        public SaberPopController(SaberManager saberManager, PluginConfig config, SiraLog log, [InjectOptional] IGamePause gamePause,
            [InjectOptional] AudioTimeSyncController audioTime, [InjectOptional] IReadonlyBeatmapData beatmapData)
        {
            _audioTime = audioTime;
            _beatmapData = beatmapData;
            _saberManager = saberManager;
            _config = config;
            _log = log;
            _gamePause = gamePause;
        }

        public void Initialize()
        {
            _igniteClip = SoundLibrary.GetOpen(_config.SoundStyle);
            _retractClip = SoundLibrary.GetClose(_config.SoundStyle);

            _left = new SaberHolster(_saberManager.leftSaber, XRNode.LeftHand, _igniteClip, _retractClip, _config);
            _right = new SaberHolster(_saberManager.rightSaber, XRNode.RightHand, _igniteClip, _retractClip, _config);

            // Sortie auto ignorée si les sabres démarrent déjà sortis (Drawn).
            if (_config.AutoDraw && _config.StartSabers != PluginConfig.StartOut)
                SetupAutoDraw();

            _log.Info($"Sabers at start: {_config.StartSabers}.");
        }

        public void Tick()
        {
            bool paused = _gamePause != null && _gamePause.isPaused;
            float duration = Mathf.Clamp(_config.AnimationDuration, 0.1f, 2f);
            _left?.Tick(paused, duration);
            _right?.Tick(paused, duration);

            if (!paused)
                CheckAutoDraw();
        }

        // Cherche le premier bloc de chaque couleur : rouge (ColorA) pour la gauche, bleu (ColorB) pour la droite.
        private void SetupAutoDraw()
        {
            if (_beatmapData == null || _audioTime == null)
            {
                _log.Warn("Auto draw unavailable: map data not found.");
                return;
            }

            float firstLeft = float.PositiveInfinity, firstRight = float.PositiveInfinity;
            foreach (var note in _beatmapData.GetBeatmapDataItems<NoteData>(0))
            {
                if (note.colorType == ColorType.ColorA && note.time < firstLeft) firstLeft = note.time;
                else if (note.colorType == ColorType.ColorB && note.time < firstRight) firstRight = note.time;
            }

            // La sortie démarre assez tôt pour que la lame soit entièrement sortie AutoDrawLead secondes avant le bloc.
            float lead = Mathf.Clamp(_config.AutoDrawLead, 0f, 3f) + Mathf.Clamp(_config.AnimationDuration, 0.1f, 2f);
            _autoLeftTime = firstLeft - lead;
            _autoRightTime = firstRight - lead;
            _log.Info($"Auto draw: left at {_autoLeftTime:0.00} s, right at {_autoRightTime:0.00} s.");
        }

        private void CheckAutoDraw()
        {
            if (_audioTime == null)
                return;
            float now = _audioTime.songTime;
            if (now >= _autoLeftTime)
            {
                _autoLeftTime = float.PositiveInfinity;   // une seule fois par map
                _left?.Draw();
            }
            if (now >= _autoRightTime)
            {
                _autoRightTime = float.PositiveInfinity;
                _right?.Draw();
            }
        }

        // Vrai si le joueur appuie sur un bouton du mod : sert à ne pas mettre le jeu en pause.
        public bool IsModButtonPressed()
        {
            return SaberHolster.IsButtonPressed(XRNode.LeftHand)
                || SaberHolster.IsButtonPressed(XRNode.RightHand);
        }

        public bool CanCut(Saber saber)
        {
            if (_left != null && _left.Saber == saber) return _left.Drawn;
            if (_right != null && _right.Saber == saber) return _right.Drawn;
            return true;
        }

        public void Dispose()
        {
            _left?.Dispose();
            _right?.Dispose();
        }
    }
}
