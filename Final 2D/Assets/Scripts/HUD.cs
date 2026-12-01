using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    [SerializeField] private Transform _checklistParent;
    [SerializeField] private ChecklistItemUI _checklistItemPrefab;
    [SerializeField] private TMP_Text _timerText;
    [SerializeField] private TMP_Text _pointText;
    [SerializeField] private TMP_Text _commonPointsText;
    [SerializeField] private TMP_Text _uncommonPointsText;
    [SerializeField] private TMP_Text _rarePointsText;
    // Add member variables for all of the Text you'll need to update.

    private List<ChecklistItemUI> _checklistItems;

    // ------------------------------------------------------------------------
    public void SetRequiredItems (List<GameObject> items)
    {
        _checklistItems = new List<ChecklistItemUI>();
        
        for (int i = 0; i < items.Count; i++){
            ChecklistItemUI checklistItem = Instantiate(_checklistItemPrefab, _checklistParent);

            checklistItem.SetItem(items[i]);

            _checklistItems.Add(checklistItem);
        }
        // For every entry in 'items',
        //      create a new ChecklistItemUI GameObject.
        // Set its parent to _checklistParent.
        // Use the correct method in ChecklistItemUI to setup its required item.
        
    }

    // ------------------------------------------------------------------------
    public void KickedItem(GameObject item)
    {
        for (int i = 0; i < _checklistItems.Count; i++){
        if (_checklistItems[i]._requiredItem == item)
        {
            _checklistItems[i].FoundItem();
        }}
        // Find the ChecklistItem in _checklistItems whose required item is the
        //      'item' input for this method.
        // Tell that item we found it!
    }

    // ------------------------------------------------------------------------
    public void UpdatePointsText (int commonPoints, int uncommonPoints, int rarePoints)
    {
        _commonPointsText.text = commonPoints.ToString();
        _uncommonPointsText.text = uncommonPoints.ToString();
        _rarePointsText.text = rarePoints.ToString();
        // Update all of the text.
    }

    // ------------------------------------------------------------------------
    public void UpdateTimerText (float timeLeft)
    {
        _timerText.text = timeLeft.ToString("F2");
        // Update the timer text.
    }
}