using Game.GameCore.Features.VFX.Abstract;
using UnityEngine;

namespace Game.GameCore.Features.VFX
{
    /// <summary>Стандартный VFX на ParticleSystem (с дочерними системами).</summary>
    public class VFXView : BaseVFXViewWithoutData
    {
        private static readonly int ColorId = Shader.PropertyToID("_Color");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private ParticleSystem _particleSystem;

        private ParticleSystem[] _systems;
        private ParticleSystem.MinMaxGradient[] _originalColors;
        private ParticleSystemRenderer[] _renderers;
        private MaterialPropertyBlock _block;
        private bool _colorChanged;
        private bool _blockApplied;
        private float _cachedDuration = -1f;

        private void EnsureCache()
        {
            if (_systems != null)
                return;

            // _particleSystem включается в GetComponentsInChildren, поэтому отдельно его не обрабатываем
            _systems = _particleSystem.GetComponentsInChildren<ParticleSystem>(true);
            _originalColors = new ParticleSystem.MinMaxGradient[_systems.Length];
            for (int i = 0; i < _systems.Length; i++)
                _originalColors[i] = _systems[i].main.startColor;
        }

        public override void Play()
        {
            _particleSystem.Play(true);
        }

        public override void Pause()
        {
            _particleSystem.Pause(true);
        }

        public override void SetColor(Color color)
        {
            EnsureCache();
            _colorChanged = true;

            foreach (var system in _systems)
            {
                var main = system.main;
                main.startColor = color;
            }
        }

        /// <summary>Как SetColor, но ещё красит материалы (_Color и _EmissionColor) через MaterialPropertyBlock.</summary>
        public void SetColorWithEmission(Color color)
        {
            SetColor(color);

            _renderers ??= _particleSystem.GetComponentsInChildren<ParticleSystemRenderer>(true);
            _block ??= new MaterialPropertyBlock();

            foreach (var renderer in _renderers)
            {
                var material = renderer.sharedMaterial;
                if (material == null)
                    continue;

                renderer.GetPropertyBlock(_block);

                if (material.HasProperty(ColorId))
                    _block.SetColor(ColorId, color);

                if (material.HasProperty(EmissionColorId))
                {
                    Color emission = material.GetColor(EmissionColorId);
                    float intensity = Mathf.Max(emission.r, emission.g, emission.b);
                    _block.SetColor(EmissionColorId, color * intensity);
                }

                renderer.SetPropertyBlock(_block);
            }

            _blockApplied = true;
        }

        public override void ResetState()
        {
            base.ResetState();
            EnsureCache();

            _particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            if (_colorChanged)
            {
                for (int i = 0; i < _systems.Length; i++)
                {
                    var main = _systems[i].main;
                    main.startColor = _originalColors[i];
                }

                _colorChanged = false;
            }

            if (_blockApplied)
            {
                foreach (var renderer in _renderers)
                    renderer.SetPropertyBlock(null);

                _blockApplied = false;
            }
        }

        public override float GetDuration()
        {
            if (_cachedDuration >= 0f)
                return _cachedDuration;

            EnsureCache();

            float max = 0f;
            foreach (var system in _systems)
            {
                var main = system.main;
                if (main.loop)
                    continue;

                float total = main.duration + MaxValue(main.startDelay) + MaxValue(main.startLifetime);
                if (total > max)
                    max = total;
            }

            _cachedDuration = max;
            return max;
        }

        private static float MaxValue(ParticleSystem.MinMaxCurve curve)
        {
            switch (curve.mode)
            {
                case ParticleSystemCurveMode.Constant: return curve.constant;
                case ParticleSystemCurveMode.TwoConstants: return curve.constantMax;
                default: return curve.curveMultiplier;
            }
        }
    }
}
