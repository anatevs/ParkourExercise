using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class DashCooldownView : MonoBehaviour
    {
        [SerializeField]
        private Slider _cooldownSlider;

        [SerializeField]
        private TMP_Text _valueText;

        public void SetCooldownValue(float value, string valueText)
        {
            _cooldownSlider.value = value;
            _valueText.text = valueText;
        }
    }
}