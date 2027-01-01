using UnityEngine;

[RequireComponent(typeof(Lunaria.Text))]
public class LocalizationText : MonoBehaviour
{
    [SerializeField] private string _key;

    private Lunaria.Text _text;

    protected void Start()
    {
        _text = GetComponent<Lunaria.Text>();
        ApplyLocalization();
        GameData.Instance.OnLocalTypeChanged -= ApplyLocalization;
        GameData.Instance.OnLocalTypeChanged += ApplyLocalization;
    }

    protected void OnDestroy()
    {
        if (!GameData.HasInstance) return;
        GameData.Instance.OnLocalTypeChanged -= ApplyLocalization;
    }

    private void ApplyLocalization()
    {
        if (string.IsNullOrEmpty(_key)) return;
        if (!GameData.Instance.TryGetLocalString(_key, out var localString)) return;

        _text.text = localString;
    }
}
