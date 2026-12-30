using UnityEngine;

namespace Lunaria
{
    public class ItemThumbnail : MonoBehaviour
    {
        public enum QuantityFormatType
        {
            Number,
            Multiply,
        }

        [SerializeField] private Image[] _images;
        [SerializeField] private Text[] _quantityTexts;
        [SerializeField] private Text[] _nameTexts;
        [SerializeField] private QuantityFormatType _quantityFormatType = QuantityFormatType.Number;

        public void SetData(int itemId)
        {
            var itemData = GameData.Instance.GetItemData(itemId);
            _images.SetSprites(ResourceManager.Instance.LoadSprite(itemData.IconResourceKey));
            _nameTexts.SetTexts(itemData.Name);
        }

        public void SetData(int itemId, long quantity)
        {
            SetData(itemId);

            var quantityText = _quantityFormatType switch
            {
                QuantityFormatType.Number   => quantity.ToPrice(),
                QuantityFormatType.Multiply => $"x{quantity.ToPrice()}",
                _                           => string.Empty,
            };
            _quantityTexts.SetTexts(quantityText);
        }
    }
}
