using TMPro;
using UnityEngine;

namespace Template.Features.UIExtensions
{
    public class BarWithText : MonoBehaviour, IView
    {
        [SerializeField] private TextMeshProUGUI _text;
        [SerializeField] private Bar _bar;
        
        public void UpdateText(string text) => _text.text = text;
        
        public void UpdateSlider(float sliderValue) => _bar.UpdateValue(sliderValue);
        public void SetFillerColor(Color color) => _bar.SetFillerColor(color);
    }
}