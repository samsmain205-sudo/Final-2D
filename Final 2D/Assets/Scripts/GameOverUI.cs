using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameController _gameController;
    [SerializeField] private TMP_Text _commonPointsText;
    [SerializeField] private TMP_Text _uncommonPointsText;
    [SerializeField] private TMP_Text _rarePointsText;
    [SerializeField] private TMP_Text _finalPointsText;
    [SerializeField] private TMP_Text _gameOverText;
    // Add member variables to store references to the Text Components for the
    //      various points texts.

    private string _itemString = "Final score: ";

    // ------------------------------------------------------------------------
    public void Activate(int commonPoints, int uncommonPoints, int rarePoints, int finalPoints)
    {
        gameObject.SetActive(true);
        _commonPointsText.text = "common: " + commonPoints.ToString();
        _uncommonPointsText.text = "uncomomon: " + uncommonPoints.ToString();
        _rarePointsText.text = "rare: " + rarePoints.ToString();
        _finalPointsText.text = _itemString + finalPoints.ToString();
        _gameOverText.text = "Reload";
        // Update the points text with the final scores.
    }

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    public void RestartButton()
    {
        _gameController.RestartGame();
    }
}   
