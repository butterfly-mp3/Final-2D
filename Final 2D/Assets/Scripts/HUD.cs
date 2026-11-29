using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    [SerializeField] private Transform _checklistParent;
    [SerializeField] private ChecklistItemUI _checklistItemPrefab;
    [SerializeField] private TextMeshProUGUI _timeLeftText;
    [SerializeField] private TextMeshProUGUI _commonPointsText;
    [SerializeField] private TextMeshProUGUI _uncommonPointsText;
    [SerializeField] private TextMeshProUGUI _rarePointsText;
    // Add member variables for all of the Text you'll need to update.

    private List<ChecklistItemUI> _checklistItems = new List<ChecklistItemUI>();

    // ------------------------------------------------------------------------
    public void SetRequiredItems (List<GameObject> items)
    {
        // For every entry in 'items',
        //      create a new ChecklistItemUI GameObject.
        // Set its parent to _checklistParent.
        // Use the correct method in ChecklistItemUI to setup its required item.
        foreach(GameObject item in items)
        {
            ChecklistItemUI checklistItem = Instantiate(_checklistItemPrefab);
            _checklistItems.Add(checklistItem);
            checklistItem.transform.SetParent(_checklistParent);
            checklistItem.SetItem(item);
            
        }
    }

    // ------------------------------------------------------------------------
    public void KickedItem(GameObject item)
    {
        // Find the ChecklistItem in _checklistItems whose required item is the
        //      'item' input for this method.
        // Tell that item we found it!
        foreach(ChecklistItemUI checklistItem in _checklistItems)
        {
            if(checklistItem._requiredItem == item)
            {
                checklistItem.FoundItem();
            }
        }

    }

    // ------------------------------------------------------------------------
    public void UpdatePointsText (int commonPoints, int uncommonPoints, int rarePoints)
    {
        _commonPointsText.text = "Common: " + commonPoints.ToString();
        _uncommonPointsText.text = "Uncommon: " + uncommonPoints.ToString();
        _rarePointsText.text = "Rare: " + rarePoints.ToString();
    }

    // ------------------------------------------------------------------------
    public void UpdateTimerText (float timeLeft)
    {
        _timeLeftText.text = timeLeft.ToString();
    }
}