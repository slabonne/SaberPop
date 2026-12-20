using System.Runtime.CompilerServices;
using IPA.Config.Stores;

[assembly: InternalsVisibleTo(GeneratedStore.AssemblyVisibilityTarget)]

namespace SaberPop.Configuration
{
    // Sauvegardé dans UserData\SaberPop.json. Le menu BSML (étape 3) modifiera ces valeurs.
    internal class PluginConfig
    {
        public static PluginConfig Instance { get; set; }

        // Active la fonction : sabres rangés au début de chaque map, X/A pour les sortir.
        public virtual bool Enabled { get; set; } = true;

        // État des sabres au lancement de la map : "In" (rangés) ou "Out" (déjà sortis).
        public virtual string StartSabers { get; set; } = StartIn;

        public const string StartIn = "In";
        public const string StartOut = "Out";

        // Garde le manche affiché quand le sabre est rangé : seule la lame sort et rentre.
        public virtual bool KeepHandleVisible { get; set; } = false;

        // Courbe de l'animation : "Fast then slow", "Linear" ou "Slow then fast".
        public virtual string AnimationCurve { get; set; } = "Fast then slow";

        // Durée de l'animation de sortie / rangement, en secondes.
        public virtual float AnimationDuration { get; set; } = 0.5f;

        // Style de son : choisit à la fois le son de sortie et celui de rangement (voir SoundLibrary pour la liste).
        public virtual string SoundStyle { get; set; } = "Classic Jedi";

        // Vibration de la manette quand on sort ou range le sabre.
        public virtual bool Vibration { get; set; } = true;

        // Sortie auto : chaque sabre sort tout seul juste avant le premier bloc de sa couleur.
        public virtual bool AutoDraw { get; set; } = false;

        // Sortie auto : la lame est entièrement sortie ce nombre de secondes avant l'arrivée du premier bloc.
        public virtual float AutoDrawLead { get; set; } = 0.3f;

        // Volume du son de sabre laser (0 = muet, 1 = max).
        public virtual float SoundVolume { get; set; } = 0.7f;
    }
}
