using UnityEngine;

public partial class GlobalManager
{
    [Header("Tooltip")]
    [SerializeField] private CommonTooltip _commonTooltip;

    public void ShowTooltip(string message)
    {
        _commonTooltip.Show(message);
    }

    public void HideTooltip()
    {
        _commonTooltip.Hide();
    }
}
