using Cysharp.Threading.Tasks;
using UnityEngine;

public class ShortcutZone : Collider2DTrigger
{
    [SerializeField] private ShortcutType _shortcutType;
    [SerializeField] private bool _isInstantShortcut;

    public ShortcutType ShortcutType => _shortcutType;

    protected override void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(StringManager.PlayerTagName)) return;
        base.OnTriggerEnter2D(other);
        if (!_isInstantShortcut) return;

        GlobalManager.Instance.ShortcutInvoke(_shortcutType).Forget();
    }

    protected override void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag(StringManager.PlayerTagName)) return;
        base.OnTriggerExit2D(other);
    }
}
