using System.Linq;
using Cysharp.Threading.Tasks;

public class ItemUseManager : Singleton<ItemUseManager>
{
    public void Use(int itemId)
    {
        if (itemId == 0) return;

        var quantity = UserData.Instance.GetItemQuantity(itemId);
        if (quantity <= 0)
        {
            GlobalManager.Instance.ShowToastMessage(LocalizationKey.InventoryPopup_ItemCountZero.Text());
            return;
        }

        if (!UserData.Instance.CanUseItemToday(itemId)) return;

        var itemData = GameData.Instance.GetItemData(itemId);
        switch (itemData.ItemType)
        {
            case ItemType.FamiliarCall:
            {
                if (!UserData.Instance.CanAddFamiliar(itemId)) break;

                var familiarCallData = GameData.Instance.GetFamiliarCallDataListByItemId(itemId).GetAtWithError(0);
                var parameter = new SystemTwoButtonParameter
                {
                    Description = LocalizationKey.Familiar_CallMessage.Text(itemData.Name, familiarCallData.Name),
                    ConfirmButtonText = LocalizationKey.ConfirmButton,
                    CancelButtonText = LocalizationKey.CancelButton,
                    OnConfirm = () =>
                    {
                        if (!UserData.Instance.TryAddFamiliar(itemId)) return;
                        UserData.Instance.AddDailyItemUseCount(itemId);
                        UserData.Instance.RemoveItem(itemId, 1);
                        PopupManager.Instance.HideCurrentPopup(PopupManager.Type.Inventory).Forget();
                        GlobalManager.Instance.ShowSpellBookEffect();
                    },
                };
                PopupManager.Instance.ShowPopup(PopupManager.Type.SystemButton, parameter);
                break;
            }
            case ItemType.PlayerHpRecovery:
            {
                if (!UserData.Instance.TryRecoverUserHp(itemData.ItemValue)) break;
                UserData.Instance.AddDailyItemUseCount(itemId);
                UserData.Instance.RemoveItem(itemId, 1);
                break;
            }
            case ItemType.PlayerHpRecoveryNextDay:
            {
                if (!UserData.Instance.CanAddNextDayMaxUserHpBonus()) break;
                UserData.Instance.AddDailyItemUseCount(itemId);
                UserData.Instance.RemoveItem(itemId, 1);
                break;
            }
            case ItemType.FamiliarHpRecovery:
            case ItemType.FamiliarTiredRecovery:
            {
                // TODO(지선): 패밀리어 선택 팝업 작업 후 선택한 패밀리어를 회복하도록 변경 (지금은 첫 번째 패밀리어)
                var familiar = UserData.Instance.Familiars.FirstOrDefault();
                if (familiar == null)
                {
                    // TODO(지선): 로컬라이제이션 키 추가 후 교체
                    GlobalManager.Instance.ShowToastMessage("@회복할 패밀리어가 없음");
                    break;
                }

                var isRecovered = itemData.ItemType is ItemType.FamiliarHpRecovery
                    ? UserData.Instance.TryRecoverFamiliarHp(familiar, itemData.ItemValue)
                    : UserData.Instance.TryRecoverFamiliarHpFull(familiar);
                if (!isRecovered) break;

                UserData.Instance.AddDailyItemUseCount(itemId);
                UserData.Instance.RemoveItem(itemId, 1);
                break;
            }
            default:
            {
                LogManager.Log($"[Item] Use: 사용할 수 없는 아이템 (itemId={itemId}, itemType={itemData.ItemType})");
                break;
            }
        }
    }
}
