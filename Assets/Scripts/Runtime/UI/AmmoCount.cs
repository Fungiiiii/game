using System.Globalization;
using Fungiiiii.Inventory;
using UnityEngine;
using UnityEngine.UI;

namespace Fungiiiii.UI
{
    /// <summary>
    /// At the bottom right of a weapon's slot, how many of what it fires the inventory holds:
    /// the pebbles of the slingshot, later the arrows of a bow. Any item whose definition
    /// names its ammunition gets it; the others show nothing. Dull red once none is left.
    /// </summary>
    internal sealed class AmmoCount : MonoBehaviour
    {
        [SerializeField]
        private Text count;

        [Tooltip("The count's colour once none is left.")]
        [SerializeField]
        private Color emptyColor = new Color(0.78f, 0.45f, 0.35f);

        private Color stockedColor;
        private bool hasStockedColor;

        /// <summary>Whether a count shows.</summary>
        public bool IsShown => count.gameObject.activeSelf;

        /// <summary>The number shown; empty when nothing shows.</summary>
        public string Text => IsShown ? count.text : string.Empty;

        /// <summary>Whether it shows that none is left.</summary>
        public bool ShowsEmpty => IsShown && count.color == emptyColor;

        /// <param name="item">The item of the slot; null when the slot is empty.</param>
        /// <param name="inventory">Where the ammunition is counted.</param>
        public void Show(ItemDefinition item, PlayerInventory inventory)
        {
            if (!hasStockedColor)
            {
                stockedColor = count.color;
                hasStockedColor = true;
            }

            var ammunition = item != null ? item.Ammunition : null;
            var shown = ammunition != null;
            if (count.gameObject.activeSelf != shown)
            {
                count.gameObject.SetActive(shown);
            }

            if (!shown)
            {
                return;
            }

            var held = inventory.Count(ammunition.Id);
            count.text = held.ToString(CultureInfo.InvariantCulture);
            count.color = held > 0 ? stockedColor : emptyColor;
        }
    }
}
