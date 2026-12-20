using UnityEngine;

namespace Lunaria
{
    public class Text : TMPro.TextMeshProUGUI
    {
        private const string UnlocalizedPrefix = "_";

        private bool _isTextAssigned;

        public override string text
        {
            get => base.text;
            set
            {
                _isTextAssigned = true;
                base.text = value;
            }
        }

        protected override void Start()
        {
            base.Start();
            if (!Application.isPlaying) return;
            if (_isTextAssigned) return;
            if (string.IsNullOrEmpty(base.text)) return;

            base.text = UnlocalizedPrefix + base.text;
        }

        // TMP 원본 SetText는 거치지 않는다.
        public new void SetText(string sourceText)
        {
            text = sourceText;
        }

        public void SetText(LocalKey key)
        {
            if (!GameData.Instance.TryGetLocalization(key.Value, out var localization)) return;

            text = GlobalManager.Instance.LocalType switch
            {
                GameData.LocalType.Ko => localization.Ko,
                GameData.LocalType.En => localization.En,
                GameData.LocalType.Ja => localization.Ja,
                _                     => localization.Ko,
            };
        }
    }
}
