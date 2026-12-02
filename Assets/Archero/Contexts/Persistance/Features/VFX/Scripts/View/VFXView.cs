using System;
using Cysharp.Threading.Tasks;
using Game.GameCore.Features.VFX.Abstract;
using UnityEngine;

namespace Game.GameCore.Features.VFX
{
    public class VFXView : BaseVFXViewWithoutData
    {
        [SerializeField] private ParticleSystem _particleSystem;
        
        public VFXType VFXType { get; set; }
        
        public void PlayVFX()
        {
            _particleSystem.Play();
        }

        public void SetColor(Color color)
        {
            var main = _particleSystem.main;
            main.startColor = color;
            
            var children = _particleSystem.GetComponentsInChildren<ParticleSystem>();
            foreach (var child in children)
            {
                var childMain = child.main;
                childMain.startColor = color;
            }
        }

        public void SetColorWithEmission(Color color)
        {
            var main = _particleSystem.main;
            main.startColor = color;
    
            var children = _particleSystem.GetComponentsInChildren<ParticleSystem>();
            foreach (var child in children)
            {
                var childMain = child.main;
                childMain.startColor = color;
            }
            
            var renderers = _particleSystem.GetComponentsInChildren<Renderer>();
            foreach (var renderer in renderers)
            {
                foreach (var material in renderer.materials)
                {
                    if (material.HasProperty("_Color"))
                    {
                        material.SetColor("_Color", color);
                    }

                    if (material.HasProperty("_EmissionColor"))
                    {
                        Color originalEmission = material.GetColor("_EmissionColor");
                        float intensity = Mathf.Max(originalEmission.r, originalEmission.g, originalEmission.b);
                        material.SetColor("_EmissionColor", color * intensity);
                    }
                }
            }
        }

        public virtual void Pause()
        {
            
        }

        public virtual void Reset()
        {
            
        }

        public override float GetDuration()
        {
            if (!_particleSystem.main.loop)
            {
                float duration = _particleSystem.main.duration + _particleSystem.main.startLifetime.constantMax;
                return duration;
            }

            return 0;
        }
    }
}