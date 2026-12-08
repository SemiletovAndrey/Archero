using System;
using System.Collections.Generic;
using Gameplay.Features.TeamsFeature;
using Template.Features.UIExtensions;
using UnityEngine;

namespace Gameplay.Features.EntityCore.Features.LifeCycle
{
    public class EntitiesHealthDisplay : SpawnableElementsListView<BarWithText>, IEntitiesHealthDisplay
    {
        [Serializable]
        private struct BarEntry
        {
            public BarType Type;
            public BarWithText Prefab;
        }

        [SerializeField] private List<BarEntry> _barPrefabs;

        private readonly Dictionary<BarWithText, Transform> _targets = new();
        private readonly List<BarWithText> _orphans = new();

        private Camera _camera;

        private void Awake()
        {
            _camera = Camera.main;
        }

        public BarWithText CreateFor(BarType type, Transform followTarget)
        {
            BarWithText bar = null;
            foreach (BarEntry entry in _barPrefabs)
                if (entry.Type == type)
                    bar = Create(entry.Prefab);

            if (bar != null)
            {
                _targets[bar] = followTarget;
                return bar;
            }

            throw new KeyNotFoundException($"No health bar prefab for {type}");
        }
        
        public new void Release(BarWithText bar)
        {
            _targets.Remove(bar);
            base.Release(bar);
        }

        private void LateUpdate()
        {
            foreach (KeyValuePair<BarWithText, Transform> pair in _targets)
            {
                if (pair.Value == null)
                {
                    _orphans.Add(pair.Key);
                    continue;
                }

                pair.Key.transform.position = _camera.WorldToScreenPoint(pair.Value.position);
            }

            foreach (BarWithText bar in _orphans)
                Release(bar);

            _orphans.Clear();
        }
    }
}