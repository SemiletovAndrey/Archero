using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.Features.Abilities
{
    public class AbilityIcon : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private Transform _levelParent;
        [SerializeField] private TextMeshProUGUI _level;

        public void HideLevel()
        {
            _levelParent.gameObject.SetActive(false);
        }
        
        public void ShowLevel()
        {
            _levelParent.gameObject.SetActive(true);
        }

        public void SetIcon(Sprite sprite)
        {
            _icon.sprite = sprite;
        }

        public void SetLevel(string level)
        {
            _level.text = level;
        }
    }
}