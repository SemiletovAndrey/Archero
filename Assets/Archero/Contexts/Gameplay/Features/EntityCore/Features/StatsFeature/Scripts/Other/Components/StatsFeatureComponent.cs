using System;
using System.Collections.Generic;
using Contexts.Scripts.Utilities.Reactive;
using UnityEngine;

namespace Gameplay.Features.EntityCore.Features.StatsFeature
{
    public sealed class StatModifier
    {
        public ModifierType Type { get; }
        public float Value { get; }

        public StatModifier(ModifierType type, float value)
        {
            Type = type;
            Value = value;
        }
    }

    public sealed class Stat
    {
        private readonly List<StatModifier> _modifiers = new();
        private readonly ReactiveVariable<float> _value = new();
        private float _base;

        public IReadOnlyVariable<float> Value => _value;

        public Stat(float baseValue)
        {
            _base = baseValue;
            Recalculate();
        }

        public float Base
        {
            get => _base;
            set
            {
                _base = value;
                Recalculate();
            }
        }

        public IDisposable AddModifier(StatModifier modifier)
        {
            _modifiers.Add(modifier);
            Recalculate();
            return new DisposableAction(() =>
            {
                _modifiers.Remove(modifier);
                Recalculate();
            });
        }

        private void Recalculate()
        {
            float flat = 0, percentAdd = 0, percentMult = 1;

            foreach (StatModifier m in _modifiers)
            {
                switch (m.Type)
                {
                    case ModifierType.Flat: flat += m.Value; break;
                    case ModifierType.PercentAdd: percentAdd += m.Value; break;
                    case ModifierType.PercentMult: percentMult *= 1 + m.Value; break;
                }
            }

            _value.Value = Mathf.Max(0f, (_base + flat) * (1 + percentAdd) * percentMult);
        }
    }

    public sealed class DisposableAction : IDisposable
    {
        private Action _action;
        public DisposableAction(Action action) => _action = action;

        public void Dispose()
        {
            _action?.Invoke();
            _action = null;
        }
    }

    public class Stats
    {
        private readonly Dictionary<StatType, Stat> _stats = new();

        public Stats Add(StatType type, float baseValue)
        {
            _stats[type] = new Stat(baseValue);
            return this;
        }

        public Stat Get(StatType type) => _stats[type];
        
        public bool TryGet(StatType type, out Stat stat) => _stats.TryGetValue(type, out stat);
    }
}