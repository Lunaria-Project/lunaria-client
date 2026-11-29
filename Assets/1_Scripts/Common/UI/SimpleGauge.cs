using UnityEngine;

namespace Lunaria
{
    public class SimpleGauge : UnityEngine.UI.Slider
    {
        public enum TextFormatType
        {
            Percent,     // 50%
            ValueAndMax, // {0}/{1}
        }

        [SerializeField] private Text[] _valueTexts;
        [SerializeField] private TextFormatType _textFormatType = TextFormatType.Percent;

        private const float PercentMultiplier = 100f;

        protected override void Set(float input, bool sendCallback = true)
        {
            base.Set(input, sendCallback);
            RefreshValueTexts();
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            RefreshValueTexts();
        }
#endif

        private void RefreshValueTexts()
        {
            if (_valueTexts == null) return;

            var valueText = _textFormatType switch
            {
                TextFormatType.Percent     => $"{Mathf.RoundToInt(normalizedValue * PercentMultiplier)}%",
                TextFormatType.ValueAndMax => $"{value:0.##}/{maxValue:0.##}",
                _                          => string.Empty,
            };
            _valueTexts.SetTexts(valueText);
        }
    }
}
