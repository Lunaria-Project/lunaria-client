using System;
using UnityEngine;

public partial class GlobalManager
{
    public event Action OnQKeyDown;
    public event Action OnEKeyDown;

    private void UpdateKey()
    {
        if (!GameTimeManager.Instance.IsInitialized) return;
        if (!CanPlayerMove()) return;
        if (Input.GetKeyDown(KeyCode.Q))
        {
            OnQKeyDown?.Invoke();
        }
        else if (Input.GetKeyDown(KeyCode.E))
        {
            OnEKeyDown?.Invoke();
        }
        else if (Input.GetKeyDown(KeyCode.I))
        {
            PopupManager.Instance.ShowPopupWithEmptyParameter(PopupManager.Type.Inventory);
        }
        else if (Input.GetKeyDown(KeyCode.Space))
        {
            if (MapManager.Instance.TryInteractNearestNpc()) return;
            if (MapManager.Instance.TryInteractNearestStaticNpc()) return;
            if (MapManager.Instance.TryInteractNearestShop()) return;
        }
    }
}
