using System.Collections.Generic;
using System.Linq;

namespace Gameplay.Features.Abilities
{
    public class AbilitiesList
    {
        private readonly List<Ability> _abilities = new();

        public IReadOnlyList<Ability> All => _abilities;

        public void Add(Ability ability)
        {
            _abilities.Add(ability);
            ability.Activate();
        }

        public bool Remove(Ability ability)
        {
            if (!_abilities.Remove(ability))
                return false;

            ability.Dispose();
            return true;
        }

        public int CountOf(string id) => _abilities.Count(a => a.ID == id);

        public void Clear()
        {
            foreach (Ability a in _abilities) a.Dispose();
            _abilities.Clear();
        }
    }
}