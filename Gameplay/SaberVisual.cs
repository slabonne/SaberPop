using System.Collections.Generic;
using UnityEngine;

namespace SaberPop.Gameplay
{
    // Anime le modèle visible d'un sabre (sabre de base ou custom).
    // Deux modes :
    //  - sabre entier : tout le modèle s'étire depuis la poignée ;
    //  - lame seule (option « Manche toujours visible ») : le manche reste affiché, seules les pièces de la lame
    //    s'étirent. Les pièces sont triées selon leur position le long du sabre. Si le sabre est d'un seul tenant
    //    (pas de pièce « manche » séparée), on revient au mode sabre entier.
    //
    // Pour la lame seule, chaque pièce de lame est placée sous un « pivot » posé à la poignée et orienté comme
    // le sabre. On étire ce pivot : la lame grandit depuis la poignée, le long du sabre, quelle que soit
    // l'orientation propre de la pièce.
    internal class SaberVisual
    {
        // Le sabre fait environ 1 unité de long dans l'espace du modèle (0 = bas de la poignée, 1 = pointe).
        // Une pièce qui ne dépasse pas ce seuil est considérée comme faisant partie du manche.
        private const float HandleMaxZ = 0.3f;
        private const string PivotName = "SaberPopBladePivot";

        private readonly Transform _model;
        private readonly Vector3 _modelBaseScale;
        private readonly HashSet<Renderer> _classified = new HashSet<Renderer>();
        private readonly List<Renderer> _rendererBuffer = new List<Renderer>();
        private readonly HashSet<Transform> _bladeTransforms = new HashSet<Transform>();
        private readonly Dictionary<Transform, Transform> _pivotByParent = new Dictionary<Transform, Transform>();
        private readonly HashSet<Transform> _pivots = new HashSet<Transform>();
        private int _handleCount;

        public SaberVisual(Transform model)
        {
            _model = model;
            _modelBaseScale = model.localScale;
        }

        public bool IsValid => _model != null;

        private bool CanSplit => _handleCount > 0 && _bladeTransforms.Count > 0;

        // Cherche les nouvelles pièces (les sabres custom se chargent parfois après le début de la map).
        public void Rescan()
        {
            if (_model == null)
                return;

            int before = _classified.Count;
            _model.GetComponentsInChildren(true, _rendererBuffer);
            foreach (var renderer in _rendererBuffer)
            {
                if (renderer == null || _classified.Contains(renderer))
                    continue;
                if (!(renderer is MeshRenderer) && !(renderer is SkinnedMeshRenderer))
                    continue;

                _classified.Add(renderer);
                float maxZ = MaxZInModelSpace(renderer);
                bool handle = maxZ <= HandleMaxZ;
                if (handle)
                    _handleCount++;
                else
                    AddBladePart(renderer.transform);
                Plugin.Log.Debug($"[{_model.parent?.name}] part '{renderer.name}': top at z={maxZ:0.00} → {(handle ? "hilt" : "blade")}");
            }

            if (_classified.Count != before)
                Plugin.Log.Info($"[{_model.parent?.name}] {_handleCount} hilt part(s), {_bladeTransforms.Count} blade part(s). Hilt separable: {(CanSplit ? "yes" : "no")}.");
        }

        // progress : 0 = rangé, 1 = sorti (déjà adouci).
        public void Apply(float progress, bool bladeOnly)
        {
            if (_model == null)
                return;

            bool split = bladeOnly && CanSplit;
            Vector3 stretch = progress <= 0f ? Vector3.zero : new Vector3(1f, 1f, progress);

            if (split)
            {
                _model.localScale = _modelBaseScale;
                SetPivotScale(stretch);
            }
            else
            {
                SetPivotScale(Vector3.one);
                _model.localScale = Vector3.Scale(_modelBaseScale, stretch);
            }
        }

        private void SetPivotScale(Vector3 scale)
        {
            foreach (var pivot in _pivots)
            {
                if (pivot != null)
                    pivot.localScale = scale;
            }
        }

        private void AddBladePart(Transform t)
        {
            // Si un parent de cette pièce est déjà une pièce de lame, l'enfant suit tout seul.
            for (var p = t.parent; p != null && p != _model; p = p.parent)
            {
                if (_bladeTransforms.Contains(p))
                    return;
            }

            // Pièces déjà enregistrées qui sont des enfants de celle-ci : le parent suffit.
            _bladeTransforms.RemoveWhere(other => other == null || other.IsChildOf(t));
            _bladeTransforms.Add(t);

            Transform parent = t.parent;
            if (parent == null)
                return;

            // Si la pièce est déjà sous un de nos pivots, rien à faire.
            if (_pivots.Contains(parent))
                return;

            if (!_pivotByParent.TryGetValue(parent, out var pivot) || pivot == null)
            {
                pivot = new GameObject(PivotName).transform;
                pivot.SetParent(parent, false);
                // Posé à la poignée (origine du modèle), orienté comme le sabre.
                pivot.SetPositionAndRotation(_model.position, _model.rotation);
                pivot.localScale = Vector3.one;
                _pivotByParent[parent] = pivot;
                _pivots.Add(pivot);
            }

            // Le pivot est à l'échelle 1 au moment du rattachement pour ne pas déformer la pièce.
            Vector3 saved = pivot.localScale;
            pivot.localScale = Vector3.one;
            t.SetParent(pivot, true);
            pivot.localScale = saved;
        }

        // Position la plus haute de la pièce le long du sabre, dans l'espace du modèle à son échelle d'origine.
        // Calculée à la main pour ne pas dépendre de l'échelle actuelle du modèle ou des pivots (qui peut être à zéro).
        private float MaxZInModelSpace(Renderer renderer)
        {
            Matrix4x4 m = Matrix4x4.identity;
            for (var t = renderer.transform; t != null && t != _model; t = t.parent)
            {
                Vector3 scale = _pivots.Contains(t) ? Vector3.one : t.localScale;
                m = Matrix4x4.TRS(t.localPosition, t.localRotation, scale) * m;
            }

            Bounds b = renderer.localBounds;
            Vector3 min = b.min, max = b.max;
            float maxZ = float.MinValue;
            for (int i = 0; i < 8; i++)
            {
                var corner = new Vector3((i & 1) == 0 ? min.x : max.x, (i & 2) == 0 ? min.y : max.y, (i & 4) == 0 ? min.z : max.z);
                maxZ = Mathf.Max(maxZ, m.MultiplyPoint3x4(corner).z);
            }
            return maxZ;
        }
    }
}
