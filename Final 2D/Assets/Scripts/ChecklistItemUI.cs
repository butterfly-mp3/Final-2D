using UnityEngine;
using UnityEngine.UI;

public class ChecklistItemUI : MonoBehaviour
{
    [SerializeField] private Image _itemImage;
    [SerializeField] private Image _checkImage;
    [SerializeField] private Sprite _filledCheckSprite;

    public GameObject _requiredItem;

    // ------------------------------------------------------------------------
    public void SetItem (GameObject itemObject)
    {
        // Store the required itemObject in _requiredItem.

        // Change our item sprite to the itemObject's SpriteRenderer's sprite.
        Debug.Log(itemObject);
        _requiredItem = itemObject;
        _itemImage.sprite = _requiredItem.GetComponent<SpriteRenderer>().sprite;

    }

    // ------------------------------------------------------------------------
    public void FoundItem ()
    {
        _checkImage.enabled = true;
    }

}